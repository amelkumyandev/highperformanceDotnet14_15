using System.Collections.Concurrent;
using ManagedVsOffHeap.BinaryTtlCache;
using ManagedVsOffHeap.BinaryTtlCache.Managed;
using ManagedVsOffHeap.BinaryTtlCache.OffHeap;

namespace BinaryTtlCache.Tests;

public enum CacheKind
{
    Managed,
    OffHeap,
}

public sealed class BinaryTtlCacheContractTests
{
    private static readonly TimeSpan CoordinationTimeout = TimeSpan.FromSeconds(10);
    private static readonly int[] LargePayloadSizes =
    [
        8 * 1024,
        16 * 1024,
        64 * 1024,
        128 * 1024,
        256 * 1024,
        512 * 1024,
        1024 * 1024,
    ];

    public static TheoryData<CacheKind> Caches => new()
    {
        CacheKind.Managed,
        CacheKind.OffHeap,
    };

    public static TheoryData<CacheKind, int> PayloadCases
    {
        get
        {
            TheoryData<CacheKind, int> data = new();
            int[] sizes =
            [
                0,
                64,
                256,
                1024,
                4 * 1024,
                8 * 1024,
                16 * 1024,
                32 * 1024,
                64 * 1024,
                128 * 1024,
                256 * 1024,
                512 * 1024,
                1024 * 1024,
            ];
            foreach (CacheKind kind in Enum.GetValues<CacheKind>())
            {
                foreach (int size in sizes)
                {
                    data.Add(kind, size);
                }
            }

            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Caches))]
    public void EmptyCacheReportsNoItems(CacheKind kind)
    {
        using IBinaryTtlCache cache = CreateCache(kind);
        Assert.False(cache.TryRead(1, 0, static (_, _) => Assert.Fail("Missing key invoked its callback.")));
        Assert.False(cache.Remove(1));
        Assert.Equal(0, cache.RemoveExpired());
        Assert.Equal(0, cache.EvictToByteBudget(0));
        BinaryCacheMetrics metrics = cache.GetMetrics();
        Assert.Equal(0, metrics.ItemCount);
        Assert.Equal(0, metrics.Storage.LogicalBytes);
    }

    [Theory]
    [MemberData(nameof(PayloadCases))]
    public void PutThenReadReturnsIdenticalPayload(CacheKind kind, int size)
    {
        using IBinaryTtlCache cache = CreateCache(kind, byteBudget: 4L * 1024 * 1024);
        byte[] expected = CreatePayload(size, 17);
        Assert.True(cache.Put(42, expected, TimeSpan.FromHours(1)));

        byte[]? observed = null;
        Assert.True(cache.TryRead(42, 0, (value, _) => observed = value.ToArray()));
        Assert.Equal(expected, observed);
        Assert.Equal(size, cache.GetMetrics().Storage.LogicalBytes);
    }

    [Theory]
    [MemberData(nameof(Caches))]
    public void OneHotKeyCanMoveAcrossEveryRequestedLargePayloadClass(CacheKind kind)
    {
        using IBinaryTtlCache cache = CreateCache(kind, byteBudget: 8L * 1024 * 1024);
        const ulong key = 42;

        foreach (int size in LargePayloadSizes)
        {
            byte[] expected = CreatePayload(size, size);
            Assert.True(cache.Put(key, expected, TimeSpan.FromHours(1)));

            byte[]? observed = null;
            Assert.True(cache.TryRead(key, 0, (value, _) => observed = value.ToArray()));
            Assert.Equal(expected, observed);
            Assert.Equal(1, cache.GetMetrics().ItemCount);
            Assert.Equal(size, cache.GetMetrics().Storage.LogicalBytes);
        }
    }

    [Theory]
    [MemberData(nameof(Caches))]
    public void DefaultTwoMiBPagePacksTwoOneMiBHotValues(CacheKind kind)
    {
        BinaryCacheOptions options = new()
        {
            ByteBudget = 4L * 1024 * 1024,
            PageBytes = 2 * 1024 * 1024,
            ZeroOnRelease = false,
        };
        using IBinaryTtlCache cache = kind switch
        {
            CacheKind.Managed => new ManagedBinaryTtlCache(options),
            CacheKind.OffHeap => new OffHeapBinaryTtlCache(options),
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
        byte[] value = CreatePayload(1024 * 1024, 1024 * 1024);

        Assert.True(cache.Put(1, value, TimeSpan.FromHours(1)));
        Assert.True(cache.Put(2, value, TimeSpan.FromHours(1)));

        BinaryCacheMetrics metrics = cache.GetMetrics();
        Assert.Equal(1, metrics.Storage.AllocationCount);
        Assert.Equal(2L * 1024 * 1024, metrics.Storage.ReservedBytes);
        Assert.Equal(2L * 1024 * 1024, metrics.Storage.LiveBytes);
    }

    [Theory]
    [MemberData(nameof(Caches))]
    public void LiveBytesMeanOccupiedSlotsWhileReservedBytesMeanOwnedPages(CacheKind kind)
    {
        BinaryCacheOptions options = new()
        {
            ByteBudget = 256 * 1024,
            PageBytes = 256 * 1024,
            ZeroOnRelease = true,
        };
        using IBinaryTtlCache cache = kind switch
        {
            CacheKind.Managed => new ManagedBinaryTtlCache(options),
            CacheKind.OffHeap => new OffHeapBinaryTtlCache(options, testMode: false),
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };

        Assert.True(cache.Put(1, CreatePayload(1024, 1), TimeSpan.FromHours(1)));

        BinaryCacheMetrics metrics = cache.GetMetrics();
        Assert.Equal(1024, metrics.Storage.LogicalBytes);
        Assert.Equal(1024, metrics.Storage.LiveBytes);
        Assert.Equal(256L * 1024, metrics.Storage.ReservedBytes);
        Assert.Equal(256L * 1024, metrics.Storage.CommittedBytes);
    }

    [Theory]
    [MemberData(nameof(Caches))]
    public void RemoveAndReplacementHaveEquivalentSemantics(CacheKind kind)
    {
        using IBinaryTtlCache cache = CreateCache(kind);
        Assert.True(cache.Put(7, [1, 2, 3], TimeSpan.FromMinutes(5)));
        Assert.True(cache.Put(7, [9, 8], TimeSpan.FromMinutes(5)));
        Assert.Equal(1, cache.GetMetrics().ReplacementCount);

        byte[]? observed = null;
        Assert.True(cache.TryRead(7, 0, (value, _) => observed = value.ToArray()));
        Assert.Equal(new byte[] { 9, 8 }, observed);
        Assert.True(cache.Remove(7));
        Assert.False(cache.Remove(7));
        Assert.False(cache.TryRead(7, 0, static (_, _) => Assert.Fail("Removed key remained readable.")));
    }

    [Theory]
    [MemberData(nameof(Caches))]
    public void OversizeReplacementFailsWithoutChangingTheExistingValue(CacheKind kind)
    {
        using IBinaryTtlCache cache = CreateCache(kind, byteBudget: 32L * 1024 * 1024);
        byte[] original = [1, 2, 3, 4];
        Assert.True(cache.Put(7, original, TimeSpan.FromMinutes(5)));

        byte[] oversize = new byte[CacheSizeClasses.MaximumValueBytes + 1];
        Assert.False(cache.Put(7, oversize, TimeSpan.FromMinutes(5)));

        byte[]? observed = null;
        Assert.True(cache.TryRead(7, 0, (value, _) => observed = value.ToArray()));
        Assert.Equal(original, observed);
        Assert.Equal(1, cache.GetMetrics().ItemCount);
        Assert.Equal(original.Length, cache.GetMetrics().Storage.LogicalBytes);
    }

    [Theory]
    [MemberData(nameof(Caches))]
    public void TtlIsDeterministicAtTheExpirationBoundary(CacheKind kind)
    {
        ManualTimeProvider clock = new(new DateTimeOffset(2026, 8, 31, 0, 0, 0, TimeSpan.Zero));
        using IBinaryTtlCache cache = CreateCache(kind, clock);
        Assert.True(cache.Put(1, [9], TimeSpan.FromMinutes(1)));
        Assert.True(cache.Put(1, [1], TimeSpan.Zero));
        Assert.False(cache.TryRead(1, 0, static (_, _) => Assert.Fail("Zero TTL stored a value.")));
        Assert.True(cache.Put(1, [1], TimeSpan.FromTicks(-1)));
        Assert.True(cache.Put(1, [4, 5], TimeSpan.FromSeconds(1)));
        Assert.True(cache.TryRead(1, 0, static (_, _) => { }));

        clock.Advance(TimeSpan.FromSeconds(1));
        Assert.False(cache.TryRead(1, 0, static (_, _) => Assert.Fail("Expired value reached its callback.")));
        BinaryCacheMetrics metrics = cache.GetMetrics();
        Assert.Equal(0, metrics.ItemCount);
        Assert.Equal(1, metrics.ExpiredCount);
    }

    [Theory]
    [MemberData(nameof(Caches))]
    public void ExpirationStormRemovesEveryExpiredEntry(CacheKind kind)
    {
        ManualTimeProvider clock = new(new DateTimeOffset(2026, 8, 31, 0, 0, 0, TimeSpan.Zero));
        using IBinaryTtlCache cache = CreateCache(kind, clock);
        for (ulong key = 0; key < 256; key++)
        {
            Assert.True(cache.Put(key, CreatePayload(64, checked((int)key)), TimeSpan.FromSeconds(1)));
        }

        clock.Advance(TimeSpan.FromSeconds(2));
        Assert.Equal(256, cache.RemoveExpired());
        Assert.Equal(0, cache.GetMetrics().ItemCount);
        Assert.Equal(256, cache.GetMetrics().ExpiredCount);
    }

    [Theory]
    [MemberData(nameof(Caches))]
    public void EvictionUsesDeterministicInsertionOrderAndClassBytes(CacheKind kind)
    {
        using IBinaryTtlCache cache = CreateCache(kind, byteBudget: 4096);
        Assert.True(cache.Put(1, CreatePayload(70, 1), TimeSpan.FromHours(1)));
        Assert.True(cache.Put(2, CreatePayload(70, 2), TimeSpan.FromHours(1)));
        Assert.True(cache.Put(3, CreatePayload(70, 3), TimeSpan.FromHours(1)));

        Assert.Equal(1, cache.EvictToByteBudget(512));
        Assert.False(cache.TryRead(1, 0, static (_, _) => Assert.Fail("Oldest key was not evicted.")));
        Assert.True(cache.TryRead(2, 0, static (_, _) => { }));
        Assert.True(cache.TryRead(3, 0, static (_, _) => { }));
        Assert.Equal(1, cache.GetMetrics().EvictedCount);
    }

    [Theory]
    [MemberData(nameof(Caches))]
    public void TtlUsesMonotonicTimeAndSaturatesLargeDurations(CacheKind kind)
    {
        ManualTimeProvider clock = new(new DateTimeOffset(2026, 8, 31, 0, 0, 0, TimeSpan.Zero));
        using IBinaryTtlCache cache = CreateCache(kind, clock);
        Assert.True(cache.Put(1, [1], TimeSpan.FromSeconds(10)));
        Assert.True(cache.Put(2, [2], TimeSpan.MaxValue));

        clock.AdjustUtc(TimeSpan.FromDays(10));
        Assert.True(cache.TryRead(1, 0, static (_, _) => { }));
        clock.Advance(TimeSpan.FromSeconds(10));
        Assert.False(cache.TryRead(1, 0, static (_, _) => Assert.Fail("Monotonic expiry boundary was ignored.")));
        Assert.True(cache.TryRead(2, 0, static (_, _) => { }));
    }

    [Theory]
    [MemberData(nameof(Caches))]
    public void ReleasedSlotsAreReusedWithoutAnotherPageAllocation(CacheKind kind)
    {
        using IBinaryTtlCache cache = CreateCache(kind);
        Assert.True(cache.Put(1, CreatePayload(64, 1), TimeSpan.FromHours(1)));
        long allocations = cache.GetMetrics().Storage.AllocationCount;
        Assert.True(cache.Remove(1));
        Assert.True(cache.Put(2, CreatePayload(64, 2), TimeSpan.FromHours(1)));
        Assert.Equal(allocations, cache.GetMetrics().Storage.AllocationCount);
    }

    [Theory]
    [MemberData(nameof(Caches))]
    public async Task ConcurrentRemovalWaitsForTheReadCallback(CacheKind kind)
    {
        using IBinaryTtlCache cache = CreateCache(kind);
        Assert.True(cache.Put(9, [1, 2, 3, 4], TimeSpan.FromHours(1)));
        using ManualResetEventSlim callbackEntered = new();
        using ManualResetEventSlim releaseCallback = new();
        using ManualResetEventSlim removeStarted = new();

        Task<bool> reader = Task.Run(() => cache.TryRead(
            9,
            (callbackEntered, releaseCallback),
            static (value, state) =>
            {
                state.callbackEntered.Set();
                Assert.True(state.releaseCallback.Wait(CoordinationTimeout));
                Assert.Equal(new byte[] { 1, 2, 3, 4 }, value.ToArray());
            }));
        Assert.True(callbackEntered.Wait(CoordinationTimeout));
        Task<bool> remover = Task.Run(() =>
        {
            removeStarted.Set();
            return cache.Remove(9);
        });
        Assert.True(removeStarted.Wait(CoordinationTimeout));
        Assert.False(remover.IsCompleted);

        releaseCallback.Set();
        await Task.WhenAll(reader, remover).WaitAsync(CoordinationTimeout);
        Assert.True(await reader);
        Assert.True(await remover);
    }

    [Theory]
    [MemberData(nameof(Caches))]
    public void DisposalIsIdempotentAndRejectsNewOperations(CacheKind kind)
    {
        IBinaryTtlCache cache = CreateCache(kind);
        cache.Put(1, [1], TimeSpan.FromMinutes(1));
        cache.Dispose();
        cache.Dispose();

        Assert.Throws<ObjectDisposedException>(() => cache.Put(2, [2], TimeSpan.FromMinutes(1)));
        Assert.Throws<ObjectDisposedException>(() => cache.TryRead(1, 0, static (_, _) => { }));
        Assert.Throws<ObjectDisposedException>(() => cache.Remove(1));
        Assert.Throws<ObjectDisposedException>(() => cache.RemoveExpired());
        Assert.Throws<ObjectDisposedException>(() => cache.EvictToByteBudget(0));
        Assert.Throws<ObjectDisposedException>(() => cache.GetMetrics());
    }

    [Theory]
    [MemberData(nameof(Caches))]
    public void MixedUniformAndHotKeyWorkloadMaintainsPayloadIntegrity(CacheKind kind)
    {
        using IBinaryTtlCache cache = CreateCache(kind, byteBudget: 8L * 1024 * 1024);
        ConcurrentDictionary<ulong, byte[]> expected = new();
        Random random = new(424242);
        for (int operation = 0; operation < 5000; operation++)
        {
            ulong key = operation % 5 == 0 ? 1UL : (ulong)random.Next(2, 1000);
            byte[] payload = CreatePayload(random.Next(1, 4097), operation);
            Assert.True(cache.Put(key, payload, TimeSpan.FromHours(1)));
            expected[key] = payload;
        }

        foreach ((ulong key, byte[] payload) in expected)
        {
            byte[]? observed = null;
            Assert.True(cache.TryRead(key, 0, (value, _) => observed = value.ToArray()));
            Assert.Equal(payload, observed);
        }
    }

    private static IBinaryTtlCache CreateCache(
        CacheKind kind,
        TimeProvider? timeProvider = null,
        long byteBudget = 2L * 1024 * 1024)
    {
        BinaryCacheOptions options = new()
        {
            ByteBudget = byteBudget,
            PageBytes = 256 * 1024,
            TimeProvider = timeProvider ?? TimeProvider.System,
            ZeroOnRelease = true,
            DisposalTimeout = TimeSpan.FromSeconds(5),
        };
        return kind switch
        {
            CacheKind.Managed => new ManagedBinaryTtlCache(options),
            CacheKind.OffHeap => new OffHeapBinaryTtlCache(options, testMode: true),
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
    }

    private static byte[] CreatePayload(int size, int seed)
    {
        byte[] payload = new byte[size];
        new Random(seed).NextBytes(payload);
        return payload;
    }

    private sealed class ManualTimeProvider(DateTimeOffset initial) : TimeProvider
    {
        private long _utcTicks = initial.UtcTicks;
        private long _timestamp;

        public override long TimestampFrequency => TimeSpan.TicksPerSecond;

        public override DateTimeOffset GetUtcNow() => new(Interlocked.Read(ref _utcTicks), TimeSpan.Zero);

        public override long GetTimestamp() => Interlocked.Read(ref _timestamp);

        internal void Advance(TimeSpan amount)
        {
            Interlocked.Add(ref _utcTicks, amount.Ticks);
            Interlocked.Add(ref _timestamp, amount.Ticks);
        }

        internal void AdjustUtc(TimeSpan amount) => Interlocked.Add(ref _utcTicks, amount.Ticks);
    }
}
