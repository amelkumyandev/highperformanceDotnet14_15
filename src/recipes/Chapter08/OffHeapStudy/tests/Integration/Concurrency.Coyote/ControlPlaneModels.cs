using Microsoft.Coyote.Actors;
using Microsoft.Coyote.Specifications;
using Microsoft.Coyote.SystematicTesting;
using ManagedVsOffHeap.Storage;

namespace Concurrency.Coyote;

public static class ControlPlaneModels
{
    [Test]
    public static void ActiveToRetiring(IActorRuntime runtime) =>
        Launch(runtime, Scenario.ActiveToRetiring, [Command.TryWrite], [Command.Retire]);

    [Test]
    public static void AcquireVsRetire(IActorRuntime runtime) =>
        Launch(runtime, Scenario.AcquireVsRetire, [Command.Acquire, Command.Read, Command.Release], [Command.Retire, Command.Reclaim]);

    [Test]
    public static void RemoveVsRead(IActorRuntime runtime) =>
        Launch(runtime, Scenario.RemoveVsRead, [Command.Acquire, Command.Read, Command.Release], [Command.Remove, Command.Reclaim]);

    [Test]
    public static void ExpirationVsReplacement(IActorRuntime runtime) =>
        Launch(runtime, Scenario.ExpirationVsReplacement, [Command.ExpireOld], [Command.PublishReplacement]);

    [Test]
    public static void ShutdownVsOperation(IActorRuntime runtime) =>
        Launch(runtime, Scenario.ShutdownVsOperation, [Command.Begin, Command.Use, Command.End], [Command.Close, Command.Finalize]);

    [Test]
    public static void GenerationVsStaleRead(IActorRuntime runtime) =>
        Launch(runtime, Scenario.GenerationVsStaleRead, [Command.Acquire, Command.Read, Command.Release], [Command.Retire, Command.Reclaim, Command.Reactivate]);

    private static void Launch(IActorRuntime runtime, Scenario scenario, Command[] first, Command[] second)
    {
        ActorId model = runtime.CreateActor(typeof(ControlPlaneActor), new SetupEvent(scenario));
        runtime.CreateActor(typeof(CommandActor), new ScriptEvent(model, first));
        runtime.CreateActor(typeof(CommandActor), new ScriptEvent(model, second));
    }

    private enum Scenario
    {
        ActiveToRetiring,
        AcquireVsRetire,
        RemoveVsRead,
        ExpirationVsReplacement,
        ShutdownVsOperation,
        GenerationVsStaleRead,
    }

    private enum Command
    {
        TryWrite,
        Acquire,
        Read,
        Release,
        Retire,
        Reclaim,
        Remove,
        ExpireOld,
        PublishReplacement,
        Begin,
        Use,
        End,
        Close,
        Finalize,
        Reactivate,
    }

    private sealed class SetupEvent(Scenario scenario) : Event
    {
        internal Scenario Scenario { get; } = scenario;
    }

    private sealed class ScriptEvent(ActorId target, Command[] commands) : Event
    {
        internal ActorId Target { get; } = target;

        internal Command[] Commands { get; } = commands;
    }

    private sealed class CommandEvent(Command command) : Event
    {
        internal Command Command { get; } = command;
    }

    private sealed class DoneEvent : Event;

    private sealed class CommandActor : Actor
    {
        protected override Task OnInitializeAsync(Event initialEvent)
        {
            ScriptEvent script = (ScriptEvent)initialEvent;
            foreach (Command command in script.Commands)
            {
                SendEvent(script.Target, new CommandEvent(command));
            }

            SendEvent(script.Target, new DoneEvent());
            RaiseHaltEvent();
            return Task.CompletedTask;
        }
    }

