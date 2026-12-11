using ManagedVsOffHeap.NativeMemory;

namespace NativeSafety.Tests;

public sealed class EpochReclaimerTests
{
    [Fact]
    [Trait("Category", "NativeSafety")]
    public void RetirementRunsImmediatelyOrAfterTheLastReaderAndDisposalIsIdempotent()
    {
        EpochReclaimer reclaimer = new(TimeSpan.FromSeconds(2));
        int reclaimed = 0;
        Assert.Throws<ArgumentNullException>(() => reclaimer.Retire(null!));

        reclaimer.Retire(() => reclaimed++);
        Assert.Equal(1, reclaimed);
        Assert.Equal(2, reclaimer.CurrentEpoch);

        EpochReadScope scope = reclaimer.Enter();
        Assert.Equal(2, scope.Epoch);
        Assert.Equal(1, reclaimer.ActiveReaders);
        reclaimer.Retire(() => reclaimed++);
        Assert.Equal(1, reclaimed);
        Assert.Equal(3, reclaimer.CurrentEpoch);

        scope.Dispose();
        scope.Dispose();
        Assert.Equal(2, reclaimed);
        Assert.Equal(0, reclaimer.ActiveReaders);

        reclaimer.Dispose();
        reclaimer.Dispose();
        Assert.Throws<ObjectDisposedException>(() => reclaimer.Enter());
        Assert.Throws<ObjectDisposedException>(() => reclaimer.Retire(static () => { }));
    }

    [Fact]
    [Trait("Category", "NativeSafety")]
    public void TimedOutDisposalCanBeRetriedAfterReaderExit()
    {
        EpochReclaimer reclaimer = new(TimeSpan.FromMilliseconds(25));
        EpochReadScope scope = reclaimer.Enter();

        Assert.Throws<TimeoutException>(reclaimer.Dispose);
        Assert.Equal(1, reclaimer.ActiveReaders);

        scope.Dispose();
        reclaimer.Dispose();
        Assert.Throws<ObjectDisposedException>(() => reclaimer.Enter());
    }

    [Fact]
    [Trait("Category", "NativeSafety")]
    public async Task ConcurrentDisposalAttemptIsRejectedWhileFirstAttemptWaitsForReader()
    {
        EpochReclaimer reclaimer = new(TimeSpan.FromSeconds(2));
        EpochReadScope scope = reclaimer.Enter();
        using ManualResetEventSlim disposeStarted = new(false);
        Task disposal = Task.Run(() =>
        {
            disposeStarted.Set();
            reclaimer.Dispose();
        });

        Assert.True(disposeStarted.Wait(TimeSpan.FromSeconds(1)));
        Assert.True(SpinWait.SpinUntil(
            () => IsRejectingNewReaders(reclaimer),
            TimeSpan.FromSeconds(1)));
        Assert.Throws<InvalidOperationException>(reclaimer.Dispose);

        scope.Dispose();
        await disposal.WaitAsync(TimeSpan.FromSeconds(1));
        Assert.Equal(0, reclaimer.ActiveReaders);
    }

    private static bool IsRejectingNewReaders(EpochReclaimer reclaimer)
    {
        try
        {
            reclaimer.Enter().Dispose();
            return false;
        }
        catch (ObjectDisposedException)
        {
            return true;
        }
    }
}
