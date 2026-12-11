using System.Globalization;
using System.Text;
using FsCheck;
using FsCheck.Xunit;
using ManagedVsOffHeap.BinaryTtlCache;
using ManagedVsOffHeap.BinaryTtlCache.Managed;
using ManagedVsOffHeap.BinaryTtlCache.OffHeap;

namespace Differential.Tests;

public sealed class DifferentialStreamTests
{
    private const long CacheBudget = 2L * 1024 * 1024;

    [Fact]
    [Trait("Category", "Differential")]
    public void ManagedAndOffHeapMatchTheReferenceForEveryConfiguredSeed()
    {
        int seedCount = ReadPositiveEnvironment("DIFFERENTIAL_SEEDS", 100);
        int operationCount = ReadPositiveEnvironment("DIFFERENTIAL_OPERATIONS", 100_000);
        for (int seed = 0; seed < seedCount; seed++)
        {
            RunSeedWithFailureTrace(seed, operationCount);
        }
    }

    [Property(MaxTest = 200)]
    public bool BothImplementationsRoundTripTheSamePayload(NonNull<byte[]> input)
    {
        byte[] value = input.Get.Length <= 64 * 1024 ? input.Get : input.Get[..(64 * 1024)];
        BinaryCacheOptions options = new() { ByteBudget = 1024 * 1024, PageBytes = 256 * 1024 };
        using ManagedBinaryTtlCache managed = new(options);
        using OffHeapBinaryTtlCache offHeap = new(options, testMode: true);
        if (!managed.Put(1, value, TimeSpan.FromMinutes(1)) ||
            !offHeap.Put(1, value, TimeSpan.FromMinutes(1)))
        {
            return false;
        }

        byte[]? managedValue = null;
        byte[]? offHeapValue = null;
        return managed.TryRead(1, 0, (bytes, _) => managedValue = bytes.ToArray()) &&
            offHeap.TryRead(1, 0, (bytes, _) => offHeapValue = bytes.ToArray()) &&
            value.AsSpan().SequenceEqual(managedValue) &&
            value.AsSpan().SequenceEqual(offHeapValue);
    }

