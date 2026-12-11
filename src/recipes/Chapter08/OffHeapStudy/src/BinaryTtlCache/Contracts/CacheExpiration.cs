namespace ManagedVsOffHeap.BinaryTtlCache;

/// <summary>
/// Converts TTL durations to the monotonic timestamp domain exposed by
/// <see cref="TimeProvider"/>. Wall-clock time is intentionally excluded.
/// </summary>
public static class CacheExpiration
{
    public static long GetDeadline(TimeProvider timeProvider, TimeSpan ttl)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(ttl, TimeSpan.Zero);

        long now = timeProvider.GetTimestamp();
        long frequency = timeProvider.TimestampFrequency;
        if (frequency <= 0)
        {
            throw new InvalidOperationException("TimeProvider.TimestampFrequency must be positive.");
        }

        UInt128 scaled = (UInt128)(ulong)ttl.Ticks * (ulong)frequency;
        UInt128 delta = (scaled + (ulong)TimeSpan.TicksPerSecond - 1) /
            (ulong)TimeSpan.TicksPerSecond;
        if (delta >= (UInt128)long.MaxValue || now >= long.MaxValue - (long)delta)
        {
            return long.MaxValue;
        }

        return now + (long)delta;
    }

    public static bool IsExpired(TimeProvider timeProvider, long deadline) =>
        timeProvider.GetTimestamp() >= deadline;

    public static bool IsExpired(long now, long deadline) => now >= deadline;
}