    [OnEventDoAction(typeof(CommandEvent), nameof(HandleCommand))]
    [OnEventDoAction(typeof(DoneEvent), nameof(HandleDone))]
    private sealed class ControlPlaneActor : Actor
    {
        private Scenario _scenario;
        private PageState _pageState = PageState.Active;
        private bool _published = true;
        private bool _readerPinned;
        private bool _readerAccepted;
        private bool _reclaimed;
        private bool _replacementPublished;
        private bool _open = true;
        private bool _finalized;
        private int _activeOperations;
        private ulong _generation = StorageDefaults.InitialGeneration;
        private readonly ulong _staleGeneration = StorageDefaults.InitialGeneration;
        private int _completed;

        protected override Task OnInitializeAsync(Event initialEvent)
        {
            _scenario = ((SetupEvent)initialEvent).Scenario;
            return Task.CompletedTask;
        }

        private void HandleCommand(Event e)
        {
            Command command = ((CommandEvent)e).Command;
            switch (_scenario)
            {
                case Scenario.ActiveToRetiring:
                    HandleActiveToRetiring(command);
                    break;
                case Scenario.AcquireVsRetire:
                    HandleAcquireVsRetire(command, requirePublished: false);
                    break;
                case Scenario.RemoveVsRead:
                    HandleRemoveVsRead(command);
                    break;
                case Scenario.ExpirationVsReplacement:
                    HandleExpirationVsReplacement(command);
                    break;
                case Scenario.ShutdownVsOperation:
                    HandleShutdownVsOperation(command);
                    break;
                case Scenario.GenerationVsStaleRead:
                    HandleGenerationVsStaleRead(command);
                    break;
                default:
                    Specification.Assert(false, "Unknown control-plane scenario.");
                    break;
            }

            AssertGlobalInvariants();
        }

        private void HandleDone()
        {
            _completed++;
            if (_completed != 2)
            {
                return;
            }

            switch (_scenario)
            {
                case Scenario.ActiveToRetiring:
                    Specification.Assert(_pageState == PageState.Reclaimable, "Retirement did not leave the active page reclaimable.");
                    break;
                case Scenario.AcquireVsRetire:
                case Scenario.RemoveVsRead:
                    Specification.Assert(!_readerPinned, "A reader pin leaked after both operations completed.");
                    break;
                case Scenario.ExpirationVsReplacement:
                    Specification.Assert(_published && _replacementPublished, "A stale expiration removed the replacement value.");
                    break;
                case Scenario.ShutdownVsOperation:
                    Specification.Assert(_finalized && _activeOperations == 0, "Shutdown did not finalize after admitted operations drained.");
                    break;
                case Scenario.GenerationVsStaleRead:
                    Specification.Assert(_generation >= 2, "Reuse did not advance the generation.");
                    break;
            }

            RaiseHaltEvent();
        }

        private void HandleActiveToRetiring(Command command)
        {
            if (command == Command.TryWrite)
            {
                Specification.Assert(_pageState is PageState.Active or PageState.Reclaimable, "Observed an invalid page state while attempting a write.");
                return;
            }

            if (command == Command.Retire && _pageState == PageState.Active)
            {
                _pageState = PageState.Retiring;
                _pageState = PageState.Reclaimable;
            }
        }

        private void HandleAcquireVsRetire(Command command, bool requirePublished)
        {
            switch (command)
            {
                case Command.Acquire:
                    _readerAccepted = _pageState == PageState.Active && (!requirePublished || _published);
                    if (_readerAccepted)
                    {
                        _readerPinned = true;
                    }

                    break;
                case Command.Read:
                    if (_readerAccepted)
                    {
                        Specification.Assert(_readerPinned && !_reclaimed, "An accepted reader observed reclaimed storage.");
                    }

                    break;
                case Command.Release:
                    _readerPinned = false;
                    if (_pageState == PageState.Retiring)
                    {
                        _pageState = PageState.Reclaimable;
                    }

                    break;
                case Command.Retire:
                    if (_pageState == PageState.Active)
                    {
                        _pageState = _readerPinned ? PageState.Retiring : PageState.Reclaimable;
                    }

                    break;
                case Command.Reclaim:
                    if (_pageState == PageState.Reclaimable)
                    {
                        Specification.Assert(!_readerPinned, "Storage was reclaimed with a reader pinned.");
                        _pageState = PageState.Free;
                        _reclaimed = true;
                    }

                    break;
            }
        }

