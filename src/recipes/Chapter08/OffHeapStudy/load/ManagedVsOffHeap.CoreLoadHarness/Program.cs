using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using HdrHistogram;
using ManagedVsOffHeap.BinaryTtlCache;
using ManagedVsOffHeap.BinaryTtlCache.Managed;
using ManagedVsOffHeap.BinaryTtlCache.OffHeap;

Arguments parsed = Arguments.Parse(args);
Directory.CreateDirectory(parsed.Output);
long plannedDatasetBytes = parsed.DatasetMiB * 1024L * 1024;
PayloadCatalog plannedPayloadCatalog = PayloadCatalog.Create(
    parsed.PayloadProfile,
    parsed.Seed,
    plannedDatasetBytes);
PreloadPlan plannedPreload = PreloadPlan.Create(
    plannedDatasetBytes,
    plannedPayloadCatalog.Payloads,
    pageBytes: 2 * 1024 * 1024);
LoadPlanSummary loadPlan = LoadPlanSummary.Create(parsed, plannedPayloadCatalog, plannedPreload);
await File.WriteAllTextAsync(
    Path.Combine(parsed.Output, "load-plan.json"),
    JsonSerializer.Serialize(loadPlan, JsonOptions.Default));

if (parsed.PlanOnly)
{
    return 0;
}

if (parsed.SingleMode is null)
{
    List<RunOrder> order = [];
    Random random = new(parsed.Seed);
    for (int repetition = 0; repetition < parsed.Repetitions; repetition++)
    {
        foreach (string mode in parsed.Modes.OrderBy(_ => random.Next()))
        {
            order.Add(new RunOrder(repetition, mode));
        }
    }

    await File.WriteAllTextAsync(
        Path.Combine(parsed.Output, "execution-order.json"),
        JsonSerializer.Serialize(order, JsonOptions.Default));

    List<LoadResult> results = [];
    foreach (RunOrder run in order)
    {
        string childOutput = Path.Combine(parsed.Output, $"rep-{run.Repetition:D2}-{run.Mode}");
        Directory.CreateDirectory(childOutput);
        ProcessStartInfo startInfo = new(Environment.ProcessPath!) { UseShellExecute = false };
        foreach (string argument in args)
        {
            startInfo.ArgumentList.Add(argument);
        }

        startInfo.ArgumentList.Add("--single-mode");
        startInfo.ArgumentList.Add(run.Mode);
        startInfo.ArgumentList.Add("--repetition");
        startInfo.ArgumentList.Add(run.Repetition.ToString(CultureInfo.InvariantCulture));
        startInfo.ArgumentList.Add("--output");
        startInfo.ArgumentList.Add(childOutput);
        using Process process = Process.Start(startInfo) ??
            throw new InvalidOperationException("Unable to start an isolated load process.");
        await process.WaitForExitAsync();
        if (process.ExitCode != 0)
        {
            return process.ExitCode;
        }

        LoadResult result = JsonSerializer.Deserialize<LoadResult>(
            await File.ReadAllTextAsync(Path.Combine(childOutput, "core-load-result.json")))
            ?? throw new InvalidDataException("The child load result was empty.");
        results.Add(result);
    }

    await File.WriteAllTextAsync(
        Path.Combine(parsed.Output, "core-load-summary.json"),
        JsonSerializer.Serialize(results, JsonOptions.Default));
    return 0;
}

LoadResult childResult = Run(parsed.SingleMode, parsed, plannedPayloadCatalog, plannedPreload);
await File.WriteAllTextAsync(
    Path.Combine(parsed.Output, "core-load-result.json"),
    JsonSerializer.Serialize(childResult, JsonOptions.Default));
return childResult.Errors == 0 ? 0 : 1;

