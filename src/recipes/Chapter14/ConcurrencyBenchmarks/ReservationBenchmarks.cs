using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class ReservationBenchmarks
{
    private const int Attempts = 32_768;
    private const int Capacity = 24_576;

    [Params(1, 4)]
    public int Workers { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        if (MonitorGate() != Capacity || LockGate() != Capacity)
            throw new InvalidOperationException("The reservation result differed.");
    }

    [Benchmark(Baseline = true)]
    public int MonitorGate()
    {
        var ledger = new MonitorLedger(Capacity);
        int accepted = AttemptBatch(ledger.TryReserve);
        Check(accepted, ledger.Available, ledger.Reserved);
        return accepted;
    }

    [Benchmark]
    public int LockGate()
    {
        var ledger = new LockLedger(Capacity);
        int accepted = AttemptBatch(ledger.TryReserve);
        Check(accepted, ledger.Available, ledger.Reserved);
        return accepted;
    }

    private int AttemptBatch(Func<bool> reserve)
    {
        if (Workers == 1)
            return ReserveMany(reserve, Attempts);

        int accepted = 0;
        var options = new ParallelOptions { MaxDegreeOfParallelism = Workers };
        Parallel.For(0, Workers, options,
            _ => Interlocked.Add(ref accepted, ReserveMany(reserve, Attempts / Workers)));
        return accepted;
    }

    private static int ReserveMany(Func<bool> reserve, int count)
    {
        int accepted = 0;
        for (int i = 0; i < count; i++)
        {
            if (reserve())
                accepted++;
        }
        return accepted;
    }

    private static void Check(int accepted, int available, int reserved)
    {
        if (available != 0 || reserved != Capacity || accepted != reserved)
            throw new InvalidOperationException("The stock invariant did not hold after the batch.");
    }
}

internal sealed class MonitorLedger(int capacity)
{
    private readonly object gate = new();
    public int Available { get; private set; } = capacity;
    public int Reserved { get; private set; }

    internal bool TryReserve()
    {
        lock (gate)
        {
            if (Available == 0)
                return false;
            Available--;
            Reserved++;
            return true;
        }
    }
}

internal sealed class LockLedger(int capacity)
{
    private readonly Lock gate = new();
    public int Available { get; private set; } = capacity;
    public int Reserved { get; private set; }

    internal bool TryReserve()
    {
        lock (gate)
        {
            if (Available == 0)
                return false;
            Available--;
            Reserved++;
            return true;
        }
    }
}
