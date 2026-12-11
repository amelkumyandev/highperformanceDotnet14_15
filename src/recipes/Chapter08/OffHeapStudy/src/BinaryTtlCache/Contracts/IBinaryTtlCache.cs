namespace ManagedVsOffHeap.BinaryTtlCache;

public delegate void CacheValueReader<TState>(ReadOnlySpan<byte> value, TState state);

public interface IBinaryTtlCache : IDisposable
{
    bool Put(ulong key, ReadOnlySpan<byte> value, TimeSpan ttl);

    bool TryRead<TState>(ulong key, TState state, CacheValueReader<TState> reader);

    bool Remove(ulong key);

    int RemoveExpired();

    int EvictToByteBudget(long targetBytes);

    BinaryCacheMetrics GetMetrics();
}
