using System.Runtime.CompilerServices;
using BenchmarkDotNet.Running;

switch (args)
{
    case ["--prefix-reversal", "AB" or "BA" or "Array" or "Take", var cpu]
        when OperatingSystem.IsWindows():
        int index = int.Parse(cpu);
        if ((uint)index >= IntPtr.Size * 8)
            throw new ArgumentOutOfRangeException(nameof(cpu));
        using (var process = System.Diagnostics.Process.GetCurrentProcess())
        {
            nint mask = (nint)1 << index;
            process.ProcessorAffinity = mask;
            if (process.ProcessorAffinity != mask) throw new InvalidOperationException("Affinity mismatch.");
        }
        PrefixReversal.Run(args[1]);
        return 0;
    case ["--prefix-reversal", "AB" or "BA" or "Array" or "Take"]:
        PrefixReversal.Run(args[1]);
        return 0;
    case ["--prefix-pairs"]:
        PrefixPairs.Run();
        return 0;
    case ["--prefix-probe", var name]:
        PrefixProbe.Run(name);
        return 0;
    case ["--prefix-trace", var label, var path]:
        PrefixProbe.Read(label, path);
        return 0;
    case ["--verify"]:
        VerifyExamples();
        return 0;
    case ["--prefix"]:
        PrefixBenchmarks.Verify();
        return 0;
    case ["--enumeration"]:
        EnumerationBenchmarks.Observe();
        return 0;
    case ["--hold", "deferred"]:
        PipelineProbe.Hold(materialize: false);
        return 0;
    case ["--hold", "materialized"]:
        PipelineProbe.Hold(materialize: true);
        return 0;
    default:
        BenchmarkSwitcher.FromAssembly(typeof(MembershipBenchmarks).Assembly).Run(args);
        return 0;
}

static void VerifyExamples()
{
    foreach (MembershipSource source in Enum.GetValues<MembershipSource>())
    foreach (ProbePosition probe in Enum.GetValues<ProbePosition>())
        new MembershipBenchmarks { Source = source, Probe = probe }.SetUp();

    foreach (int count in new[] { 256, 16_384 })
        new MaterializationBenchmarks { Length = count }.SetUp();

    foreach (int rounds in new[] { 0, 192 })
    {
        var benchmark = new ParallelBenchmarks { Rounds = rounds };
        benchmark.SetUp();
        Console.WriteLine($"PLINQ rounds {rounds}; checksum {benchmark.ParallelSum()}.");
    }

    var input = ReadingQueries.Create(8);
    var query = ReadingQueries.Project(input);
    if (query.First() != 11)
        throw new InvalidOperationException("The initial query returned the wrong value.");
    int[] snapshot = query.ToArray();
    input[0] = input[0] with { Points = -111 };
    if (query.First() != -111 || snapshot[0] != 11)
        throw new InvalidOperationException("Deferred enumeration and the captured snapshot disagreed.");

    int[] sourceValues = Enumerable.Range(0, 64).ToArray();
    int[] ordered = sourceValues.AsParallel().AsOrdered()
        .WithDegreeOfParallelism(4).Select(static value => -value).ToArray();
    if (!ordered.SequenceEqual(sourceValues.Select(static value => -value)))
        throw new InvalidOperationException("Ordered PLINQ did not preserve the sequence.");

    using var cancellation = new CancellationTokenSource();
    cancellation.Cancel();
    try
    {
        _ = sourceValues.AsParallel().WithCancellation(cancellation.Token).Sum();
        throw new InvalidOperationException("The canceled query returned a result.");
    }
    catch (OperationCanceledException ex) when (ex.CancellationToken == cancellation.Token)
    {
        Console.WriteLine("Membership, ordered materialization, deferred replay, PLINQ order and cancellation verified.");
    }
}

internal static class PipelineProbe
{
    private const int InputLength = 65_536;
    private static object? retained;

    internal static void Hold(bool materialize)
    {
        int count = Load(materialize);
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        Console.WriteLine($"READY PID {Environment.ProcessId} mode {(materialize ? "materialized" : "deferred")} input {InputLength} results {count}.");
        Console.ReadLine();
        GC.KeepAlive(retained);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Load(bool materialize)
    {
        Chapter10Reading[] input = ReadingQueries.Create(InputLength);
        IEnumerable<int> query = ReadingQueries.Project(input);
        IEnumerable<int> result = materialize ? query.ToArray() : query;
        int count = ReadingQueries.Verify(result, input.Length);

        // Keep a fresh iterator in the deferred capture, before any enumeration.
        retained = materialize ? result : ReadingQueries.Project(input);
        return count;
    }
}
