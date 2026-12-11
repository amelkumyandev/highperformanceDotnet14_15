using System.Globalization;
using ManagedVsOffHeap.BinaryTtlCache;
using ManagedVsOffHeap.BinaryTtlCache.Managed;
using ManagedVsOffHeap.BinaryTtlCache.OffHeap;
using ManagedVsOffHeap.NativeMemory;
using ManagedVsOffHeap.Storage;

namespace Concurrency.Coyote;

public sealed class RealConcurrencyTests
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(10);

    [Fact]
    public async Task ActiveToRetiringIsMonotonicWithConcurrentRetirers()
    {
        NativeMemoryLedger ledger = new();
        using NativePage page = new(1, 64, ledger);
        RecordHandle handle = page.CreateHandle(0, 1);
        Assert.True(page.TryAcquire(handle, out NativePageLease? lease));
        Assert.NotNull(lease);

        using Barrier start = new(3);
        Task first = Task.Run(() =>
        {
            start.SignalAndWait();
            page.Retire();
        });
        Task second = Task.Run(() =>
        {
            start.SignalAndWait();
            page.Retire();
        });

        start.SignalAndWait();
        await Task.WhenAll(first, second).WaitAsync(TestTimeout);

        Assert.Equal(PageState.Retiring, page.State);
        Assert.Equal(1, page.ActiveReaders);
        lease.Dispose();
        Assert.Equal(PageState.Reclaimable, page.State);
    }

    [Fact]
    public async Task AcquireVsRetireNeverReturnsLeaseForRetiredStorage()
    {
        NativeMemoryLedger ledger = new();
        using NativePage page = new(1, 64, ledger);
        RecordHandle handle = page.CreateHandle(0, 1);
        using Barrier start = new(3);
        NativePageLease? lease = null;

        Task<bool> acquire = Task.Run(() =>
        {
            start.SignalAndWait();
            return page.TryAcquire(handle, out lease);
        });
        Task retire = Task.Run(() =>
        {
            start.SignalAndWait();
            page.Retire();
        });

        start.SignalAndWait();
        await Task.WhenAll(acquire, retire).WaitAsync(TestTimeout);

        if (await acquire)
        {
            Assert.NotNull(lease);
            Assert.Equal(PageState.Retiring, page.State);
            lease.Dispose();
        }
        else
        {
            Assert.Null(lease);
        }

        Assert.Equal(PageState.Reclaimable, page.State);
        Assert.Equal(0, page.ActiveReaders);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RemoveVsReadKeepsCallbackStorageAlive(bool offHeap)
    {
        using IBinaryTtlCache cache = CreateCache(offHeap);
        Assert.True(cache.Put(7, [1, 2, 3, 4], TimeSpan.FromHours(1)));
        using ManualResetEventSlim callbackEntered = new();
        using ManualResetEventSlim releaseCallback = new();
        using ManualResetEventSlim removeStarted = new();

        Task<bool> read = Task.Run(() => cache.TryRead(
            7,
            (callbackEntered, releaseCallback),
            static (value, state) =>
            {
                state.callbackEntered.Set();
                Assert.True(state.releaseCallback.Wait(TestTimeout), "Timed out waiting to release the read callback.");
                Assert.Equal(new byte[] { 1, 2, 3, 4 }, value.ToArray());
            }));

        Assert.True(callbackEntered.Wait(TestTimeout), "The read callback was not entered.");
        Task<bool> remove = Task.Run(() =>
        {
            removeStarted.Set();
            return cache.Remove(7);
        });
        Assert.True(removeStarted.Wait(TestTimeout), "The remove operation did not start.");
        Assert.False(remove.IsCompleted, "Remove completed while a read callback still owned the value.");

        releaseCallback.Set();
        await Task.WhenAll(read, remove).WaitAsync(TestTimeout);

        Assert.True(await read);
        Assert.True(await remove);
        Assert.False(cache.TryRead(7, 0, static (_, _) => Assert.Fail("Removed value remained readable.")));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ExpirationVsReplacementCannotDeleteReplacement(bool offHeap)
    {
        ManualTimeProvider clock = new(DateTimeOffset.Parse("2026-08-30T00:00:00Z", CultureInfo.InvariantCulture));
        using IBinaryTtlCache cache = CreateCache(offHeap, clock);
        Assert.True(cache.Put(11, [0x11], TimeSpan.FromSeconds(1)));
        clock.Advance(TimeSpan.FromSeconds(2));
        using Barrier start = new(3);

        Task expire = Task.Run(() =>
        {
            start.SignalAndWait();
            cache.RemoveExpired();
        });
        Task<bool> replace = Task.Run(() =>
        {
            start.SignalAndWait();
            return cache.Put(11, [0x22, 0x33], TimeSpan.FromHours(1));
        });

        start.SignalAndWait();
        await Task.WhenAll(expire, replace).WaitAsync(TestTimeout);

        Assert.True(await replace);
        byte[]? observed = null;
        Assert.True(cache.TryRead(11, 0, (value, _) => observed = value.ToArray()));
        Assert.Equal(new byte[] { 0x22, 0x33 }, observed);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ShutdownVsOperationDrainsAdmittedCallbackBeforeDispose(bool offHeap)
    {
        IBinaryTtlCache cache = CreateCache(offHeap);
        try
        {
            Assert.True(cache.Put(19, [5, 6, 7], TimeSpan.FromHours(1)));
            using ManualResetEventSlim callbackEntered = new();
            using ManualResetEventSlim releaseCallback = new();
            using ManualResetEventSlim disposeStarted = new();

            Task<bool> operation = Task.Run(() => cache.TryRead(
                19,
                (callbackEntered, releaseCallback),
                static (value, state) =>
                {
                    state.callbackEntered.Set();
                    Assert.True(state.releaseCallback.Wait(TestTimeout), "Timed out waiting to release the shutdown callback.");
                    Assert.Equal(new byte[] { 5, 6, 7 }, value.ToArray());
                }));
            Assert.True(callbackEntered.Wait(TestTimeout), "The admitted operation did not enter its callback.");

            Task dispose = Task.Run(() =>
            {
                disposeStarted.Set();
                cache.Dispose();
            });
            Assert.True(disposeStarted.Wait(TestTimeout), "Dispose did not start.");
            Assert.False(dispose.IsCompleted, "Dispose completed before the admitted callback drained.");

            releaseCallback.Set();
            await Task.WhenAll(operation, dispose).WaitAsync(TestTimeout);
            Assert.True(await operation);
            Assert.Throws<ObjectDisposedException>(() => cache.Put(20, [1], TimeSpan.FromMinutes(1)));
        }
        finally
        {
            cache.Dispose();
        }
    }

    [Fact]
    public void GenerationVsStaleReadRejectsHandleAfterReuse()
    {
        NativeMemoryLedger ledger = new();
        using NativePage page = new(1, 64, ledger);
        page.WriteBytes(0, [0x41]);
        RecordHandle stale = page.CreateHandle(0, 1);

        page.Retire();
        Assert.True(page.TryReclaim());
        page.Reactivate();
        page.WriteBytes(0, [0x42]);
        RecordHandle current = page.CreateHandle(0, 1);

        Assert.NotEqual(stale.Generation, current.Generation);
        Assert.False(page.TryReadBytes(stale, 0, static (_, _) => Assert.Fail("A stale handle reached reused storage.")));
        byte observed = 0;
        Assert.True(page.TryReadBytes(current, 0, (value, _) => observed = value[0]));
        Assert.Equal(0x42, observed);
    }

    private static IBinaryTtlCache CreateCache(bool offHeap, TimeProvider? timeProvider = null)
    {
        BinaryCacheOptions options = new()
        {
            ByteBudget = 1024 * 1024,
            PageBytes = 256 * 1024,
            TimeProvider = timeProvider ?? TimeProvider.System,
            DisposalTimeout = TestTimeout,
        };
        return offHeap
            ? new OffHeapBinaryTtlCache(options, testMode: true)
            : new ManagedBinaryTtlCache(options);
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
    }
}
