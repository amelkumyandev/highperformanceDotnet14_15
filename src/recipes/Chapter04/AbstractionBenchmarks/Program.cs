using System.Reflection;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

if (args is ["--retain-boxes"])
{
    RetentionSample.Run();
}
else if (args is ["--inspect"])
{
    var boxing = new BoxingBenchmarks();
    var escape = new EscapeBenchmarks();
    boxing.CheckResults();
    escape.CheckResults();
    MethodInfo method = typeof(ReadingOperations).GetMethod(nameof(ReadingOperations.ReadThroughIn))!;
    MethodInfo readOnly = typeof(ReadingOperations).GetMethod(nameof(ReadingOperations.ReadThroughReadonly))!;
    Console.WriteLine($"Mutable member through in: {Convert.ToHexString(method.GetMethodBody()!.GetILAsByteArray()!)}");
    Console.WriteLine($"Readonly member through in: {Convert.ToHexString(readOnly.GetMethodBody()!.GetILAsByteArray()!)}");
    Console.WriteLine("Correctness checks passed.");
}
else
{
    BenchmarkSwitcher.FromAssembly(typeof(ArrayIterationBenchmarks).Assembly).Run(args);
}

[MemoryDiagnoser]
public class ArrayIterationBenchmarks
{
    private readonly int[] payloads = Enumerable.Range(1, 64).ToArray();
    private readonly List<int> payloadList = Enumerable.Range(1, 64).ToList();

    [GlobalSetup]
    public void CheckResults()
    {
        const int expected = 4_160;
        if (DirectArray() != expected || ArrayThroughInterface() != expected || MixedThroughInterface() != expected)
            throw new InvalidOperationException("The payload totals differ.");
    }

    [Benchmark(Baseline = true)]
    public int DirectArray() => SumArray(payloads) + SumArray(payloads);

    [Benchmark]
    public int ArrayThroughInterface() => SumSequence(payloads) + SumSequence(payloads);

    [Benchmark]
    public int MixedThroughInterface() => SumSequence(payloads) + SumSequence(payloadList);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int SumArray(int[] sizes)
    {
        int total = 0;
        foreach (int size in sizes)
            total += size;
        return total;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int SumSequence(IEnumerable<int> sizes)
    {
        int total = 0;
        foreach (int size in sizes)
            total += size;
        return total;
    }
}

[MemoryDiagnoser]
public class BoxingBenchmarks
{
    private readonly Chapter04Reading reading = new(275);

    [GlobalSetup]
    public void CheckResults()
    {
        if (BoxedInterface() != 275 || ConstrainedGeneric() != 275 ||
            InMutableMember() != 275 || InReadonlyMember() != 275)
            throw new InvalidOperationException("The readings differ.");
    }

    [Benchmark(Baseline = true)]
    public int BoxedInterface() => ReadingOperations.ReadInterface(reading);

    [Benchmark]
    public int ConstrainedGeneric() => ReadingOperations.ReadGeneric(reading);

    [Benchmark]
    public int InMutableMember() => ReadingOperations.ReadThroughIn(in reading);

    [Benchmark]
    public int InReadonlyMember() => ReadingOperations.ReadThroughReadonly(in reading);
}

internal interface IPayloadReading
{
    int Read();
}

internal struct Chapter04Reading(int payloadBytes) : IPayloadReading
{
    public int Read() => payloadBytes;

    public readonly int ReadReadonly() => payloadBytes;
}

internal static class ReadingOperations
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int ReadInterface(IPayloadReading value) => value.Read();

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int ReadGeneric<T>(T value) where T : struct, IPayloadReading => value.Read();

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int ReadThroughIn(in Chapter04Reading value) => value.Read();

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int ReadThroughReadonly(in Chapter04Reading value) => value.ReadReadonly();
}

[MemoryDiagnoser]
public class EscapeBenchmarks
{
    private int payloadSize = 275;
    private PayloadCharge? mostRecent;

    [GlobalSetup]
    public void CheckResults()
    {
        if (LocalOnly() != 283 || PublishedReference() != 283 || mostRecent?.Total != 283)
            throw new InvalidOperationException("The payload charges differ.");
    }

    [Benchmark(Baseline = true)]
    public int LocalOnly()
    {
        var charge = new PayloadCharge(payloadSize, 8);
        return charge.Total;
    }

    [Benchmark]
    public int PublishedReference()
    {
        var charge = new PayloadCharge(payloadSize, 8);
        mostRecent = charge;
        return charge.Total;
    }

    private sealed class PayloadCharge(int payload, int header)
    {
        public int Total => payload + header;
    }
}

internal static class RetentionSample
{
    private const int ReadingCount = 4_096;
    private static IPayloadReading[] retained = [];

    public static void Run()
    {
        retained = new IPayloadReading[ReadingCount];
        for (int index = 0; index < retained.Length; index++)
            retained[index] = new Chapter04Reading(index + 1);

        int total = retained.Sum(ReadingOperations.ReadInterface);
        if (total != ReadingCount * (ReadingCount + 1) / 2)
            throw new InvalidOperationException("The retained readings failed verification.");

        Console.WriteLine($"READY: {retained.Length} boxed readings, checksum {total}, PID {Environment.ProcessId}.");
        Console.WriteLine("Press Enter to exit after the dump is collected.");
        Console.ReadLine();
        GC.KeepAlive(retained);
    }
}
