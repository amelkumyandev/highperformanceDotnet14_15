using ManagedVsOffHeap.Storage;

namespace ManagedVsOffHeap.BinaryTtlCache.Managed;

internal readonly record struct CacheEntry(
    RecordHandle Handle,
    long ExpiresAtTimestamp,
    ulong Sequence,
    int AllocationSize);

internal readonly record struct CacheQueueToken(ulong Key, ulong Sequence);
