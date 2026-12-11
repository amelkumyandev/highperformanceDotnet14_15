using ManagedVsOffHeap.Storage;

namespace NativeSafety.Tests;

public sealed class StorageValidationTests
{
    [Fact]
    public void RangeValidationUsesWideAdditionAndRejectsOverflowShapes()
    {
        Assert.True(StorageValidation.IsRangeValid(0, 0, 0));
        Assert.True(StorageValidation.IsRangeValid(15, 1, 16));
        Assert.True(StorageValidation.IsRangeValid(16, 0, 16));
        Assert.False(StorageValidation.IsRangeValid(16, 1, 16));
        Assert.False(StorageValidation.IsRangeValid(uint.MaxValue, 2, uint.MaxValue));
        Assert.False(StorageValidation.IsRangeValid(uint.MaxValue, uint.MaxValue, uint.MaxValue));
    }

    [Fact]
    public void RecordRangeValidationRejectsMidRecordAndMalformedLengths()
    {
        Assert.True(StorageValidation.IsRecordRangeValid(8, 8, 32, 8));
        Assert.False(StorageValidation.IsRecordRangeValid(9, 8, 32, 8));
        Assert.False(StorageValidation.IsRecordRangeValid(8, 7, 32, 8));
        Assert.False(StorageValidation.IsRecordRangeValid(8, 8, 32, 0));
        Assert.False(StorageValidation.IsRecordRangeValid(28, 8, 32, 8));
    }

    [Fact]
    public void NextGenerationIncrementsWithoutZeroAndRequiresRetirementAtRollover()
    {
        Assert.Equal(2UL, StorageValidation.NextGeneration(1));
        Assert.Equal(ulong.MaxValue, StorageValidation.NextGeneration(ulong.MaxValue - 1));

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () => StorageValidation.NextGeneration(ulong.MaxValue));
        Assert.Contains("permanent page retirement", exception.Message, StringComparison.Ordinal);
    }
}
