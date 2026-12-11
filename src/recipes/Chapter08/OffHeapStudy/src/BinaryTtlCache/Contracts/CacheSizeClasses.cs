namespace ManagedVsOffHeap.BinaryTtlCache;

public static class CacheSizeClasses
{
    public const int MaximumValueBytes = 16 * 1024 * 1024;

    public static ReadOnlySpan<int> Values =>
    [
        64,
        256,
        1024,
        4 * 1024,
        8 * 1024,
        16 * 1024,
        32 * 1024,
        64 * 1024,
        128 * 1024,
        256 * 1024,
        512 * 1024,
        1024 * 1024,
    ];

    public static int GetClassSize(int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length > MaximumValueBytes)
        {
            throw new ArgumentOutOfRangeException(
                nameof(length),
                $"Cache values cannot exceed {MaximumValueBytes} bytes.");
        }

        foreach (int size in Values)
        {
            if (length <= size)
            {
                return size;
            }
        }

        const int extentGranularity = 4 * 1024;
        return checked((length + extentGranularity - 1) / extentGranularity * extentGranularity);
    }
}
