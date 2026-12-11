using System.Diagnostics;

namespace ManagedVsOffHeap.NativeMemory;

public sealed class EpochReclaimer : IDisposable
{
    private readonly object _gate = new();
    private readonly Queue<Action> _retirements = new();
    private readonly TimeSpan _disposalTimeout;
    private int _activeReaders;
    private bool _disposing;
    private bool _disposed;

    public EpochReclaimer(TimeSpan? disposalTimeout = null)
    {
        _disposalTimeout = disposalTimeout ?? TimeSpan.FromSeconds(10);
    }

    public long CurrentEpoch { get; private set; } = 1;

    public int ActiveReaders => Volatile.Read(ref _activeReaders);

    public EpochReadScope Enter()
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed || _disposing, this);
            _activeReaders++;
            return new EpochReadScope(this, CurrentEpoch);
        }
    }

    public void Retire(Action reclaim)
    {
        ArgumentNullException.ThrowIfNull(reclaim);
        Action[] ready;
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed || _disposing, this);
            _retirements.Enqueue(reclaim);
            CurrentEpoch = checked(CurrentEpoch + 1);
            ready = _activeReaders == 0 ? DrainRetirements() : [];
        }

        InvokeAll(ready);
    }

    public void Dispose()
    {
        Action[] ready;
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            if (_disposing)
            {
                throw new InvalidOperationException("Epoch disposal is already in progress.");
            }

            _disposing = true;
            long deadline = Stopwatch.GetTimestamp() + (long)(_disposalTimeout.TotalSeconds * Stopwatch.Frequency);
            while (_activeReaders != 0)
            {
                TimeSpan remaining = TimeSpan.FromSeconds((double)(deadline - Stopwatch.GetTimestamp()) / Stopwatch.Frequency);
                if (remaining <= TimeSpan.Zero || !Monitor.Wait(_gate, remaining))
                {
                    _disposing = false;
                    Monitor.PulseAll(_gate);
                    throw new TimeoutException($"Epoch shutdown timed out with {_activeReaders} active reader(s).");
                }
            }

            _disposed = true;
            _disposing = false;
            ready = DrainRetirements();
        }

        InvokeAll(ready);
    }

    internal void Exit()
    {
        Action[] ready = [];
        lock (_gate)
        {
            if (_activeReaders <= 0)
            {
                throw new InvalidOperationException("Epoch reader count underflow.");
            }

            _activeReaders--;
            if (_activeReaders == 0)
            {
                ready = DrainRetirements();
                Monitor.PulseAll(_gate);
            }
        }

        InvokeAll(ready);
    }

    private Action[] DrainRetirements()
    {
        Action[] actions = _retirements.ToArray();
        _retirements.Clear();
        return actions;
    }

    private static void InvokeAll(Action[] actions)
    {
        foreach (Action action in actions)
        {
            action();
        }
    }
}

public sealed class EpochReadScope : IDisposable
{
    private EpochReclaimer? _owner;

    internal EpochReadScope(EpochReclaimer owner, long epoch)
    {
        _owner = owner;
        Epoch = epoch;
    }

    public long Epoch { get; }

    public void Dispose() => Interlocked.Exchange(ref _owner, null)?.Exit();
}
