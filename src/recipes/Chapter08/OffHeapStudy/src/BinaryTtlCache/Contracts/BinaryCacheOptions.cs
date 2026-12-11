using ManagedVsOffHeap.Storage;

namespace ManagedVsOffHeap.BinaryTtlCache;

public sealed record BinaryCacheOptions
{
    public long ByteBudget { get; init; } = 256L * 1024 * 1024;

    public int PageBytes { get; init; } = StorageDefaults.CachePageBytes;

    public bool ZeroOnRelease { get; init; }

    public TimeProvider TimeProvider { get; init; } = TimeProvider.System;

    public TimeSpan DisposalTimeout { get; init; } = StorageDefaults.DisposalTimeout;

    public void Validate()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(ByteBudget);
        ArgumentOutOfRangeException.ThrowIfLessThan(PageBytes, 256 * 1024);
        ArgumentNullException.ThrowIfNull(TimeProvider);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(DisposalTimeout, TimeSpan.Zero);
    }
}
