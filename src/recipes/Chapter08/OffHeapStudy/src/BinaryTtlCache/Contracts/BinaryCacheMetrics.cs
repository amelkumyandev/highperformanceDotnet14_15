using ManagedVsOffHeap.Storage;

namespace ManagedVsOffHeap.BinaryTtlCache;

public sealed record BinaryCacheMetrics(
    StorageMetrics Storage,
    long ItemCount,
    long ExpiredCount,
    long EvictedCount,
    long ReplacementCount);