static LoadResult Run(
    string mode,
    Arguments arguments,
    PayloadCatalog payloadCatalog,
    PreloadPlan preloadPlan)
{
    long datasetBytes = preloadPlan.LogicalBytes;
    long keyCount = preloadPlan.RecordCount;
    BinaryCacheOptions options = new()
    {
        ByteBudget = preloadPlan.ExpectedLiveBytes,
        PageBytes = 2 * 1024 * 1024,
        ZeroOnRelease = false,
    };
    using IBinaryTtlCache cache = mode switch
    {
        "managed-gc" => new ManagedBinaryTtlCache(options),
        "off-heap" => new OffHeapBinaryTtlCache(options),
        _ => throw new ArgumentException($"Unknown mode '{mode}'."),
    };

    Stopwatch preloadDuration = Stopwatch.StartNew();
    long progressInterval = Math.Max(100_000, keyCount / 20);
    for (long key = 0; key < keyCount; key++)
    {
        if (!cache.Put(
            checked((ulong)key),
            preloadPlan.GetPayload(key),
            TimeSpan.FromMinutes(30)))
        {
            throw new InvalidOperationException($"Dataset preload failed at key {key}.");
        }

        if ((key + 1) % progressInterval == 0 || key + 1 == keyCount)
        {
            Console.WriteLine(
                "Preload {0}: {1:N0}/{2:N0} records ({3:P0})",
                mode,
                key + 1,
                keyCount,
                (double)(key + 1) / keyCount);
        }
    }

    preloadDuration.Stop();
    BinaryCacheMetrics preloadMetrics = cache.GetMetrics();
    if (preloadMetrics.ItemCount != keyCount ||
        preloadMetrics.Storage.LogicalBytes != preloadPlan.LogicalBytes ||
        preloadMetrics.Storage.LiveBytes != preloadPlan.ExpectedLiveBytes ||
        preloadMetrics.Storage.ReservedBytes != preloadPlan.ExpectedReservedBytes)
    {
        throw new InvalidOperationException(
            "Preload accounting did not match the declared load plan. " +
            $"items={preloadMetrics.ItemCount}/{keyCount}, " +
            $"logical={preloadMetrics.Storage.LogicalBytes}/{preloadPlan.LogicalBytes}, " +
            $"live={preloadMetrics.Storage.LiveBytes}/{preloadPlan.ExpectedLiveBytes}, " +
            $"reserved={preloadMetrics.Storage.ReservedBytes}/{preloadPlan.ExpectedReservedBytes}.");
    }

    ForceFullGc();
    Process process = Process.GetCurrentProcess();
    process.Refresh();
    long preloadWorkingSetBytes = process.WorkingSet64;
    long preloadPrivateBytes = process.PrivateMemorySize64;
    long preloadManagedHeapBytes = GC.GetGCMemoryInfo().HeapSizeBytes;

    Random random = new(arguments.Seed + arguments.Repetition);
    OperationCounters counters = new();
    for (int operation = 0; operation < 20_000; operation++)
    {
        ExecuteOperation(cache, random, payloadCatalog.Payloads, keyCount, counters);
    }

    ForceFullGc();

    long allocatedBefore = GC.GetTotalAllocatedBytes(precise: false);
    int gen0Before = GC.CollectionCount(0);
    int gen1Before = GC.CollectionCount(1);
    int gen2Before = GC.CollectionCount(2);
    process.Refresh();
    long workingSetBefore = process.WorkingSet64;
    long privateBytesBefore = process.PrivateMemorySize64;

    LongHistogram histogram = new(60_000_000, 3);
    long operations = 0;
    long errorsBefore = counters.Errors;
    long readHitsBefore = counters.ReadHits;
    long readMissesBefore = counters.ReadMisses;
    Stopwatch duration = Stopwatch.StartNew();
    while (duration.Elapsed < arguments.Duration)
    {
        long started = Stopwatch.GetTimestamp();
        ExecuteOperation(cache, random, payloadCatalog.Payloads, keyCount, counters);
        histogram.RecordValue(Math.Max(1, ElapsedMicroseconds(started)));
        operations++;
    }

    duration.Stop();
    process.Refresh();
    GCMemoryInfo gc = GC.GetGCMemoryInfo();
    BinaryCacheMetrics metrics = cache.GetMetrics();
    return new LoadResult(
        mode,
        arguments.Repetition,
        arguments.Seed,
        arguments.PayloadProfile,
        payloadCatalog.Sizes,
        preloadPlan.RecordCount,
        datasetBytes,
        preloadPlan.ExpectedLiveBytes,
        preloadPlan.ExpectedReservedBytes,
        preloadPlan.EstimatedControlBytes,
        preloadDuration.Elapsed.TotalSeconds,
        preloadWorkingSetBytes,
        preloadPrivateBytes,
        preloadManagedHeapBytes,
        preloadMetrics,
        duration.Elapsed.TotalSeconds,
        operations,
        operations / duration.Elapsed.TotalSeconds,
        counters.Errors - errorsBefore,
        counters.ReadHits - readHitsBefore,
        counters.ReadMisses - readMissesBefore,
        histogram.GetValueAtPercentile(50),
        histogram.GetValueAtPercentile(95),
        histogram.GetValueAtPercentile(99),
        histogram.GetValueAtPercentile(99.9),
        histogram.GetMaxValue(),
        GC.GetTotalAllocatedBytes(precise: false) - allocatedBefore,
        GC.CollectionCount(0) - gen0Before,
        GC.CollectionCount(1) - gen1Before,
        GC.CollectionCount(2) - gen2Before,
        workingSetBefore,
        process.WorkingSet64,
        privateBytesBefore,
        process.PrivateMemorySize64,
        gc.HeapSizeBytes,
        gc.FragmentedBytes,
        metrics);
}