    private static void RunSeedWithFailureTrace(int seed, int operationCount)
    {
        StringBuilder trace = new(capacity: Math.Min(operationCount * 32, 16 * 1024 * 1024));
        trace.AppendLine(CultureInfo.InvariantCulture, $"seed={seed};operations={operationCount}");
        try
        {
            RunSeed(seed, operationCount, trace);
        }
        catch (Exception exception)
        {
            string directory = Path.Combine(FindRepositoryRoot(), "artifacts", "test", "differential");
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, $"cache-seed-{seed}.trace.txt");
            File.WriteAllText(path, trace.ToString());
            throw new InvalidOperationException(
                $"Cache differential stream failed for seed {seed}. Complete trace: {path}",
                exception);
        }
    }

    private static void RunSeed(int seed, int operationCount, StringBuilder trace)
    {
        ManualTimeProvider clock = new(new DateTimeOffset(2026, 9, 1, 0, 0, 0, TimeSpan.Zero));
        BinaryCacheOptions options = new()
        {
            ByteBudget = CacheBudget,
            PageBytes = 256 * 1024,
            TimeProvider = clock,
            ZeroOnRelease = seed % 2 == 0,
        };
        CacheReferenceModel model = new(CacheBudget, clock);
        using ManagedBinaryTtlCache managed = new(options);
        using OffHeapBinaryTtlCache offHeap = new(options, testMode: true);
        Random random = new(seed);
        int[] payloadSizes =
        [
            0,
            64,
            70,
            256,
            1024,
            4 * 1024,
            8 * 1024,
            16 * 1024,
            32 * 1024,
            64 * 1024,
            128 * 1024,
            256 * 1024,
        ];
        int[] rareLargePayloadSizes = [512 * 1024, 1024 * 1024];

        for (int operation = 0; operation < operationCount; operation++)
        {
            int choice = random.Next(100);
            ulong key = (ulong)random.Next(256);
            if (choice < 38)
            {
                int payloadSeed = random.Next();
                int payloadSize = operation % 4096 == 0
                    ? rareLargePayloadSizes[(operation / 4096) % rareLargePayloadSizes.Length]
                    : payloadSizes[random.Next(payloadSizes.Length)];
                byte[] value = new byte[payloadSize];
                new Random(payloadSeed).NextBytes(value);
                TimeSpan ttl = operation % 997 == 0
                    ? TimeSpan.Zero
                    : TimeSpan.FromTicks(random.NextInt64(1, TimeSpan.FromMinutes(5).Ticks));
                trace.AppendLine(CultureInfo.InvariantCulture, $"{operation}:PUT:{key}:{value.Length}:{payloadSeed}:{ttl.Ticks}");
                bool expected = model.Put(key, value, ttl);
                Assert.Equal(expected, managed.Put(key, value, ttl));
                Assert.Equal(expected, offHeap.Put(key, value, ttl));
            }
            else if (choice < 69)
            {
                trace.AppendLine(CultureInfo.InvariantCulture, $"{operation}:READ:{key}");
                bool expected = model.TryRead(key, out byte[] expectedValue);
                byte[]? managedValue = null;
                byte[]? offHeapValue = null;
                bool managedFound = managed.TryRead(key, 0, (value, _) => managedValue = value.ToArray());
                bool offHeapFound = offHeap.TryRead(key, 0, (value, _) => offHeapValue = value.ToArray());
                Assert.Equal(expected, managedFound);
                Assert.Equal(expected, offHeapFound);
                Assert.Equal(expectedValue, managedValue ?? []);
                Assert.Equal(expectedValue, offHeapValue ?? []);
            }
            else if (choice < 79)
            {
                trace.AppendLine(CultureInfo.InvariantCulture, $"{operation}:REMOVE:{key}");
                bool expected = model.Remove(key);
                Assert.Equal(expected, managed.Remove(key));
                Assert.Equal(expected, offHeap.Remove(key));
            }
            else if (choice < 86)
            {
                long ticks = random.NextInt64(1, TimeSpan.FromSeconds(10).Ticks);
                trace.AppendLine(CultureInfo.InvariantCulture, $"{operation}:ADVANCE:{ticks}");
                clock.Advance(TimeSpan.FromTicks(ticks));
            }
            else if (choice < 93)
            {
                trace.AppendLine(CultureInfo.InvariantCulture, $"{operation}:REMOVE_EXPIRED");
                int expected = model.RemoveExpired();
                Assert.Equal(expected, managed.RemoveExpired());
                Assert.Equal(expected, offHeap.RemoveExpired());
            }
            else
            {
                long target = random.NextInt64(0, CacheBudget + 1);
                trace.AppendLine(CultureInfo.InvariantCulture, $"{operation}:EVICT:{target}");
                int expected = model.Evict(target);
                Assert.Equal(expected, managed.EvictToByteBudget(target));
                Assert.Equal(expected, offHeap.EvictToByteBudget(target));
            }

            if (operation % 257 == 0)
            {
                AssertMetrics(model, managed.GetMetrics(), offHeap.GetMetrics());
            }
        }

        int finalExpired = model.RemoveExpired();
        Assert.Equal(finalExpired, managed.RemoveExpired());
        Assert.Equal(finalExpired, offHeap.RemoveExpired());
        AssertMetrics(model, managed.GetMetrics(), offHeap.GetMetrics());
        Assert.Equal(model.Checksum(), Checksum(model.Items, managed));
        Assert.Equal(model.Checksum(), Checksum(model.Items, offHeap));
    }

    private static void AssertMetrics(
        CacheReferenceModel model,
        BinaryCacheMetrics managed,
        BinaryCacheMetrics offHeap)
    {
        (long items, long logicalBytes) = model.Metrics;
        Assert.Equal(items, managed.ItemCount);
        Assert.Equal(items, offHeap.ItemCount);
        Assert.Equal(logicalBytes, managed.Storage.LogicalBytes);
        Assert.Equal(logicalBytes, offHeap.Storage.LogicalBytes);
        Assert.Equal(managed.Storage.LiveBytes, offHeap.Storage.LiveBytes);
        Assert.Equal(model.ExpiredCount, managed.ExpiredCount);
        Assert.Equal(model.ExpiredCount, offHeap.ExpiredCount);
        Assert.Equal(model.EvictedCount, managed.EvictedCount);
        Assert.Equal(model.EvictedCount, offHeap.EvictedCount);
        Assert.Equal(model.ReplacementCount, managed.ReplacementCount);
        Assert.Equal(model.ReplacementCount, offHeap.ReplacementCount);
    }

    private static ulong Checksum(IEnumerable<KeyValuePair<ulong, byte[]>> items, IBinaryTtlCache cache)
    {
        ulong hash = 14695981039346656037UL;
        foreach ((ulong key, byte[] expected) in items)
        {
            byte[]? observed = null;
            Assert.True(cache.TryRead(key, 0, (value, _) => observed = value.ToArray()));
            Assert.Equal(expected, observed);
            hash = CacheReferenceModel.Mix(hash, key);
            foreach (byte value in observed!)
            {
                hash = CacheReferenceModel.Mix(hash, value);
            }
        }

        return hash;
    }

    private static int ReadPositiveEnvironment(string name, int fallback)
    {
        string? value = Environment.GetEnvironmentVariable(name);
        return value is null
            ? fallback
            : int.Parse(value, NumberStyles.None, CultureInfo.InvariantCulture);
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "ManagedVsOffHeap.sln")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the repository root from the test output directory.");
    }
}
