using System.Diagnostics;
using System.Globalization;
using System.Net;

internal static class LoadSweep
{
    private const int Seconds = 3;
    private const int Rounds = 2;
    private const int PendingBatches = 4;

    private sealed record Case(string Name, Func<BatchWork, BatchObservation, Task<ItemResult[]>> Run);
    private sealed record Batch(int Arrival, string Status, double ReleaseLagMs, double[] ItemMs, int QueuePeak);

    private static readonly Case[] Cases =
    [
        new("Fused8", (work, observation) => work.Bound(8, compress: true, observation)),
        new("Staged8Io4Cpu", (work, observation) => work.Staged(8, 4, observation)),
        new("Staged8Io8Cpu", (work, observation) => work.Staged(8, 8, observation))
    ];

    internal static async Task RunAsync(Uri address, string output)
    {
        if (address.Scheme != Uri.UriSchemeHttp || !IPAddress.TryParse(address.Host, out IPAddress? ip) ||
            !IPAddress.IsLoopback(ip))
            throw new ArgumentException("Use the separate fixture's HTTP loopback address.", nameof(address));
        await using var work = BatchWork.Connect(address);
        ItemResult[] baseline = await work.Sequential(compress: true, new BatchObservation(verifyBytes: true));
        foreach (Case test in Cases)
        {
            ItemResult[] verified = await test.Run(work, new BatchObservation(verifyBytes: true));
            if (!verified.SequenceEqual(baseline))
                throw new InvalidOperationException($"The {test.Name} result differs from the sequential baseline.");
        }
        Console.WriteLine($"Verified {baseline.Length} complete bodies and encoder outputs for every case.");

        using var process = Process.GetCurrentProcess();
        using var summary = new StreamWriter(Path.Combine(output, "sweep.csv"));
        using var samples = new StreamWriter(Path.Combine(output, "arrivals.csv"));
        summary.WriteLine("RateBatchesPerSec,Case,Round,OfferedBatches,SuccessfulBatches,RejectedBatches,FailedBatches,ItemsPerSecond,P95ItemMs,ClientCpuMsPerItem,QueueSamplePeak,P95ReleaseLagMs,ElapsedMs");
        samples.WriteLine("RateBatchesPerSec,Case,Round,Arrival,Status,ReleaseLagMs,QueueSamplePeak,ItemCompletionMs");
        foreach (int rate in new[] { 8, 20, 40 })
        {
            for (int round = 0; round < Rounds; round++)
            {
                for (int offset = 0; offset < Cases.Length; offset++)
                {
                    Case test = Cases[(round + offset) % Cases.Length];
                    for (int warmup = 0; warmup < 4; warmup++)
                        if (!(await test.Run(work, new BatchObservation())).SequenceEqual(baseline))
                            throw new InvalidOperationException("A warm-up result differed.");

                    TimeSpan before = CpuTime(process);
                    long start = Stopwatch.GetTimestamp();
                    Batch[] batches = await RunWindowAsync(work, test, start, rate, baseline);
                    double elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                    double cpu = (CpuTime(process) - before).TotalMilliseconds;
                    double[] items = batches.SelectMany(batch => batch.ItemMs).ToArray();
                    if (items.Length == 0)
                        throw new InvalidOperationException("A measurement window completed no valid work.");
                    int successful = batches.Count(batch => batch.Status == "completed");
                    int rejected = batches.Count(batch => batch.Status == "rejected");
                    int failed = batches.Length - successful - rejected;
                    summary.WriteLine(FormattableString.Invariant(
                        $"{rate},{test.Name},{round + 1},{batches.Length},{successful},{rejected},{failed},{items.Length * 1000 / elapsed:F6},{P95(items):F6},{cpu / items.Length:F6},{batches.Max(batch => batch.QueuePeak)},{P95(batches.Select(batch => batch.ReleaseLagMs).ToArray()):F6},{elapsed:F6}"));
                    foreach (Batch batch in batches)
                    {
                        string times = string.Join(' ', batch.ItemMs.Select(ms => ms.ToString("F6", CultureInfo.InvariantCulture)));
                        samples.WriteLine(FormattableString.Invariant(
                            $"{rate},{test.Name},{round + 1},{batch.Arrival},{batch.Status},{batch.ReleaseLagMs:F6},{batch.QueuePeak},{times}"));
                    }
                    Console.WriteLine($"{test.Name} rate={rate} round={round + 1} completed={successful} rejected={rejected} failed={failed}");
                }
            }
        }
    }

    private static async Task<Batch[]> RunWindowAsync(BatchWork work, Case test, long start, int rate,
        ItemResult[] baseline)
    {
        using var admission = new SemaphoreSlim(PendingBatches);
        var tasks = new Task<Batch>[Seconds * rate];
        for (int i = 0; i < tasks.Length; i++)
        {
            long scheduled = start + i * Stopwatch.Frequency / rate;
            await WaitUntilAsync(scheduled);
            if (!admission.Wait(0))
            {
                tasks[i] = Task.FromResult(new Batch(i, "rejected",
                    Stopwatch.GetElapsedTime(scheduled).TotalMilliseconds, [], 0));
                continue;
            }
            tasks[i] = RunBatchAsync(i, scheduled);
        }
        await WaitUntilAsync(start + Seconds * Stopwatch.Frequency);
        return await Task.WhenAll(tasks);

        async Task<Batch> RunBatchAsync(int arrival, long scheduled)
        {
            var observation = new BatchObservation(trackQueue: true);
            double lag = Stopwatch.GetElapsedTime(scheduled, observation.StartAt).TotalMilliseconds;
            try
            {
                ItemResult[] result = await test.Run(work, observation);
                if (!result.SequenceEqual(baseline))
                    throw new InvalidOperationException("An admitted batch failed its result check.");
                return new Batch(arrival, "completed", lag,
                    observation.CompletionMilliseconds().Select(ms => ms + lag).ToArray(), observation.Queue.Peak);
            }
            catch (Exception ex) when (ex is OperationCanceledException or HttpRequestException)
            {
                return new Batch(arrival, "failed", lag, [], observation.Queue.Peak);
            }
            finally
            {
                admission.Release();
            }
        }
    }

    private static async Task WaitUntilAsync(long scheduled)
    {
        TimeSpan remaining;
        while ((remaining = Stopwatch.GetElapsedTime(Stopwatch.GetTimestamp(), scheduled)) > TimeSpan.Zero)
            await Task.Delay(remaining > TimeSpan.FromMilliseconds(1) ? remaining : TimeSpan.FromMilliseconds(1));
    }

    private static TimeSpan CpuTime(Process process)
    {
        process.Refresh();
        return process.TotalProcessorTime;
    }

    private static double P95(double[] values)
    {
        Array.Sort(values);
        return values[(int)Math.Ceiling(values.Length * 0.95) - 1];
    }
}
