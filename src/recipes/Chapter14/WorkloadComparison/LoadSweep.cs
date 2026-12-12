using System.Diagnostics;
using System.Globalization;
using System.Net;

internal static class LoadSweep
{
    private const int Seconds = 4;
    private const int Rounds = 3;
    private const int PendingBatches = 4;

    private sealed record Case(string Name, Func<BatchWork, BatchObservation, Task<ItemResult[]>> Run);
    private sealed record Batch(int Arrival, string Status, double PacerLagMs, double ReceiveLagMs,
        double[] ItemMs, int QueuePeak);

    private static readonly Case[] Cases =
    [
        new("Fused8", (work, observation) => work.Bound(8, compress: true, observation)),
        new("Staged8Io4Cpu", (work, observation) => work.Staged(8, 4, observation)),
        new("Staged8Io8Cpu", (work, observation) => work.Staged(8, 8, observation))
    ];

    internal static async Task RunAsync(Uri address, string output, long pacerMask, long workloadMask, int serverPid)
    {
        if (!OperatingSystem.IsWindows() || !Stopwatch.IsHighResolution)
            throw new PlatformNotSupportedException("This fixture uses the Windows high-resolution clock and affinity.");
        using var process = Process.GetCurrentProcess();
        process.ProcessorAffinity = new IntPtr(workloadMask);
        using var pacer = new ArrivalPacer(pacerMask);
        await pacer.ConnectAsync();
        File.WriteAllText(Path.Combine(output, "isolation.txt"),
            $"Payload PID {serverPid}; worker PID {process.Id}; pacer PID {pacer.ProcessId}. " +
            $"Pacer affinity 0x{pacerMask:X}; workload and payload affinity 0x{workloadMask:X}.");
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

        using var summary = new StreamWriter(Path.Combine(output, "sweep.csv"));
        using var samples = new StreamWriter(Path.Combine(output, "arrivals.csv"));
        summary.WriteLine("RateBatchesPerSec,Case,Round,OfferedBatches,SuccessfulBatches,RejectedBatches,FailedBatches,ItemsPerSecond,P95ItemMs,WorkerCpuMsPerItem,QueueSamplePeak,P95PacerLagMs,P95ReceiveLagMs,ElapsedMs");
        samples.WriteLine("RateBatchesPerSec,Case,Round,Arrival,Status,PacerLagMs,ReceiveLagMs,QueueSamplePeak,ItemCompletionMs");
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
                    long start = Stopwatch.GetTimestamp() + Stopwatch.Frequency / 10;
                    Batch[] batches = await RunWindowAsync(work, test, pacer, start, rate, baseline);
                    double elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                    double cpu = (CpuTime(process) - before).TotalMilliseconds;
                    double[] items = batches.SelectMany(batch => batch.ItemMs).ToArray();
                    if (items.Length == 0)
                        throw new InvalidOperationException("A measurement window completed no valid work.");
                    int successful = batches.Count(batch => batch.Status == "completed");
                    int rejected = batches.Count(batch => batch.Status == "rejected");
                    int failed = batches.Length - successful - rejected;
                    summary.WriteLine(FormattableString.Invariant(
                        $"{rate},{test.Name},{round + 1},{batches.Length},{successful},{rejected},{failed},{items.Length * 1000 / elapsed:F6},{P95(items):F6},{cpu / items.Length:F6},{batches.Max(batch => batch.QueuePeak)},{P95(batches.Select(batch => batch.PacerLagMs).ToArray()):F6},{P95(batches.Select(batch => batch.ReceiveLagMs).ToArray()):F6},{elapsed:F6}"));
                    foreach (Batch batch in batches)
                    {
                        string times = string.Join(' ', batch.ItemMs.Select(ms => ms.ToString("F6", CultureInfo.InvariantCulture)));
                        samples.WriteLine(FormattableString.Invariant(
                            $"{rate},{test.Name},{round + 1},{batch.Arrival},{batch.Status},{batch.PacerLagMs:F6},{batch.ReceiveLagMs:F6},{batch.QueuePeak},{times}"));
                    }
                    Console.WriteLine($"{test.Name} rate={rate} round={round + 1} completed={successful} rejected={rejected} failed={failed}");
                }
            }
        }
    }

    private static async Task<Batch[]> RunWindowAsync(BatchWork work, Case test, ArrivalPacer pacer, long start, int rate,
        ItemResult[] baseline)
    {
        using var admission = new SemaphoreSlim(PendingBatches);
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(Seconds + 15));
        var tasks = new Task<Batch>[Seconds * rate];
        var frame = new byte[8];
        int submitted = 0;
        await pacer.BeginAsync(start, rate, tasks.Length, deadline.Token);
        try
        {
            for (int i = 0; i < tasks.Length; i++)
            {
                long scheduled = ArrivalPacer.DueAt(start, i, rate);
                long sent = await pacer.ReadSentAsync(frame, deadline.Token);
                long received = Stopwatch.GetTimestamp();
                if (sent < scheduled || received < sent)
                    throw new InvalidDataException("The pacing timestamps are out of order.");
                double pacerLag = Stopwatch.GetElapsedTime(scheduled, sent).TotalMilliseconds;
                double receiveLag = Stopwatch.GetElapsedTime(sent, received).TotalMilliseconds;
                tasks[i] = admission.Wait(0)
                    ? RunBatchAsync(i, scheduled, pacerLag, receiveLag)
                    : Task.FromResult(new Batch(i, "rejected", pacerLag, receiveLag, [], 0));
                submitted++;
            }
            TimeSpan remaining = Stopwatch.GetElapsedTime(Stopwatch.GetTimestamp(), start + Seconds * Stopwatch.Frequency);
            if (remaining > TimeSpan.Zero)
                await Task.Delay(remaining);
        }
        finally
        {
            await Task.WhenAll(tasks.AsMemory(0, submitted).ToArray());
        }
        return await Task.WhenAll(tasks);

        async Task<Batch> RunBatchAsync(int arrival, long scheduled, double pacerLag, double receiveLag)
        {
            var observation = new BatchObservation(trackQueue: true);
            double lag = Stopwatch.GetElapsedTime(scheduled, observation.StartAt).TotalMilliseconds;
            try
            {
                ItemResult[] result = await test.Run(work, observation);
                if (!result.SequenceEqual(baseline))
                    throw new InvalidOperationException("An admitted batch failed its result check.");
                return new Batch(arrival, "completed", pacerLag, receiveLag,
                    observation.CompletionMilliseconds().Select(ms => ms + lag).ToArray(), observation.Queue.Peak);
            }
            catch (Exception ex) when (ex is OperationCanceledException or HttpRequestException)
            {
                return new Batch(arrival, "failed", pacerLag, receiveLag, [], observation.Queue.Peak);
            }
            finally
            {
                admission.Release();
            }
        }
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
