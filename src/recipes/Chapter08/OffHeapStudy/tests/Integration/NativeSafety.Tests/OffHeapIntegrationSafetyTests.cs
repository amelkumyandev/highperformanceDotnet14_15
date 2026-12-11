using System.Collections;
using System.Reflection;
using ManagedVsOffHeap.BinaryTtlCache;
using ManagedVsOffHeap.BinaryTtlCache.OffHeap;

namespace NativeSafety.Tests;

public sealed class OffHeapIntegrationSafetyTests
{
    [Fact]
    public void ZeroOnReleaseReusedSlotExposesOnlyReplacementPayload()
    {
        BinaryCacheOptions options = new()
        {
            ByteBudget = 256 * 1024,
            PageBytes = 256 * 1024,
            ZeroOnRelease = true,
        };
        using OffHeapBinaryTtlCache cache = new(options, testMode: true);
        byte[] original = Enumerable.Repeat((byte)0xA7, 63).ToArray();
        Assert.True(cache.Put(1, original, TimeSpan.FromMinutes(1)));
        long allocationCount = cache.GetMetrics().Storage.AllocationCount;

        Assert.True(cache.Remove(1));
        Assert.True(cache.Put(2, [0x5C], TimeSpan.FromMinutes(1)));

        ByteCapture capture = new();
        Assert.True(cache.TryRead(
            2,
            capture,
            static (value, state) => state.Value = value.ToArray()));
        Assert.Equal(new byte[] { 0x5C }, capture.Value);
        Assert.Equal(allocationCount, cache.GetMetrics().Storage.AllocationCount);
    }

    [Fact]
    public void NativeSlabGuardsRemainIntactAfterMixedSizeChurn()
    {
        using OffHeapBinaryTtlCache cache = new(new BinaryCacheOptions
        {
            ByteBudget = 8L * 1024 * 1024,
            PageBytes = 256 * 1024,
            ZeroOnRelease = false,
        }, testMode: true);
        Random random = new(20260901);
        int[] sizes = [1, 64, 70, 256, 1024, 4096, 8 * 1024, 16 * 1024, 64 * 1024, 128 * 1024, 256 * 1024];
        int[] rareLargeSizes = [512 * 1024, 1024 * 1024];
        for (int operation = 0; operation < 20_000; operation++)
        {
            int size = operation % 1024 == 0
                ? rareLargeSizes[(operation / 1024) % rareLargeSizes.Length]
                : sizes[random.Next(sizes.Length)];
            byte[] payload = new byte[size];
            random.NextBytes(payload);
            ulong key = (ulong)random.Next(1024);
            Assert.True(cache.Put(key, payload, TimeSpan.FromMinutes(5)));
            if ((operation & 3) == 0)
            {
                cache.Remove((ulong)random.Next(1024));
            }
        }

        FieldInfo pagesField = typeof(OffHeapBinaryTtlCache).GetField(
            "_pages",
            BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("The native page directory was not found.");
        IEnumerable pages = Assert.IsAssignableFrom<IEnumerable>(pagesField.GetValue(cache));
        int inspected = 0;
        foreach (object pair in pages)
        {
            object page = pair.GetType().GetProperty("Value")!.GetValue(pair)!;
            MethodInfo testGuards = page.GetType().GetMethod(
                "TestGuards",
                BindingFlags.Instance | BindingFlags.NonPublic)
                ?? throw new InvalidOperationException("The native page guard probe was not found.");
            Assert.True(Assert.IsType<bool>(testGuards.Invoke(page, null)));
            inspected++;
        }

        Assert.True(inspected > 0);
    }

    private sealed class ByteCapture
    {
        internal byte[]? Value { get; set; }
    }
}
