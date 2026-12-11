using ManagedVsOffHeap.NativeMemory;

namespace NativeSafety.Tests;

public sealed class NativeAllocationProbeTests
{
    [Fact]
    [Trait("Category", "NativeSafety")]
    public void AllocationExperimentsExerciseDistinctTouchAndInitializationPolicies()
    {
        Assert.Equal(0, NativeAllocationProbe.AllocateOnly(1));
        Assert.Equal(0, NativeAllocationProbe.AllocateZeroed(4096));
        Assert.Equal(1, NativeAllocationProbe.AllocateAndTouchEveryPage((Environment.SystemPageSize * 2) + 1));
        Assert.Equal(0x5A, NativeAllocationProbe.AllocateAndFill(257, 0x5A));
    }

    [Fact]
    [Trait("Category", "NativeSafety")]
    public void AllocationExperimentsRejectNonpositiveSizesBeforeNativeCalls()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NativeAllocationProbe.AllocateOnly(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => NativeAllocationProbe.AllocateZeroed(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NativeAllocationProbe.AllocateAndTouchEveryPage(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => NativeAllocationProbe.AllocateAndFill(-1, 0x5A));
    }
}
