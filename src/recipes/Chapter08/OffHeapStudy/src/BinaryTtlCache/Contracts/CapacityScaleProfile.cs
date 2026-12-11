namespace ManagedVsOffHeap.BinaryTtlCache;

/// <summary>
/// Defines the fixed-record capacity profile used to scale logical data and
/// index cardinality together without introducing size-class fragmentation.
/// </summary>
public static class CapacityScaleProfile
{
    public const int PayloadBytes = 1024;

    // This is an admission-planning allowance, not a claim about the CLR's
    // exact object layout. It covers the shared dictionary, two priority
    // queues, slot metadata, and growth/transient overhead per logical record.
    public const int EstimatedControlBytesPerRecord = 384;

    public static CapacityScalePlan Create(int datasetGiB)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(datasetGiB);

        const long bytesPerGiB = 1024L * 1024 * 1024;
        long logicalBytes = checked(datasetGiB * bytesPerGiB);
        if (logicalBytes % PayloadBytes != 0)
        {
            throw new ArgumentException(
                $"Dataset bytes must be divisible by the fixed {PayloadBytes}-byte payload.",
                nameof(datasetGiB));
        }

        long recordCount = logicalBytes / PayloadBytes;
        int allocationBytes = CacheSizeClasses.GetClassSize(PayloadBytes);
        long liveBytes = checked(recordCount * allocationBytes);
        long estimatedControlBytes = checked(recordCount * EstimatedControlBytesPerRecord);

        return new CapacityScalePlan(
            datasetGiB,
            logicalBytes,
            PayloadBytes,
            allocationBytes,
            recordCount,
            liveBytes,
            estimatedControlBytes,
            checked(liveBytes + estimatedControlBytes));
    }
}

public sealed record CapacityScalePlan(
    int DatasetGiB,
    long LogicalBytes,
    int PayloadBytes,
    int AllocationBytes,
    long RecordCount,
    long ExpectedLiveBytes,
    long EstimatedControlBytes,
    long EstimatedEngineFootprintBytes);
