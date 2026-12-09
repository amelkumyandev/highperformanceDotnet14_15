using System.Collections.Frozen;

internal static class Catalogue
{
    internal const int ProbeCount = 4_096;
    private static readonly StringComparer Comparer = StringComparer.OrdinalIgnoreCase;

    internal static KeyValuePair<string, int>[] CreateItems(int count)
    {
        var items = new KeyValuePair<string, int>[count];
        for (int i = 0; i < items.Length; i++)
            items[i] = new(Key(i, known: true), Price(i));
        return items;
    }

    internal static Probe[] CreateProbes(int count, int hitPercent)
    {
        var probes = new Probe[ProbeCount];
        for (int i = 0; i < probes.Length; i++)
        {
            int slot = (i * 1_049 + 17) % count;
            int rank = (i * 1_501 + 101) % ProbeCount;
            bool hit = rank < ProbeCount * hitPercent / 100;
            probes[i] = new(Key(hit ? slot : count + slot, known: false), hit, hit ? Price(slot) : 0);
        }
        return probes;
    }

    internal static Dictionary<string, int> BuildDictionary(
        KeyValuePair<string, int>[] items, bool presize = true)
    {
        var result = new Dictionary<string, int>(presize ? items.Length : 0, Comparer);
        foreach (var item in items)
            result[item.Key] = item.Value;
        return result;
    }

    internal static FrozenDictionary<string, int> BuildFrozen(KeyValuePair<string, int>[] items) =>
        items.ToFrozenDictionary(Comparer);

    internal static long Verify(Dictionary<string, int> dictionary,
        FrozenDictionary<string, int> frozen, Probe[] probes)
    {
        var dictionarySpan = dictionary.GetAlternateLookup<ReadOnlySpan<char>>();
        var frozenSpan = frozen.GetAlternateLookup<ReadOnlySpan<char>>();
        long checksum = 0;

        foreach (Probe probe in probes)
        {
            string key = probe.Key;
            ReadOnlySpan<char> slice = key.AsSpan();
            Check(probe, dictionary.TryGetValue(key, out int a), a);
            Check(probe, frozen.TryGetValue(key, out int b), b);
            Check(probe, dictionarySpan.TryGetValue(slice, out int c), c);
            Check(probe, frozenSpan.TryGetValue(slice, out int d), d);
            checksum += a;
        }
        return checksum;
    }

    private static void Check(Probe expected, bool found, int value)
    {
        if (found != expected.Hit || (found && value != expected.Value))
            throw new InvalidOperationException($"The lookup returned an unexpected result for {expected.Key}.");
    }

    private static int Price(int slot) => 3 * slot + 1;

    private static string Key(int slot, bool known) =>
        FormattableString.Invariant($"{(known ? "sku" : "SKU")}-{slot:D8}");
}

internal readonly record struct Probe(string Key, bool Hit, int Value);
