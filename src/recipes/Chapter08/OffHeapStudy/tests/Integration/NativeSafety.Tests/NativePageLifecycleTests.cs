using ManagedVsOffHeap.NativeMemory;
using ManagedVsOffHeap.Storage;

namespace NativeSafety.Tests;

public sealed class NativePageLifecycleTests
{
    [Fact]
    public void RetireReclaimReactivateInvalidatesOldHandleAndPublishesNewGeneration()
    {
        NativeMemoryLedger ledger = new();
        using NativePage page = new(5, 8, ledger, testMode: true);
        page.WriteBytes(0, [0x41]);
        RecordHandle staleHandle = page.CreateHandle(0, 1);

        page.Retire();
        Assert.Equal(PageState.Reclaimable, page.State);
        Assert.True(page.TryReclaim());
        Assert.Equal(PageState.Free, page.State);
        Assert.Equal(staleHandle.Generation + 1, page.Generation);

        page.Reactivate();
        Assert.False(page.TryReadBytes(staleHandle, 0, static (_, _) => Assert.Fail("Stale handle invoked the reader.")));

        page.WriteBytes(0, [0x52]);
        RecordHandle currentHandle = page.CreateHandle(0, 1);
        Assert.Equal(page.Generation, currentHandle.Generation);
        Assert.Equal((byte)0x52, ReadSingleByte(page, currentHandle));
        Assert.Equal(1, ledger.Snapshot(0).GenerationMismatches);
        Assert.True(page.TestGuards());
    }

    [Fact]
    public void LeaseDisposalIsIdempotentAndBalancesReaderAccounting()
    {
        NativeMemoryLedger ledger = new();
        using NativePage page = new(8, 8, ledger, testMode: true);
        RecordHandle handle = page.CreateHandle(0, 1);

        Assert.True(page.TryAcquire(handle, out NativePageLease? lease));
        Assert.NotNull(lease);
        Assert.Equal(1, page.ActiveReaders);
        Assert.Equal(1, ledger.Snapshot(0).ActiveReaders);

        lease.Dispose();
        lease.Dispose();

        Assert.Equal(0, page.ActiveReaders);
        Assert.Equal(0, ledger.Snapshot(0).ActiveReaders);
    }

    [Fact]
    public void PageDisposalIsIdempotentAndFreesAllocationExactlyOnce()
    {
        NativeMemoryLedger ledger = new();
        StorageMetrics baseline = ledger.Snapshot(0);
        NativePage page = new(11, 128, ledger, alignment: 64, testMode: true);

        Assert.True(ledger.Snapshot(0).LiveBytes > baseline.LiveBytes);

        page.Dispose();
        page.Dispose();

        StorageMetrics final = ledger.Snapshot(0);
        Assert.Equal(baseline.LiveBytes, final.LiveBytes);
        Assert.Equal(baseline.ReservedBytes, final.ReservedBytes);
        Assert.Equal(baseline.CommittedBytes, final.CommittedBytes);
        Assert.Equal(baseline.AllocationCount + 1, final.AllocationCount);
        Assert.Equal(baseline.FreeCount + 1, final.FreeCount);
        Assert.Equal(PageState.Disposed, page.State);
    }

    [Fact]
    public async Task DisposeWithActiveReaderWaitsForSignalAndCompletesWithinBound()
    {
        NativeMemoryLedger ledger = new();
        StorageMetrics baseline = ledger.Snapshot(0);
        NativePage page = new(
            13,
            64,
            ledger,
            testMode: true,
            disposalTimeout: TimeSpan.FromSeconds(5));
        page.WriteBytes(0, [1, 2, 3, 4]);
        RecordHandle handle = page.CreateHandle(0, 4);
        using ManualResetEventSlim readerEntered = new(false);
        using ManualResetEventSlim releaseReader = new(false);
        using ManualResetEventSlim disposeStarted = new(false);

        Task<bool> readTask = Task.Run(() => page.TryReadBytes(
            handle,
            (Entered: readerEntered, Release: releaseReader),
            static (value, state) =>
            {
                Assert.Equal(new byte[] { 1, 2, 3, 4 }, value.ToArray());
                state.Entered.Set();
                Assert.True(state.Release.Wait(TimeSpan.FromSeconds(5)), "Test did not release the active reader.");
            }));

        Assert.True(readerEntered.Wait(TimeSpan.FromSeconds(2)), "Reader did not enter the native callback.");
        Task disposeTask = Task.Run(() =>
        {
            disposeStarted.Set();
            page.Dispose();
        });
        Assert.True(disposeStarted.Wait(TimeSpan.FromSeconds(2)), "Dispose task did not start.");

        try
        {
            Assert.True(
                SpinWait.SpinUntil(() => page.State == PageState.Disposed, TimeSpan.FromSeconds(2)),
                "Dispose did not transition the page to its closed state.");
            Assert.False(disposeTask.IsCompleted);
        }
        finally
        {
            releaseReader.Set();
        }

        Assert.True(await readTask.WaitAsync(TimeSpan.FromSeconds(2)));
        await disposeTask.WaitAsync(TimeSpan.FromSeconds(2));

        StorageMetrics final = ledger.Snapshot(0);
        Assert.Equal(0, page.ActiveReaders);
        Assert.Equal(baseline.LiveBytes, final.LiveBytes);
        Assert.Equal(baseline.ActiveReaders, final.ActiveReaders);
        Assert.Equal(baseline.FreeCount + 1, final.FreeCount);
    }

    [Fact]
    public void MultipleAllocationsReturnLiveBytesToRecordedBaseline()
    {
        NativeMemoryLedger ledger = new();
        StorageMetrics baseline = ledger.Snapshot(0);
        NativePage[] pages =
        [
            new(1, 31, ledger),
            new(2, 64, ledger, alignment: 64, testMode: true),
            new(3, 257, ledger, zeroOnRelease: true),
        ];

        try
        {
            StorageMetrics allocated = ledger.Snapshot(0);
            Assert.True(allocated.LiveBytes > baseline.LiveBytes);
            Assert.Equal(baseline.AllocationCount + pages.Length, allocated.AllocationCount);
        }
        finally
        {
            foreach (NativePage page in pages)
            {
                page.Dispose();
            }
        }

        StorageMetrics final = ledger.Snapshot(0);
        Assert.Equal(baseline.LiveBytes, final.LiveBytes);
        Assert.Equal(baseline.ReservedBytes, final.ReservedBytes);
        Assert.Equal(baseline.CommittedBytes, final.CommittedBytes);
        Assert.Equal(baseline.FreeCount + pages.Length, final.FreeCount);
    }

    private static byte ReadSingleByte(NativePage page, RecordHandle handle)
    {
        ByteCapture capture = new();
        Assert.True(page.TryReadBytes(
            handle,
            capture,
            static (value, state) =>
            {
                Assert.Equal(1, value.Length);
                state.Value = value[0];
            }));
        return capture.Value;
    }

    private sealed class ByteCapture
    {
        internal byte Value { get; set; }
    }
}
