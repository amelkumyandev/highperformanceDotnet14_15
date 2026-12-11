using ManagedVsOffHeap.BinaryTtlCache.Managed;
using ManagedVsOffHeap.Storage;

namespace Storage.ContractTests;

public sealed class ManagedSlabPageTests
{
    [Fact]
    public void ConstructorRejectsInvalidGeometry()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ManagedSlabPage(0, 64, 64));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ManagedSlabPage(1, 0, 64));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ManagedSlabPage(1, 64, 0));
        Assert.Throws<ArgumentException>(() => new ManagedSlabPage(1, 63, 64));
    }

    [Fact]
    public void AllocationReadReleaseAndReuseValidateEveryHandleComponent()
    {
        ManagedSlabPage page = new(7, 256, 64);
        Assert.Equal(PageState.Free, page.State);
        Assert.True(page.HasReusableSlots);
        Assert.False(page.IsPermanentlyExhausted);
        Assert.False(page.TryAllocate(1, 65, out _));

        Assert.True(page.TryAllocate(42, 4, out RecordHandle handle));
        Assert.Equal(PageState.Active, page.State);
        Assert.Equal(1, page.OccupiedCount);
        page.Write(handle, [1, 2, 3, 4]);

        Assert.True(page.TryGetValue(handle, 42, out ReadOnlySpan<byte> value, out bool mismatch, out bool rejected));
        Assert.Equal(new byte[] { 1, 2, 3, 4 }, value.ToArray());
        Assert.False(mismatch);
        Assert.False(rejected);

        AssertRejected(page, new RecordHandle(8, handle.Offset, handle.Length, handle.Generation), 42);
        AssertRejected(page, new RecordHandle(7, 1, handle.Length, handle.Generation), 42);
        AssertRejected(page, new RecordHandle(7, handle.Offset, 65, handle.Generation), 42);
        AssertRejected(page, new RecordHandle(7, 256, 0, handle.Generation), 42);
        AssertRejected(page, handle, 43);

        RecordHandle wrongGeneration = handle with { Generation = handle.Generation + 1 };
        Assert.False(page.TryGetValue(wrongGeneration, 42, out _, out mismatch, out rejected));
        Assert.True(mismatch);
        Assert.False(rejected);
        Assert.False(page.Release(wrongGeneration, 42, zeroOnRelease: false));
        Assert.False(page.Release(handle, 43, zeroOnRelease: false));

        Assert.True(page.Release(handle, 42, zeroOnRelease: true));
        Assert.Equal(PageState.Free, page.State);
        Assert.False(page.TryGetValue(handle, 42, out _, out mismatch, out rejected));
        Assert.False(mismatch);
        Assert.True(rejected);

        Assert.True(page.TryAllocate(42, 4, out RecordHandle reused));
        Assert.Equal(handle.Offset, reused.Offset);
        Assert.Equal(handle.Generation + 1, reused.Generation);
        Assert.True(page.TryGetValue(reused, 42, out value, out mismatch, out rejected));
        Assert.Equal(new byte[4], value.ToArray());
        Assert.False(mismatch);
        Assert.False(rejected);
        Assert.False(page.TryGetValue(handle, 42, out _, out mismatch, out rejected));
        Assert.True(mismatch);
        Assert.False(rejected);
    }

    [Fact]
    public void FullAndPartiallyReleasedPagesMaintainAllocationState()
    {
        ManagedSlabPage page = new(1, 128, 64);
        Assert.True(page.TryAllocate(1, 64, out RecordHandle first));
        Assert.True(page.TryAllocate(2, 64, out RecordHandle second));
        Assert.False(page.HasReusableSlots);
        Assert.False(page.TryAllocate(3, 64, out RecordHandle rejected));
        Assert.Equal(default, rejected);

        Assert.True(page.Release(first, 1, zeroOnRelease: false));
        Assert.Equal(PageState.Active, page.State);
        Assert.True(page.HasReusableSlots);
        Assert.True(page.Release(second, 2, zeroOnRelease: false));
        Assert.Equal(PageState.Free, page.State);
    }

    [Fact]
    public void WriteAndDisposeRejectInvalidOrClosedPageOperations()
    {
        ManagedSlabPage page = new(3, 128, 64);
        Assert.True(page.TryAllocate(9, 4, out RecordHandle handle));
        Assert.Throws<InvalidOperationException>(() => page.Write(handle with { Offset = 1 }, [1]));
        Assert.True(page.Release(handle, 9, zeroOnRelease: false));
        Assert.Throws<InvalidOperationException>(() => page.Write(handle, [1]));

        page.DisposePage(zeroOnRelease: true);
        page.DisposePage(zeroOnRelease: false);
        Assert.Equal(PageState.Disposed, page.State);
        Assert.False(page.HasReusableSlots);
        Assert.False(page.TryAllocate(10, 1, out _));
        AssertRejected(page, handle, 9);
    }

    private static void AssertRejected(ManagedSlabPage page, RecordHandle handle, ulong key)
    {
        Assert.False(page.TryGetValue(handle, key, out _, out bool mismatch, out bool rejected));
        Assert.False(mismatch);
        Assert.True(rejected);
    }
}