static void ExecuteOperation(
    IBinaryTtlCache cache,
    Random random,
    IReadOnlyList<byte[]> payloads,
    long keyCount,
    OperationCounters counters)
{
    ulong key = checked((ulong)random.NextInt64(checked(keyCount * 2)));
    int operation = random.Next(100);
    if (operation < 80)
    {
        bool found = cache.TryRead(
            key,
            counters,
            static (value, state) => state.Checksum += value[0] + value[^1] + value.Length);
        if (found)
        {
            counters.ReadHits++;
        }
        else
        {
            counters.ReadMisses++;
        }
    }
    else if (operation < 95)
    {
        byte[] payload = payloads[checked((int)(key % (ulong)payloads.Count))];
        if (!cache.Put(key, payload, TimeSpan.FromMinutes(30)))
        {
            counters.Errors++;
        }
    }
    else
    {
        cache.Remove(key);
    }
}

static long ElapsedMicroseconds(long started) =>
    (long)Math.Ceiling((Stopwatch.GetTimestamp() - started) * 1_000_000d / Stopwatch.Frequency);

static void ForceFullGc()
{
    GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
    GC.WaitForPendingFinalizers();
    GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
}

internal sealed class OperationCounters
{
    internal long Errors;
    internal long ReadHits;
    internal long ReadMisses;
    internal long Checksum;
}

internal sealed record RunOrder(int Repetition, string Mode);

internal sealed record LoadResult(
    string Mode,
    int Repetition,
    int Seed,
    string PayloadProfile,
    int[] PayloadSizesBytes,
    long PreloadItemCount,
    long DatasetBytes,
    long CacheByteBudget,
    long ExpectedReservedBytes,
    long EstimatedControlBytes,
    double PreloadDurationSeconds,
    long PreloadWorkingSetBytes,
    long PreloadPrivateBytes,
    long PreloadManagedHeapBytes,
    BinaryCacheMetrics PreloadMetrics,
    double DurationSeconds,
    long Operations,
    double OperationsPerSecond,
    long Errors,
    long ReadHits,
    long ReadMisses,
    long P50Microseconds,
    long P95Microseconds,
    long P99Microseconds,
    long P999Microseconds,
    long MaximumMicroseconds,
    long ManagedAllocatedBytes,
    int Gen0Collections,
    int Gen1Collections,
    int Gen2Collections,
    long WorkingSetBeforeBytes,
    long WorkingSetAfterBytes,
    long PrivateBytesBefore,
    long PrivateBytesAfter,
    long ManagedHeapBytes,
    long ManagedFragmentedBytes,
    BinaryCacheMetrics StorageMetrics);

internal sealed record Arguments(
    string[] Modes,
    string? SingleMode,
    int Repetition,
    int Repetitions,
    int Seed,
    int DatasetMiB,
    TimeSpan Duration,
    string PayloadProfile,
    bool PlanOnly,
    string Output)
{
    internal static Arguments Parse(string[] args)
    {
        Dictionary<string, string> values = new(StringComparer.OrdinalIgnoreCase);
        for (int index = 0; index < args.Length; index += 2)
        {
            if (index + 1 >= args.Length || !args[index].StartsWith("--", StringComparison.Ordinal))
            {
                throw new ArgumentException($"Invalid argument near '{args[index]}'.");
            }

            values[args[index][2..]] = args[index + 1];
        }

        string profile = values.GetValueOrDefault("profile", "ci-smoke");
        TimeSpan duration = profile switch
        {
            "ci-smoke" => TimeSpan.FromSeconds(5),
            "standard" => TimeSpan.FromSeconds(30),
            "soak" => TimeSpan.FromHours(2),
            _ => throw new ArgumentException($"Unknown profile '{profile}'."),
        };
        if (values.TryGetValue("duration", out string? durationText))
        {
            duration = TimeSpan.Parse(durationText, CultureInfo.InvariantCulture);
        }

        int datasetMiB = int.Parse(values.GetValueOrDefault("dataset-mib", "32"), CultureInfo.InvariantCulture);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(datasetMiB);
        string payloadProfile = values.GetValueOrDefault("payload-profile", "baseline-256").ToLowerInvariant();
        if (payloadProfile is not ("baseline-256" or "large-hot-values" or "capacity-fixed-1k"))
        {
            throw new ArgumentException(
                "Payload profile must be baseline-256, large-hot-values, or capacity-fixed-1k.");
        }

        return new Arguments(
            values.GetValueOrDefault("modes", "managed-gc,off-heap")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
            values.GetValueOrDefault("single-mode"),
            int.Parse(values.GetValueOrDefault("repetition", "0"), CultureInfo.InvariantCulture),
            int.Parse(values.GetValueOrDefault("repetitions", "3"), CultureInfo.InvariantCulture),
            int.Parse(values.GetValueOrDefault("seed", "424242"), CultureInfo.InvariantCulture),
            datasetMiB,
            duration,
            payloadProfile,
            bool.Parse(values.GetValueOrDefault("plan-only", "false")),
            Path.GetFullPath(values.GetValueOrDefault("output", "artifacts/load/core")));
    }
}

