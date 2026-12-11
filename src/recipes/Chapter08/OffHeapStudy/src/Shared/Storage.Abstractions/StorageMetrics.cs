namespace ManagedVsOffHeap.Storage;

public sealed record StorageMetrics(
    long LogicalBytes,
    long LiveBytes,
    long ReservedBytes,
    long CommittedBytes,
    long RetiredBytes,
    long HighWaterBytes,
    long AllocationCount,
    long FreeCount,
    long AllocationFailures,
    long ActiveReaders,
    long RetiredPages,
    TimeSpan OldestRetirementAge,
    double FragmentationRatio,
    long GenerationMismatches,
    long BoundsRejections);
