using System.Collections.Frozen;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Running;

switch (args)
{
    case ["--verify-concurrent"]:
        new CounterCollectionBenchmarks().Verify();
        new ProducerQueueBenchmarks().Verify();
        new FrozenSetBenchmarks().Verify();
        return 0;
    case ["--verify"]:
        foreach (int count in new[] { 256, 16_384 })
        {
            var items = Catalogue.CreateItems(count);
            var dictionary = Catalogue.BuildDictionary(items);
            var grown = Catalogue.BuildDictionary(items, presize: false);
            var frozen = Catalogue.BuildFrozen(items);
            foreach (int hitPercent in new[] { 50, 100 })
            {
                Probe[] probes = Catalogue.CreateProbes(count, hitPercent);
                long checksum = Catalogue.Verify(dictionary, frozen, probes);
                if (Catalogue.Verify(grown, frozen, probes) != checksum)
                    throw new InvalidOperationException("The grown dictionary did not match.");

                Console.WriteLine($"Keys {count}; intended hits {hitPercent}%; probes {probes.Length}; checksum {checksum}.");
                int hits = probes.Count(probe => probe.Hit);
                int distinct = probes.Select(probe => probe.Key).Distinct(StringComparer.OrdinalIgnoreCase).Count();
                Console.WriteLine($"Distribution: {hits} hits, {probes.Length - hits} misses, {distinct} distinct keys; {frozen.GetType().Name}.");
            }
        }

        KeyValuePair<string, int>[] repeated = [new("sku-repeat", 1), new("SKU-REPEAT", 2)];
        if (Catalogue.BuildDictionary(repeated)["sku-repeat"] != 2 ||
            Catalogue.BuildFrozen(repeated)["sku-repeat"] != 2 ||
            Catalogue.BuildDictionary([]).Count != 0 || Catalogue.BuildFrozen([]).Count != 0)
            throw new InvalidOperationException("Duplicate or empty input behavior differed.");

        Console.WriteLine("Ordinary and span lookups, duplicate policy, and empty input verified.");
        return 0;
    case ["--hold", "dictionary"]:
        SnapshotProbe.Hold(freeze: false);
        return 0;
    case ["--hold", "frozen"]:
        SnapshotProbe.Hold(freeze: true);
        return 0;
    default:
        BenchmarkSwitcher.FromAssembly(typeof(LookupBenchmarks).Assembly).Run(args);
        return 0;
}

internal static class SnapshotProbe
{
    private const int KeyCount = 16_384;
    private static IReadOnlyDictionary<string, int>? retained;

    public static void Hold(bool freeze)
    {
        retained = Load(freeze);
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        Console.WriteLine($"READY PID {Environment.ProcessId} mode {(freeze ? "frozen" : "dictionary")} keys {retained.Count}.");
        Console.ReadLine();
        GC.KeepAlive(retained);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static IReadOnlyDictionary<string, int> Load(bool freeze)
    {
        var source = Catalogue.CreateItems(KeyCount);
        IReadOnlyDictionary<string, int> snapshot = freeze
            ? Catalogue.BuildFrozen(source)
            : Catalogue.BuildDictionary(source);
        if (snapshot.Count != source.Length)
            throw new InvalidOperationException("Snapshot count differed.");

        foreach (var pair in source)
        {
            if (!snapshot.TryGetValue(pair.Key, out int value) || value != pair.Value)
                throw new InvalidOperationException($"Snapshot value differed for {pair.Key}.");
        }
        return snapshot;
    }
}
