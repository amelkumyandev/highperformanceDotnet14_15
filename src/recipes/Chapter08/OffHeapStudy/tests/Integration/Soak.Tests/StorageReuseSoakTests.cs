using System.Diagnostics;
using System.Globalization;
using ManagedVsOffHeap.BinaryTtlCache;
using ManagedVsOffHeap.BinaryTtlCache.Managed;
using ManagedVsOffHeap.BinaryTtlCache.OffHeap;

namespace Soak.Tests;

public sealed class StorageReuseSoakTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [Trait("Category", "Soak")]
    public void RepeatedMutationEvictionAndReuseRemainBounded(bool offHeap)
    {
        TimeSpan duration = ReadDuration();
        BinaryCacheOptions options = new()
        {
            ByteBudget = 4L * 1024 * 1024,
            PageBytes = 256 * 1024,
            ZeroOnRelease = true,
            DisposalTimeout = TimeSpan.FromSeconds(5),
        };
        using IBinaryTtlCache cache = offHeap
            ? new OffHeapBinaryTtlCache(options, testMode: true)
            : new ManagedBinaryTtlCache(options);

        Random random = new(424242);
        byte[] payload = new byte[16 * 1024];
        long operations = 0;
        Stopwatch elapsed = Stopwatch.StartNew();
        while (elapsed.Elapsed < duration || operations < 20_000)
        {
            int length = 1 << random.Next(6, 15);
            random.NextBytes(payload.AsSpan(0, length));
            ulong key = (ulong)random.Next(2048);
            Assert.True(cache.Put(key, payload.AsSpan(0, length), TimeSpan.FromMinutes(5)));
            Assert.True(cache.TryRead(key, length, static (value, expectedLength) =>
                Assert.Equal(expectedLength, value.Length)));

            if ((operations & 7) == 0)
            {
                cache.Remove((ulong)random.Next(2048));
            }

            if ((operations & 255) == 0)
            {
                cache.EvictToByteBudget(options.ByteBudget / 2);
            }

            operations++;
        }

        BinaryCacheMetrics metrics = cache.GetMetrics();
        Assert.True(operations >= 20_000);
        Assert.InRange(metrics.Storage.LogicalBytes, 0, options.ByteBudget);
        Assert.InRange(metrics.Storage.ReservedBytes, 0, options.ByteBudget * 3);
        Assert.Equal(0, metrics.Storage.ActiveReaders);
        Assert.Equal(0, metrics.Storage.AllocationFailures);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [Trait("Category", "Soak")]
    public void FixedClassChurnReusesTheWarmSlab(bool offHeap)
    {
        BinaryCacheOptions options = new()
        {
            ByteBudget = 1024 * 1024,
            PageBytes = 256 * 1024,
            ZeroOnRelease = true,
        };
        using IBinaryTtlCache cache = offHeap
            ? new OffHeapBinaryTtlCache(options, testMode: true)
            : new ManagedBinaryTtlCache(options);
        byte[] payload = new byte[256];
        Assert.True(cache.Put(1, payload, TimeSpan.FromMinutes(5)));
        long warmAllocations = cache.GetMetrics().Storage.AllocationCount;

        for (int operation = 0; operation < 50_000; operation++)
        {
            ulong key = (ulong)(operation & 1);
            cache.Remove(key);
            Assert.True(cache.Put(key ^ 1, payload, TimeSpan.FromMinutes(5)));
        }

        Assert.Equal(warmAllocations, cache.GetMetrics().Storage.AllocationCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [Trait("Category", "Soak")]
    public void RequestedLargePayloadClassesReuseTheirWarmPages(bool offHeap)
    {
        int[] sizes =
        [
            8 * 1024,
            16 * 1024,
            64 * 1024,
            128 * 1024,
            256 * 1024,
            512 * 1024,
            1024 * 1024,
        ];
        BinaryCacheOptions options = new()
        {
            ByteBudget = 8L * 1024 * 1024,
            PageBytes = 2 * 1024 * 1024,
            ZeroOnRelease = false,
        };
        using IBinaryTtlCache cache = offHeap
            ? new OffHeapBinaryTtlCache(options, testMode: true)
            : new ManagedBinaryTtlCache(options);
        byte[] payload = new byte[sizes[^1]];
        new Random(20260901).NextBytes(payload);

        foreach (int size in sizes)
        {
            Assert.True(cache.Put(1, payload.AsSpan(0, size), TimeSpan.FromMinutes(5)));
            Assert.True(cache.Remove(1));
        }

        long warmAllocations = cache.GetMetrics().Storage.AllocationCount;
        for (int cycle = 0; cycle < 128; cycle++)
        {
            int size = sizes[cycle % sizes.Length];
            Assert.True(cache.Put(1, payload.AsSpan(0, size), TimeSpan.FromMinutes(5)));
            Assert.True(cache.TryRead(1, size, static (value, expected) => Assert.Equal(expected, value.Length)));
            Assert.True(cache.Remove(1));
        }

        BinaryCacheMetrics metrics = cache.GetMetrics();
        Assert.Equal(warmAllocations, metrics.Storage.AllocationCount);
        Assert.Equal(0, metrics.Storage.LogicalBytes);
        Assert.Equal(0, metrics.Storage.ActiveReaders);
    }

    [Fact]
    [Trait("Category", "Soak")]
    public void RepeatedOffHeapStartupAndShutdownCompletesWithoutOwnedReaders()
    {
        int cycles = ReadPositiveInteger("SOAK_STARTUP_CYCLES", 32);
        for (int cycle = 0; cycle < cycles; cycle++)
        {
            using OffHeapBinaryTtlCache cache = new(new BinaryCacheOptions
            {
                ByteBudget = 1024 * 1024,
                PageBytes = 256 * 1024,
            }, testMode: true);

            for (int item = 0; item < 256; item++)
            {
                Assert.True(cache.Put((ulong)item, [(byte)item], TimeSpan.FromMinutes(1)));
            }

            BinaryCacheMetrics metrics = cache.GetMetrics();
            Assert.True(metrics.Storage.LiveBytes > 0);
            Assert.Equal(0, metrics.Storage.ActiveReaders);
        }
    }

    private static TimeSpan ReadDuration()
    {
        string? value = Environment.GetEnvironmentVariable("SOAK_TEST_DURATION");
        return value is null
            ? TimeSpan.FromSeconds(1)
            : TimeSpan.Parse(value, CultureInfo.InvariantCulture);
    }

    private static int ReadPositiveInteger(string name, int fallback)
    {
        string? value = Environment.GetEnvironmentVariable(name);
        int parsed = value is null
            ? fallback
            : int.Parse(value, NumberStyles.None, CultureInfo.InvariantCulture);
        return parsed > 0 ? parsed : throw new ArgumentOutOfRangeException(name);
    }
}
