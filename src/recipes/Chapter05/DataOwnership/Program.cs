using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

if (args is ["--retain", "borrow"])
    HeaderCache.Run(copy: false);
else if (args is ["--retain", "copy"])
    HeaderCache.Run(copy: true);
else if (args is ["--hold-representation", "class" or "struct"])
    RepresentationBenchmarks.Hold(args[1]);
else if (args is ["--inspect"])
{
    var sets = new SetConstructionBenchmarks();
    sets.Verify();
    new FiniteResultBenchmarks().Verify();
    new RepresentationBenchmarks().Verify();
    new WindowBenchmarks { BytesRead = 2 }.Verify();
    new WindowBenchmarks { BytesRead = 192 }.Verify();
    new TransientValueBenchmarks().Verify();
    Console.WriteLine($"Set capacities (default, explicit, expression): " +
        $"{sets.DefaultCapacity().EnsureCapacity(0)}, " +
        $"{sets.ExplicitCapacity().EnsureCapacity(0)}, " +
        $"{sets.CollectionExpression().EnsureCapacity(0)}.");
    Console.WriteLine("Finite result checksum: 16256.");
}
else
    BenchmarkSwitcher.FromAssembly(typeof(SetConstructionBenchmarks).Assembly).Run(args);

[MemoryDiagnoser]
public class SetConstructionBenchmarks
{
    private readonly string[] keys = Enumerable.Range(0, 128)
        .SelectMany(i => new[] { $"item-{i:D4}", $"ITEM-{i:D4}" }).ToArray();

    [GlobalSetup]
    public void Verify()
    {
        HashSet<string> expected = new(keys, StringComparer.OrdinalIgnoreCase);
        foreach (HashSet<string> result in new[] { DefaultCapacity(), ExplicitCapacity(), CollectionExpression() })
        {
            if (result.Count != 128 || !result.SetEquals(expected) || !result.Contains("ItEm-0000"))
                throw new InvalidOperationException("The sets disagree on their contents or equality.");
        }
    }

    [Benchmark]
    public HashSet<string> DefaultCapacity()
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string key in keys)
            set.Add(key);
        return set;
    }

    [Benchmark(Baseline = true)]
    public HashSet<string> ExplicitCapacity()
    {
        var set = new HashSet<string>(capacity: keys.Length, comparer: StringComparer.OrdinalIgnoreCase);
        foreach (string key in keys)
            set.Add(key);
        return set;
    }

    [Benchmark]
    public HashSet<string> CollectionExpression() =>
        [with(capacity: keys.Length, comparer: StringComparer.OrdinalIgnoreCase), .. keys];
}

public readonly record struct Delivered(int Bytes);
public readonly record struct Rejected(int Code);
public union DeliveryResult(Delivered, Rejected);

[MemoryDiagnoser]
public class FiniteResultBenchmarks
{
    private readonly int[] inputs = Enumerable.Range(1, 256).ToArray();

    [GlobalSetup]
    public void Verify()
    {
        if (TaggedStruct() != 16_256 || UnionCases() != 16_256)
            throw new InvalidOperationException("The result representations disagree.");
    }

    [Benchmark(Baseline = true)]
    public int TaggedStruct()
    {
        int total = 0;
        foreach (int value in inputs)
        {
            TaggedDelivery outcome = CreateTagged(value);
            total += outcome.Accepted ? outcome.Number : -outcome.Number;
        }
        return total;
    }

    [Benchmark]
    public int UnionCases()
    {
        int total = 0;
        foreach (int value in inputs)
        {
            DeliveryResult outcome = CreateUnion(value);
            total += outcome switch
            {
                Delivered delivery => delivery.Bytes,
                Rejected rejection => -rejection.Code,
            };
        }
        return total;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static TaggedDelivery CreateTagged(int value) => new((value & 3) != 0, value);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static DeliveryResult CreateUnion(int value) => (value & 3) != 0
        ? new Delivered(value)
        : new Rejected(value);

    private readonly record struct TaggedDelivery(bool Accepted, int Number);
}

internal readonly record struct Chapter05Cell(byte Value);

internal sealed record Chapter05Header(ReadOnlyMemory<Chapter05Cell> Contents);

internal static class HeaderCache
{
    private static Chapter05Header[] headers = [];

    public static void Run(bool copy)
    {
        Populate(copy);
        int checksum = headers.Sum(header => header.Contents.Span[0].Value);
        if (checksum != 136 || headers.Any(header => header.Contents.Length != 32))
            throw new InvalidOperationException("The cached headers failed verification.");

        // Collect outside the timed benchmarks so the dump shows the surviving backing arrays.
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        Console.WriteLine($"READY: {headers.Length} headers, checksum {checksum}, PID {Environment.ProcessId}.");
        Console.WriteLine("Press Enter to exit after collecting the dump.");
        Console.ReadLine();
        GC.KeepAlive(headers);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Populate(bool copy)
    {
        headers = new Chapter05Header[16];
        for (int i = 0; i < headers.Length; i++)
        {
            var payload = new Chapter05Cell[65_536];
            payload[8] = new Chapter05Cell((byte)(i + 1));
            ReadOnlyMemory<Chapter05Cell> header = payload.AsMemory(8, 32);
            headers[i] = new Chapter05Header(copy ? header.ToArray() : header);
        }

    }
}
