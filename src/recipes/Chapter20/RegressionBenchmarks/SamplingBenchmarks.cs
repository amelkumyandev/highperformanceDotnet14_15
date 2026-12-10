using System.Diagnostics;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class SamplingBenchmarks
{
    private static readonly ActivitySource Source = new("Chapter20.Sampling");
    private const int Requests = 16;
    private ActivityListener? listener;

    [GlobalSetup(Target = nameof(OneInSixteen))]
    public void SampleSome() => listener = Attach(period: Requests);

    [GlobalSetup(Target = nameof(EveryRequest))]
    public void SampleAll() => listener = Attach(period: 1);

    [GlobalCleanup]
    public void Close() => listener?.Dispose();

    [Benchmark(Baseline = true)]
    public int NoListener() => Run();

    [Benchmark]
    public int OneInSixteen() => Run();

    [Benchmark]
    public int EveryRequest() => Run();

    private static ActivityListener Attach(int period, Action<Activity>? stopped = null)
    {
        int ordinal = 0;
        var attached = new ActivityListener
        {
            ShouldListenTo = static source => source.Name == "Chapter20.Sampling",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) =>
                ++ordinal % period == 0 ? ActivitySamplingResult.AllData : ActivitySamplingResult.None,
            ActivityStopped = stopped
        };
        ActivitySource.AddActivityListener(attached);
        return attached;
    }

    private static int Run()
    {
        int total = 0;
        for (int i = 0; i < Requests; i++)
        {
            using var span = Source.StartActivity("quote.prepare");
            span?.SetTag("quote.kind", "catalog");
            total += 100 + i * 3;
        }
        return total;
    }

    internal static void Verify()
    {
        int expected = Enumerable.Range(0, Requests).Sum(static i => 100 + i * 3);
        if (Source.HasListeners() || Run() != expected)
            throw new InvalidOperationException("Unexpected baseline.");
        Console.WriteLine($"SAMPLING no-listener stopped=0 checksum={expected}");
        foreach (int period in new[] { Requests, 1 })
        {
            int count = 0;
            using var attached = Attach(period, _ => count++);
            if (Run() != expected || count != Requests / period)
                throw new InvalidOperationException("Unexpected number of spans.");
            Console.WriteLine($"SAMPLING period={period} stopped={count} checksum={expected}");
        }
    }
}