internal sealed record PayloadCatalog(int[] Sizes, byte[][] Payloads)
{
    internal static PayloadCatalog Create(string profile, int seed, long datasetBytes)
    {
        int[] sizes = profile switch
        {
            "baseline-256" => [256],
            "large-hot-values" =>
            [
                8 * 1024,
                16 * 1024,
                64 * 1024,
                128 * 1024,
                256 * 1024,
                512 * 1024,
                1024 * 1024,
            ],
            "capacity-fixed-1k" => [CapacityScaleProfile.PayloadBytes],
            _ => throw new ArgumentException($"Unknown payload profile '{profile}'.", nameof(profile)),
        };
        if (profile == "capacity-fixed-1k")
        {
            const long bytesPerGiB = 1024L * 1024 * 1024;
            if (datasetBytes % bytesPerGiB != 0)
            {
                throw new ArgumentException(
                    "The capacity-fixed-1k profile requires a whole-GiB logical dataset.",
                    nameof(datasetBytes));
            }

            _ = CapacityScaleProfile.Create(checked((int)(datasetBytes / bytesPerGiB)));
        }

        byte[][] payloads = sizes
            .Select(size => CreatePayload(size, seed + size))
            .ToArray();
        return new PayloadCatalog(sizes, payloads);
    }

    private static byte[] CreatePayload(int size, int seed)
    {
        byte[] payload = new byte[size];
        new Random(seed).NextBytes(payload);
        return payload;
    }
}

internal sealed class PreloadPlan
{
    private readonly byte[][] _payloads;
    private readonly int[] _tailPayloadIndexes;
    private readonly long _fullCycleRecordCount;

    private PreloadPlan(
        byte[][] payloads,
        int[] tailPayloadIndexes,
        long fullCycleRecordCount,
        long recordCount,
        long logicalBytes,
        long expectedLiveBytes,
        long expectedReservedBytes,
        long estimatedControlBytes,
        PayloadLayout[] layout)
    {
        _payloads = payloads;
        _tailPayloadIndexes = tailPayloadIndexes;
        _fullCycleRecordCount = fullCycleRecordCount;
        RecordCount = recordCount;
        LogicalBytes = logicalBytes;
        ExpectedLiveBytes = expectedLiveBytes;
        ExpectedReservedBytes = expectedReservedBytes;
        EstimatedControlBytes = estimatedControlBytes;
        Layout = layout;
    }

    internal long RecordCount { get; }

    internal long LogicalBytes { get; }

    internal long ExpectedLiveBytes { get; }

    internal long ExpectedReservedBytes { get; }

    internal long EstimatedControlBytes { get; }

    internal PayloadLayout[] Layout { get; }

    internal byte[] GetPayload(long ordinal)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(ordinal);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(ordinal, RecordCount);

        if (ordinal < _fullCycleRecordCount)
        {
            return _payloads[checked((int)(ordinal % _payloads.Length))];
        }

