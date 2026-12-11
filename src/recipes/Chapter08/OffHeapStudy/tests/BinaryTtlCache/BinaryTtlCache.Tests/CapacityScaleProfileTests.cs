using ManagedVsOffHeap.BinaryTtlCache;

namespace ManagedVsOffHeap.BinaryTtlCache.Tests;

public sealed class CapacityScaleProfileTests
{
    [Theory]
    [InlineData(1, 1_048_576L)]
    [InlineData(5, 5_242_880L)]
    [InlineData(10, 10_485_760L)]
    [InlineData(25, 26_214_400L)]
    [InlineData(50, 52_428_800L)]
    public void RequestedMatrixUsesExactOneKiBRecords(int datasetGiB, long expectedRecords)
    {
        CapacityScalePlan plan = CapacityScaleProfile.Create(datasetGiB);

        Assert.Equal(datasetGiB, plan.DatasetGiB);
        Assert.Equal(datasetGiB * 1024L * 1024 * 1024, plan.LogicalBytes);
        Assert.Equal(1024, plan.PayloadBytes);
        Assert.Equal(1024, plan.AllocationBytes);
        Assert.Equal(expectedRecords, plan.RecordCount);
        Assert.Equal(plan.LogicalBytes, plan.ExpectedLiveBytes);
        Assert.Equal(
            checked(expectedRecords * CapacityScaleProfile.EstimatedControlBytesPerRecord),
            plan.EstimatedControlBytes);
        Assert.Equal(
            checked(plan.ExpectedLiveBytes + plan.EstimatedControlBytes),
            plan.EstimatedEngineFootprintBytes);
    }

    [Fact]
    public void DatasetMustBePositive()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CapacityScaleProfile.Create(0));
    }
}
