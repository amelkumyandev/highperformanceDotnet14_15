using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class ExclusiveUpdateBenchmarks
{
    private const int Workers = 4;
    private const int Updates = 1024;
    private readonly object monitor = new();
    private readonly Lock scopeLock = new();
    private readonly Mutex mutex = new();
    private readonly SemaphoreSlim slim = new(1, 1);
    private readonly Semaphore semaphore = new(1, 1);
    private readonly ReaderWriterLockSlim readerWriter = new();
    private SpinLock spin = new(enableThreadOwnerTracking: false);
    private int value;

    [GlobalSetup]
    public void Verify()
    {
        int[] observed =
            [MonitorLock(), LockScope(), MutexGate(), SemaphoreSlimGate(), SemaphoreGate(),
             ReaderWriterWrite(), SpinGate(), AtomicIncrement()];
        if (observed.Any(result => result != Workers * Updates))
            throw new InvalidOperationException("The guarded updates differed.");
    }

    [GlobalCleanup]
    public void Close()
    {
        mutex.Dispose();
        slim.Dispose();
        semaphore.Dispose();
        readerWriter.Dispose();
    }

    [Benchmark(Baseline = true)]
    public int MonitorLock() => Execute(() => { lock (monitor) value++; });

    [Benchmark]
    public int LockScope() => Execute(() => { lock (scopeLock) value++; });

    [Benchmark]
    public int MutexGate() => Execute(() =>
    {
        mutex.WaitOne();
        try { value++; }
        finally { mutex.ReleaseMutex(); }
    });

    [Benchmark]
    public int SemaphoreSlimGate() => Execute(() =>
    {
        slim.Wait();
        try { value++; }
        finally { slim.Release(); }
    });

    [Benchmark]
    public int SemaphoreGate() => Execute(() =>
    {
        semaphore.WaitOne();
        try { value++; }
        finally { semaphore.Release(); }
    });

    [Benchmark]
    public int ReaderWriterWrite() => Execute(() =>
    {
        readerWriter.EnterWriteLock();
        try { value++; }
        finally { readerWriter.ExitWriteLock(); }
    });

    [Benchmark]
    public int SpinGate() => Execute(() =>
    {
        bool taken = false;
        try
        {
            spin.Enter(ref taken);
            value++;
        }
        finally
        {
            if (taken) spin.Exit();
        }
    });

    [Benchmark]
    public int AtomicIncrement() => Execute(() => Interlocked.Increment(ref value));

    private int Execute(Action update)
    {
        value = 0;
        Parallel.For(0, Workers, new ParallelOptions { MaxDegreeOfParallelism = Workers }, _ =>
        {
            for (int i = 0; i < Updates; i++)
                update();
        });
        return value;
    }
}

[MemoryDiagnoser]
public class SharedReadBenchmarks
{
    private const int Readers = 4;
    private const int Reads = 256;
    private readonly object monitor = new();
    private readonly ReaderWriterLockSlim gate = new();
    private readonly int[] values = Enumerable.Range(1, Reads).ToArray();

    [GlobalSetup]
    public void Verify()
    {
        int expected = Readers * Reads * (Reads + 1) / 2;
        if (ExclusiveReads() != expected || SharedReads() != expected)
            throw new InvalidOperationException("The readers did not see the same values.");
    }

    [GlobalCleanup]
    public void Close() => gate.Dispose();

    [Benchmark(Baseline = true)]
    public int ExclusiveReads() => Read(slot => { lock (monitor) return values[slot]; });

    [Benchmark]
    public int SharedReads() => Read(slot =>
    {
        gate.EnterReadLock();
        try { return values[slot]; }
        finally { gate.ExitReadLock(); }
    });

    private static int Read(Func<int, int> load)
    {
        var totals = new int[Readers];
        Parallel.For(0, Readers, new ParallelOptions { MaxDegreeOfParallelism = Readers }, reader =>
        {
            int local = 0;
            for (int slot = 0; slot < Reads; slot++)
                local += load(slot);
            totals[reader] = local;
        });
        return totals.Sum();
    }
}

[MemoryDiagnoser]
public class VolatilePublicationBenchmarks
{
    private const int Messages = 32;
    private int payload;
    private int releasedByReader;
    private int ordinaryFlag;
    private volatile int volatileFlag;

    [GlobalSetup]
    public void Verify()
    {
        int expected = 3 * Messages * (Messages + 1) / 2;
        if (VolatileField() != expected || VolatileMethods() != expected)
            throw new InvalidOperationException("Publication did not verify.");
    }

    [Benchmark(Baseline = true)]
    public int VolatileField() => Exchange(() => volatileFlag, id => volatileFlag = id);

    [Benchmark]
    public int VolatileMethods() => Exchange(() => Volatile.Read(ref ordinaryFlag),
        id => Volatile.Write(ref ordinaryFlag, id));

    private int Exchange(Func<int> read, Action<int> publish)
    {
        releasedByReader = 0;
        publish(0);
        int received = 0;
        Parallel.Invoke(new ParallelOptions { MaxDegreeOfParallelism = 2 },
            () =>
            {
                for (int id = 1; id <= Messages; id++)
                {
                    WaitFor(() => Volatile.Read(ref releasedByReader) == id - 1);
                    payload = 3 * id;
                    publish(id);
                }
            },
            () =>
            {
                for (int id = 1; id <= Messages; id++)
                {
                    WaitFor(() => read() == id);
                    if (payload != 3 * id)
                        throw new InvalidOperationException("The payload differed.");
                    received += payload;
                    Volatile.Write(ref releasedByReader, id);
                }
            });
        return received;
    }

    private static void WaitFor(Func<bool> ready)
    {
        if (!SpinWait.SpinUntil(ready, TimeSpan.FromSeconds(2)))
            throw new TimeoutException("The publication peer did not progress.");
    }
}
