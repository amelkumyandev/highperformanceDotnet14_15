using ManagedVsOffHeap.BinaryTtlCache;
using ManagedVsOffHeap.Storage;

namespace Storage.ContractTests;

public sealed class StorageContractsTests
{
    [Theory]
    [InlineData(0u, 0u, 0ul, true)]
    [InlineData(0u, 16u, 16ul, true)]
    [InlineData(15u, 1u, 16ul, true)]
    [InlineData(16u, 0u, 16ul, true)]
    [InlineData(16u, 1u, 16ul, false)]
    [InlineData(uint.MaxValue, uint.MaxValue, ulong.MaxValue, true)]
    public void RangeValidationUsesOverflowSafeAddition(
        uint offset,
        uint length,
        ulong capacity,
        bool expected)
    {
        Assert.Equal(expected, StorageValidation.IsRangeValid(offset, length, (nuint)capacity));
    }

    [Theory]
    [InlineData(0u, 48u, 96ul, 48u, true)]
    [InlineData(48u, 48u, 96ul, 48u, true)]
    [InlineData(1u, 48u, 96ul, 48u, false)]
    [InlineData(48u, 47u, 96ul, 48u, false)]
    [InlineData(96u, 48u, 96ul, 48u, false)]
    [InlineData(0u, 0u, 96ul, 0u, false)]
    public void RecordValidationRequiresExactAlignedBoundedRecords(
        uint offset,
        uint length,
        ulong capacity,
        uint recordSize,
        bool expected)
    {
        Assert.Equal(
            expected,
            StorageValidation.IsRecordRangeValid(offset, length, (nuint)capacity, recordSize));
    }

    [Fact]
    public void GenerationSequenceNeverProducesZeroAndRejectsRollover()
    {
        Assert.Equal(2UL, StorageValidation.NextGeneration(StorageDefaults.InitialGeneration));
        Assert.Throws<InvalidOperationException>(() => StorageValidation.NextGeneration(ulong.MaxValue));
    }

    [Theory]
    [InlineData(0L, 0u, 0u, 0UL, false)]
    [InlineData(1L, 0u, 0u, 1UL, true)]
    [InlineData(-1L, 0u, 0u, 1UL, false)]
    [InlineData(1L, 0u, 0u, 0UL, false)]
    public void HandleValidityRequiresPositivePageAndNonzeroGeneration(
        long pageId,
        uint offset,
        uint length,
        ulong generation,
        bool expected)
    {
        Assert.Equal(expected, new RecordHandle(pageId, offset, length, generation).IsValid);
    }

    [Theory]
    [InlineData(0, 64)]
    [InlineData(64, 64)]
    [InlineData(65, 256)]
    [InlineData(256, 256)]
    [InlineData(257, 1024)]
    [InlineData(4097, 8192)]
    [InlineData(8192, 8192)]
    [InlineData(8193, 16384)]
    [InlineData(16385, 32768)]
    [InlineData(32769, 65536)]
    [InlineData(65537, 131072)]
    [InlineData(131073, 262144)]
    [InlineData(262144, 262144)]
    [InlineData(262145, 524288)]
    [InlineData(524289, 1048576)]
    [InlineData(1048576, 1048576)]
    [InlineData(1048577, 1052672)]
    public void CacheSizeClassesRoundToTheFrozenGeometry(int length, int expected)
    {
        Assert.Equal(expected, CacheSizeClasses.GetClassSize(length));
    }

    [Fact]
    public void CacheSizeClassesRejectNegativeLengths()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CacheSizeClasses.GetClassSize(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CacheSizeClasses.GetClassSize(CacheSizeClasses.MaximumValueBytes + 1));
    }

    [Fact]
    public void FrozenDefaultsRepresentTwoMiBPagesAndPlatformDefaultNativeAlignment()
    {
        Assert.Equal(2 * 1024 * 1024, StorageDefaults.LogicalPageBytes);
        Assert.Equal(StorageDefaults.LogicalPageBytes, StorageDefaults.CachePageBytes);
        Assert.Equal(0, StorageDefaults.NativeAlignment);
        Assert.Equal(TimeSpan.FromSeconds(30), StorageDefaults.DisposalTimeout);
    }

    [Fact]
    public void CacheOptionsValidateBudgetPageGeometryClockAndTimeout()
    {
        new BinaryCacheOptions().Validate();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new BinaryCacheOptions { ByteBudget = 0 }.Validate());
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new BinaryCacheOptions { PageBytes = (256 * 1024) - 1 }.Validate());
        Assert.Throws<ArgumentNullException>(() =>
            new BinaryCacheOptions { TimeProvider = null! }.Validate());
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new BinaryCacheOptions { DisposalTimeout = TimeSpan.Zero }.Validate());
    }
}
