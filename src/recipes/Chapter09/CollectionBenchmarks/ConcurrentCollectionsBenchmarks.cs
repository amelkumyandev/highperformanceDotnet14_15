using System.Collections.Concurrent;
using System.Collections.Frozen;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class CounterCollectionBenchmarks
{
    private const int Workers = 4;
    private const int Keys = 64;
    private const int Operations = 2048;

    [GlobalSetup]
    public void Verify()
    {
        foreach (IReadOnlyDictionary<int, int> totals in new IReadOnlyDictionary<int, int>[] { LockedDictionary(), ConcurrentUpdates() })
            for (int key = 0; key < Keys; key++)
                if (totals[key] != Workers * Operations / Keys)
                    throw new InvalidOperationException($"The updates differed for key {key}.");
    }

    [Benchmark(Baseline = true)]
    public Dictionary<int, int> LockedDictionary()
    {
        var totals = new Dictionary<int, int>(Keys);
        for (int key = 0; key < Keys; key++)
            totals[key] = 0;
        var gate = new Lock();
        Run(key =>
        {
            lock (gate)
                totals[key]++;
        });
        return totals;
    }

    [Benchmark]
    public ConcurrentDictionary<int, int> ConcurrentUpdates()
    {
        var totals = new ConcurrentDictionary<int, int>(Workers, Keys);
        for (int key = 0; key < Keys; key++)
            totals[key] = 0;
        Run(key => totals.AddOrUpdate(key, 1, static (_, count) => count + 1));
        return totals;
    }

    private static void Run(Action<int> update)
    {
        Parallel.For(0, Workers, new ParallelOptions { MaxDegreeOfParallelism = Workers }, _ =>
        {
            for (int i = 0; i < Operations; i++)
                update(i % Keys);
        });
    }
}

[MemoryDiagnoser]
public class ProducerQueueBenchmarks
{
    private const int Workers = 4;
    private const int Items = 2048;

    [GlobalSetup]
    public void Verify()
    {
        foreach (int[] queue in new[] { LockedQueue(), ConcurrentEnqueue() })
        {
            if (queue.Length != Workers * Items)
                throw new InvalidOperationException("The queue lost an item.");
            var next = new int[Workers];
            foreach (int value in queue)
            {
                int producer = value / Items;
                if (value % Items != next[producer]++)
                    throw new InvalidOperationException("A producer's sequence differed.");
            }
        }
    }

    [Benchmark(Baseline = true)]
    public int[] LockedQueue()
    {
        var queue = new Queue<int>(Workers * Items);
        var gate = new Lock();
        Produce(value =>
        {
            lock (gate)
                queue.Enqueue(value);
        });
        return queue.ToArray();
    }

    [Benchmark]
    public int[] ConcurrentEnqueue()
    {
        var queue = new ConcurrentQueue<int>();
        Produce(queue.Enqueue);
        return queue.ToArray();
    }

    private static void Produce(Action<int> enqueue)
    {
        Parallel.For(0, Workers, new ParallelOptions { MaxDegreeOfParallelism = Workers }, producer =>
        {
            for (int i = 0; i < Items; i++)
                enqueue(producer * Items + i);
        });
    }
}

[MemoryDiagnoser]
public class FrozenSetBenchmarks
{
    private const int Count = 2048;
    private readonly string[] members = Enumerable.Range(0, Count).Select(i => $"device-{i:X8}").ToArray();
    private readonly string[] probes = Enumerable.Range(0, Count * 2)
        .Select(i => $"DEVICE-{(i * 317 % (Count * 2)):X8}").ToArray();
    private HashSet<string> mutable = null!;
    private FrozenSet<string> frozen = null!;

    [GlobalSetup]
    public void Verify()
    {
        mutable = new HashSet<string>(members, StringComparer.OrdinalIgnoreCase);
        frozen = members.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < probes.Length; i++)
        {
            bool expected = i * 317 % probes.Length < Count;
            if (mutable.Contains(probes[i]) != expected || frozen.Contains(probes[i]) != expected)
                throw new InvalidOperationException($"Membership of probe {i} differed.");
        }
    }

    [Benchmark(Baseline = true)]
    public int HashMembership()
    {
        int hits = 0;
        foreach (string probe in probes)
            if (mutable.Contains(probe)) hits++;
        return hits;
    }

    [Benchmark]
    public int FrozenMembership()
    {
        int hits = 0;
        foreach (string probe in probes)
            if (frozen.Contains(probe)) hits++;
        return hits;
    }
}