        private void HandleRemoveVsRead(Command command)
        {
            if (command == Command.Remove)
            {
                _published = false;
                _pageState = _readerPinned ? PageState.Retiring : PageState.Reclaimable;
                return;
            }

            HandleAcquireVsRetire(command, requirePublished: true);
        }

        private void HandleExpirationVsReplacement(Command command)
        {
            switch (command)
            {
                case Command.ExpireOld:
                    if (!_replacementPublished)
                    {
                        _published = false;
                    }

                    break;
                case Command.PublishReplacement:
                    _generation++;
                    _replacementPublished = true;
                    _published = true;
                    break;
            }
        }

        private void HandleShutdownVsOperation(Command command)
        {
            switch (command)
            {
                case Command.Begin:
                    _readerAccepted = _open;
                    if (_readerAccepted)
                    {
                        _activeOperations++;
                    }

                    break;
                case Command.Use:
                    if (_readerAccepted)
                    {
                        Specification.Assert(!_finalized, "An admitted operation ran after shutdown finalized.");
                    }

                    break;
                case Command.End:
                    if (_readerAccepted)
                    {
                        _activeOperations--;
                    }

                    if (!_open && _activeOperations == 0)
                    {
                        _finalized = true;
                    }

                    break;
                case Command.Close:
                    _open = false;
                    if (_activeOperations == 0)
                    {
                        _finalized = true;
                    }

                    break;
                case Command.Finalize:
                    if (_activeOperations == 0)
                    {
                        _finalized = true;
                    }

                    break;
            }
        }

        private void HandleGenerationVsStaleRead(Command command)
        {
            switch (command)
            {
                case Command.Acquire:
                    _readerAccepted = _pageState == PageState.Active && _staleGeneration == _generation;
                    _readerPinned = _readerAccepted;
                    break;
                case Command.Read:
                    if (_readerAccepted)
                    {
                        Specification.Assert(_readerPinned && !_reclaimed && _generation == _staleGeneration, "A stale generation reached storage.");
                    }

                    break;
                case Command.Release:
                    _readerPinned = false;
                    if (_pageState == PageState.Retiring)
                    {
                        _pageState = PageState.Free;
                        _generation++;
                        _reclaimed = true;
                    }

                    break;
                case Command.Retire:
                    if (_pageState == PageState.Active)
                    {
                        _pageState = _readerPinned ? PageState.Retiring : PageState.Reclaimable;
                    }

                    break;
                case Command.Reclaim:
                    if (_pageState == PageState.Reclaimable)
                    {
                        Specification.Assert(!_readerPinned, "A generation was advanced with a capable reader pinned.");
                        _pageState = PageState.Free;
                        _generation++;
                        _reclaimed = true;
                    }

                    break;
                case Command.Reactivate:
                    if (_pageState == PageState.Free)
                    {
                        Specification.Assert(_generation != _staleGeneration, "A page was republished without invalidating stale handles.");
                        _reclaimed = false;
                        _pageState = PageState.Active;
                    }

                    break;
            }
        }

        private void AssertGlobalInvariants()
        {
            Specification.Assert(_activeOperations >= 0, "Active operation count underflowed.");
            Specification.Assert(!_reclaimed || !_readerPinned, "Reclaimed storage still has an active reader.");
            Specification.Assert(_pageState != PageState.Reclaimable || !_readerPinned, "A reclaimable page still has an active reader.");
            Specification.Assert(!_finalized || !_open, "Shutdown finalized while admissions remained open.");
        }
    }
}
