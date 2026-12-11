using BenchmarkDotNet.Attributes;
using ManagedVsOffHeap.BinaryTtlCache;
using ManagedVsOffHeap.BinaryTtlCache.Managed;
using ManagedVsOffHeap.BinaryTtlCache.OffHeap;

namespace ManagedVsOffHeap.Benchmarks;

[MemoryDiagnoser]
public class BinaryTtlCacheMutationBenchmarks : IDisposable
{
    private const int Operations = 256;
    private const int HotKeyCount = 64;
    private IBinaryTtlCache _cache = null!;
    private byte[] _value256 = null!;

    [Params(CacheStorageMode.ManagedGc, CacheStorageMode.OffHeap)]
    public CacheStorageMode Mode { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        BinaryCacheOptions options = new()
        {
            ByteBudget = 64L * 1024 * 1024,
            PageBytes = 2 * 1024 * 1024,
            ZeroOnRelease = false,
        };
        _cache = Mode switch
        {
            CacheStorageMode.ManagedGc => new ManagedBinaryTtlCache(options),
            CacheStorageMode.OffHeap => new OffHeapBinaryTtlCache(options),
            _ => throw new ArgumentOutOfRangeException(),
        };
        _value256 = CreatePayload(256, 256);

        for (int key = 0; key < HotKeyCount; key++)
        {
            if (!_cache.Put((ulong)(2_000_000 + key), _value256, TimeSpan.FromHours(1)) ||
                !_cache.Put((ulong)(3_000_000 + key), _value256, TimeSpan.FromHours(1)))
            {
                throw new InvalidOperationException("Unable to preload the mutation hot sets.");
            }
        }
    }

    [GlobalCleanup]
    public void Cleanup() => _cache.Dispose();

    [Benchmark(OperationsPerInvoke = Operations)]
    public int Replace256BHotSet()
    {
        int stored = 0;
        for (int operation = 0; operation < Operations; operation++)
        {
            stored += _cache.Put(
                (ulong)(2_000_000 + (operation & (HotKeyCount - 1))),
                _value256,
                TimeSpan.FromHours(1)) ? 1 : 0;
        }

        return stored;
    }

    [Benchmark(OperationsPerInvoke = Operations)]
    public int RemoveAndReuse256B()
    {
        int stored = 0;
        for (int operation = 0; operation < Operations; operation++)
        {
            ulong key = (ulong)(3_000_000 + (operation & (HotKeyCount - 1)));
            _cache.Remove(key);
            stored += _cache.Put(key, _value256, TimeSpan.FromHours(1)) ? 1 : 0;
        }

        return stored;
    }

    public void Dispose()
    {
        _cache?.Dispose();
        GC.SuppressFinalize(this);
    }

    private static byte[] CreatePayload(int size, int seed)
    {
        byte[] value = new byte[size];
        new Random(seed).NextBytes(value);
        return value;
    }
}
