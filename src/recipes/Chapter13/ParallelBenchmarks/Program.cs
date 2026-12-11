using System.Collections.Concurrent;
using BenchmarkDotNet.Running;

switch (args)
{
    case ["--verify"]:
        foreach (WorkProfile profile in Enum.GetValues<WorkProfile>())
            new PartitionBenchmarks { Profile = profile }.SetUp();

        foreach (int size in new[] { 64, 1_024, 8_192 })
        {
            var visits = new int[4_103];
            Parallel.ForEach(Partitioner.Create(0, visits.Length, size), Workload.Workers, range =>
            {
                for (int index = range.Item1; index < range.Item2; index++)
                    Interlocked.Increment(ref visits[index]);
            });
            if (visits.Any(count => count != 1))
                throw new InvalidOperationException("A partition missed or repeated an index.");
        }

        VerifyCancellationAndFaults();
        using (var team = new CounterTeam())
        {
            team.Verify(team.Packed);
            team.Verify(team.Spaced);
        }

        Console.WriteLine($"Partition checksums, coverage, cancellation, exception and counters verified. ProcessorCount {Environment.ProcessorCount}.");
        return 0;
    case ["--hold", "packed"]:
        CounterProbe.Hold(stride: 1);
        return 0;
    case ["--hold", "spaced"]:
        CounterProbe.Hold(stride: 16);
        return 0;
    default:
        BenchmarkSwitcher.FromAssembly(typeof(PartitionBenchmarks).Assembly).Run(args);
        return 0;
}

static void VerifyCancellationAndFaults()
{
    using var cancellation = new CancellationTokenSource();
    cancellation.Cancel();
    try
    {
        Workload.ParallelSum(WorkProfile.Uniform, 1_024,
            new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = cancellation.Token });
        throw new InvalidOperationException("The canceled loop completed successfully.");
    }
    catch (OperationCanceledException e) when (e.CancellationToken == cancellation.Token)
    {
    }

    using var inFlight = new CancellationTokenSource();
    var options = new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = inFlight.Token };
    int entered = 0;
    try
    {
        Parallel.ForEach(Partitioner.Create(0, 4_103, 1_024), options, range =>
        {
            if (Interlocked.Increment(ref entered) == 1)
                inFlight.Cancel();
            options.CancellationToken.ThrowIfCancellationRequested();
            _ = Workload.Score(range.Item1, WorkProfile.Uniform);
        });
        throw new InvalidOperationException("The in-flight loop did not cancel.");
    }
    catch (OperationCanceledException e) when (entered > 0 && e.CancellationToken == inFlight.Token)
    {
        Console.WriteLine("Cancellation after range entry observed at an explicit verifier checkpoint.");
    }

    try
    {
        Parallel.For(0, 4, Workload.Workers, _ => throw new FormatException("Fixture failure"));
        throw new InvalidOperationException("The faulted loop completed successfully.");
    }
    catch (AggregateException e) when (e.InnerExceptions.All(error => error is FormatException))
    {
    }
}
