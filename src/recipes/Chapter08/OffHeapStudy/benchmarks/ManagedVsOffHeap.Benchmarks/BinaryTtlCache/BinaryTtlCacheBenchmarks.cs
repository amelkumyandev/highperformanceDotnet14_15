using System.Numerics;
using BenchmarkDotNet.Attributes;
using ManagedVsOffHeap.BinaryTtlCache;
using ManagedVsOffHeap.BinaryTtlCache.Managed;
using ManagedVsOffHeap.BinaryTtlCache.OffHeap;

namespace ManagedVsOffHeap.Benchmarks;

public enum CacheStorageMode
{
    ManagedGc,
    OffHeap,
}

[MemoryDiagnoser]
public class BinaryTtlCacheBenchmarks : IDisposable
{
    private const int Operations = 64;
    private const int HotSetTargetBytes = 32 * 1024 * 1024;
    private const int MaximumHotKeys = 4096;
    private const int MinimumHotKeys = 32;
    private IBinaryTtlCache _cache = null!;
    private byte[] _payload = null!;
    private ulong[] _keys = null!;
    private long _checksum;

    [Params(CacheStorageMode.ManagedGc, CacheStorageMode.OffHeap)]
    public CacheStorageMode Mode { get; set; }

    [Params(
        64,
        4 * 1024,
        8 * 1024,
        16 * 1024,
        64 * 1024,
        128 * 1024,
        256 * 1024,
        512 * 1024,
        1024 * 1024)]
    public int PayloadBytes { get; set; }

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

        _payload = CreatePayload(PayloadBytes, PayloadBytes);
        int requestedKeyCount = Math.Clamp(
            HotSetTargetBytes / PayloadBytes,
            MinimumHotKeys,
            MaximumHotKeys);
        int keyCount = 1 << BitOperations.Log2((uint)requestedKeyCount);
        _keys = Enumerable.Range(0, keyCount)
            .Select(static value => (ulong)(1_000_000 + value))
            .ToArray();

        foreach (ulong key in _keys)
        {
            if (!_cache.Put(key, _payload, TimeSpan.FromHours(1)))
            {
                throw new InvalidOperationException(
                    $"Unable to preload the {PayloadBytes}-byte hot set at key {key}.");
            }
        }
    }

    [GlobalCleanup]
    public void Cleanup() => _cache.Dispose();

    [Benchmark(OperationsPerInvoke = Operations)]
    public long ReadHotSetByPayloadSize()
    {
        _checksum = 0;
        for (int operation = 0; operation < Operations; operation++)
        {
            ulong key = _keys[operation & (_keys.Length - 1)];
            if (!_cache.TryRead(key, this, static (value, benchmark) => benchmark.Consume(value)))
            {
                throw new InvalidOperationException($"The preloaded hot key {key} was not found.");
            }
        }

        return _checksum;
    }

    public void Dispose()
    {
        _cache?.Dispose();
        GC.SuppressFinalize(this);
    }

    private void Consume(ReadOnlySpan<byte> value)
    {
        long checksum = _checksum + value.Length + value[^1];
        for (int offset = 0; offset < value.Length; offset += 64)
        {
            checksum += value[offset];
        }

        _checksum = checksum;
    }

    private static byte[] CreatePayload(int size, int seed)
    {
        byte[] value = new byte[size];
        new Random(seed).NextBytes(value);
        return value;
    }
}