        int tailOffset = checked((int)(ordinal - _fullCycleRecordCount));
        return _payloads[_tailPayloadIndexes[tailOffset]];
    }

    internal static PreloadPlan Create(long datasetBytes, byte[][] payloads, int pageBytes)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(datasetBytes);
        ArgumentOutOfRangeException.ThrowIfZero(payloads.Length);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageBytes);

        long cycleBytes = payloads.Sum(static payload => (long)payload.Length);
        long fullCycles = datasetBytes / cycleBytes;
        long remaining = datasetBytes % cycleBytes;
        List<int> tailPayloadIndexes = [];
        int sequence = 0;
        while (remaining != 0)
        {
            int selectedIndex = sequence % payloads.Length;
            if (payloads[selectedIndex].Length > remaining)
            {
                selectedIndex = -1;
                int selectedLength = -1;
                for (int index = 0; index < payloads.Length; index++)
                {
                    int candidateLength = payloads[index].Length;
                    if (candidateLength <= remaining && candidateLength > selectedLength)
                    {
                        selectedIndex = index;
                        selectedLength = candidateLength;
                    }
                }

                if (selectedIndex < 0)
                {
                    throw new InvalidOperationException(
                        $"No payload size can exactly complete the remaining {remaining} dataset bytes.");
                }
            }

            tailPayloadIndexes.Add(selectedIndex);
            remaining -= payloads[selectedIndex].Length;
            sequence++;
        }

        long[] payloadCounts = new long[payloads.Length];
        for (int index = 0; index < payloadCounts.Length; index++)
        {
            payloadCounts[index] = fullCycles;
        }

        foreach (int payloadIndex in tailPayloadIndexes)
        {
            payloadCounts[payloadIndex]++;
        }

        PayloadLayout[] layout = payloads
            .Select((payload, index) => new PayloadLayout(
                payload.Length,
                CacheSizeClasses.GetClassSize(payload.Length),
                payloadCounts[index]))
            .ToArray();
        long expectedLiveBytes = layout.Sum(static item => checked(item.RecordCount * item.AllocationBytes));
        long expectedReservedBytes = layout
            .GroupBy(static item => item.AllocationBytes)
            .Sum(group =>
            {
                int allocationBytes = group.Key;
                long recordCount = group.Sum(static item => item.RecordCount);
                int pageCapacity = Math.Max(pageBytes, allocationBytes);
                int slotsPerPage = pageCapacity / allocationBytes;
                long pageCount = checked((recordCount + slotsPerPage - 1) / slotsPerPage);
                return checked(pageCount * pageCapacity);
            });
        long fullCycleRecordCount = checked(fullCycles * payloads.Length);
        long recordCount = checked(fullCycleRecordCount + tailPayloadIndexes.Count);
        long estimatedControlBytes = checked(
            recordCount * CapacityScaleProfile.EstimatedControlBytesPerRecord);

        return new PreloadPlan(
            payloads,
            [.. tailPayloadIndexes],
            fullCycleRecordCount,
            recordCount,
            datasetBytes,
            expectedLiveBytes,
            expectedReservedBytes,
            estimatedControlBytes,
            layout);
    }
}

internal sealed record PayloadLayout(int PayloadBytes, int AllocationBytes, long RecordCount);

internal sealed record LoadPlanSummary(
    int SchemaVersion,
    string PayloadProfile,
    int DatasetMiB,
    long LogicalDatasetBytes,
    int PageBytes,
    long CacheByteBudget,
    long PreloadRecordCount,
    int[] PayloadSizesBytes,
    PayloadLayout[] PayloadLayout,
    long ExpectedLiveBytes,
    long ExpectedReservedBytes,
    long EstimatedControlBytes,
    int EstimatedControlBytesPerRecord,
    long EstimatedEngineFootprintBytes)
{
    internal static LoadPlanSummary Create(
        Arguments arguments,
        PayloadCatalog payloadCatalog,
        PreloadPlan preloadPlan) =>
        new(
            SchemaVersion: 1,
            arguments.PayloadProfile,
            arguments.DatasetMiB,
            preloadPlan.LogicalBytes,
            PageBytes: 2 * 1024 * 1024,
            CacheByteBudget: preloadPlan.ExpectedLiveBytes,
            preloadPlan.RecordCount,
            payloadCatalog.Sizes,
            preloadPlan.Layout,
            preloadPlan.ExpectedLiveBytes,
            preloadPlan.ExpectedReservedBytes,
            preloadPlan.EstimatedControlBytes,
            CapacityScaleProfile.EstimatedControlBytesPerRecord,
            checked(preloadPlan.ExpectedReservedBytes + preloadPlan.EstimatedControlBytes));
}

internal static class JsonOptions
{
    internal static readonly JsonSerializerOptions Default = new() { WriteIndented = true };
}
