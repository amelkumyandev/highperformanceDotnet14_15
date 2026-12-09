using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;
using Microsoft.Diagnostics.Tracing;

internal static class HeapProbe
{
    private static Task<int>? retained;
    private static int resumedThreadId;

    internal static void Hold(bool complete)
    {
        // This separate heap fixture uses an inline continuation so the
        // completed snapshot is taken after the resuming frame has returned.
        var gate = new TaskCompletionSource<int>();
        retained = Start(gate.Task);
        if (retained.IsCompleted)
            throw new InvalidOperationException("The operation did not suspend.");

        if (complete)
            _ = Complete(gate, retained);

        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        Console.WriteLine($"READY PID {Environment.ProcessId} mode {(complete ? "completed" : "pending")} task {retained.Status}.");
        Console.ReadLine();

        if (!complete)
            _ = Complete(gate, retained);
        GC.KeepAlive(retained);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Task<int> Start(Task<int> gate)
    {
        var payload = new Chapter12Cell[262_144];
        payload[0] = new(11);
        payload[^1] = new(7);
        return KeepUntilResumed(gate, payload);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task<int> KeepUntilResumed(Task<int> gate, Chapter12Cell[] payload)
    {
        int input = await gate.ConfigureAwait(false);
        Volatile.Write(ref resumedThreadId, Environment.CurrentManagedThreadId);
        return input + payload[0].Value + payload[^1].Value;
    }

    private static int Complete(TaskCompletionSource<int> gate, Task<int> result)
    {
        gate.SetResult(AsyncOperations.Input);
        if (Volatile.Read(ref resumedThreadId) != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("The heap fixture did not resume on its controller.");
        int checksum = result.GetAwaiter().GetResult();
        if (checksum != 141)
            throw new InvalidOperationException("The payload operation returned the wrong checksum.");
        return checksum;
    }
}

internal readonly record struct Chapter12Cell(byte Value);

internal sealed class PoolProbe
{
    private const int Limit = 4;
    private readonly CountdownEvent started = new(Limit);
    private readonly TaskCompletionSource<int> gate = AsyncOperations.NewGate();

    internal void Run(bool blocking, bool hold)
    {
        ThreadPool.GetMinThreads(out _, out int minIo);
        ThreadPool.GetMaxThreads(out _, out int maxIo);
        if (!ThreadPool.SetMinThreads(Limit, minIo) || !ThreadPool.SetMaxThreads(Limit, maxIo))
            throw new InvalidOperationException("Cannot apply the controlled worker limit.");

        var workers = new Task<int>[Limit];
        try
        {
            for (int i = 0; i < workers.Length; i++)
                workers[i] = blocking ? Task.Run(BlockingWorker) : Task.Run(AwaitingWorker);
            if (!started.Wait(TimeSpan.FromSeconds(10)))
                throw new TimeoutException("Workers did not reach the gate.");

            long queued = Stopwatch.GetTimestamp();
            Task<TimeSpan> probe = Task.Run(() => Stopwatch.GetElapsedTime(queued));
            bool ranBeforeRelease = SpinWait.SpinUntil(() => probe.IsCompleted, TimeSpan.FromMilliseconds(400));
            if (ranBeforeRelease == blocking)
                throw new InvalidOperationException("The queue probe ran in an unexpected phase.");
            string mode = blocking ? "block" : "await";
            Console.WriteLine($"READY PID {Environment.ProcessId} mode {mode}; probe completed before release: {ranBeforeRelease}; workers: {ThreadPool.ThreadCount}; queued: {ThreadPool.PendingWorkItemCount}.");
            if (hold)
                Console.ReadLine();

            gate.SetResult(AsyncOperations.Input);
            if (!Task.WaitAll(workers, TimeSpan.FromSeconds(10)))
                throw new TimeoutException("Some workers failed to finish.");
            TimeSpan delay = probe.WaitAsync(TimeSpan.FromSeconds(10)).GetAwaiter().GetResult();
            if (workers.Sum(worker => worker.Result) != Limit * AsyncOperations.Input)
                throw new InvalidOperationException("The worker checksum differed.");
            Console.WriteLine(FormattableString.Invariant($"Probe queue delay: {delay.TotalMilliseconds:F3} ms; workers verified: {workers.Length}."));
        }
        finally
        {
            gate.TrySetResult(AsyncOperations.Input);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private int BlockingWorker()
    {
        started.Signal();
        return gate.Task.GetAwaiter().GetResult();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private async Task<int> AwaitingWorker()
    {
        started.Signal();
        return await gate.Task.ConfigureAwait(false);
    }
}

[EventSource(Name = "Chapter12-Async")]
internal sealed class AsyncEvents : EventSource
{
    internal static readonly AsyncEvents Log = new();

    [Event(1, Level = EventLevel.Informational)]
    public void Phase(string name) => WriteEvent(1, name);

    internal static int Read(string path)
    {
        using var trace = new EventPipeEventSource(path);
        int count = 0;
        trace.Dynamic.All += data =>
        {
            if (data.ProviderName != "Chapter12-Async" || data.EventName != "Phase")
                return;
            count++;
            Console.WriteLine(FormattableString.Invariant(
                $"{data.TimeStampRelativeMSec,9:F3} ms  thread {data.ThreadID,6}  {data.PayloadValue(0)}"));
        };
        trace.Process();
        return count == 0 ? 1 : 0;
    }
}
