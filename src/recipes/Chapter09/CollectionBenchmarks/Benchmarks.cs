using System.Collections.Frozen;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class LookupBenchmarks
{
    private Dictionary<string, int> dictionary = null!;
    private FrozenDictionary<string, int> frozen = null!;
    private string[] keys = null!;

    [Params(256, 16_384)]
    public int KeyCount { get; set; }

    [Params(50, 100)]
    public int HitPercent { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        var items = Catalogue.CreateItems(KeyCount);
        dictionary = Catalogue.BuildDictionary(items);
        frozen = Catalogue.BuildFrozen(items);
        Probe[] probes = Catalogue.CreateProbes(KeyCount, HitPercent);
        long expected = Catalogue.Verify(dictionary, frozen, probes);
        keys = Array.ConvertAll(probes, probe => probe.Key);
        if (DictionaryLookup() != expected || FrozenLookup() != expected)
            throw new InvalidOperationException("The timed lookup loops disagreed with the verified results.");
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Catalogue.ProbeCount)]
    public long DictionaryLookup()
    {
        long total = 0;
        foreach (string key in keys)
        {
            if (dictionary.TryGetValue(key, out int value))
                total += value;
        }
        return total;
    }

    [Benchmark(OperationsPerInvoke = Catalogue.ProbeCount)]
    public long FrozenLookup()
    {
        long total = 0;
        foreach (string key in keys)
        {
            if (frozen.TryGetValue(key, out int value))
                total += value;
        }
        return total;
    }
}

[MemoryDiagnoser]
public class BuildBenchmarks
{
    private KeyValuePair<string, int>[] items = null!;

    [Params(256, 16_384)]
    public int KeyCount { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        items = Catalogue.CreateItems(KeyCount);
        var presized = DictionaryPresized();
        var growing = DictionaryGrowing();
        var frozen = FrozenFromPairs();
        if (presized.Count != KeyCount || growing.Count != KeyCount || frozen.Count != KeyCount)
            throw new InvalidOperationException("A constructed collection has an unexpected count.");

        Probe[] probes = Catalogue.CreateProbes(KeyCount, hitPercent: 50);
        if (Catalogue.Verify(presized, frozen, probes) != Catalogue.Verify(growing, frozen, probes))
            throw new InvalidOperationException("The built collections produced different checksums.");
    }

    [Benchmark(Baseline = true)]
    public Dictionary<string, int> DictionaryPresized() => Catalogue.BuildDictionary(items);

    [Benchmark]
    public Dictionary<string, int> DictionaryGrowing() => Catalogue.BuildDictionary(items, presize: false);

    [Benchmark]
    public FrozenDictionary<string, int> FrozenFromPairs() => Catalogue.BuildFrozen(items);
}
