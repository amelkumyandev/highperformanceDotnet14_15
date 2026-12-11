using ManagedVsOffHeap.BinaryTtlCache;

namespace Differential.Tests;

internal sealed class CacheReferenceModel(long byteBudget, ManualTimeProvider clock)
{
    private readonly Dictionary<ulong, Entry> _entries = [];
    private ulong _sequence;
    private long _logicalBytes;
    private long _occupiedBytes;

    internal long ExpiredCount { get; private set; }

    internal long EvictedCount { get; private set; }

    internal long ReplacementCount { get; private set; }

    internal bool Put(ulong key, ReadOnlySpan<byte> value, TimeSpan ttl)
    {
        if (ttl <= TimeSpan.Zero)
        {
            if (_entries.Remove(key, out Entry removed))
            {
                _logicalBytes -= removed.Value.Length;
                _occupiedBytes -= removed.ClassSize;
            }

            return true;
        }

        if (value.Length > CacheSizeClasses.MaximumValueBytes)
        {
            return false;
        }

        long expiration = CacheExpiration.GetDeadline(clock, ttl);
        RemoveExpired();
        int classSize = CacheSizeClasses.GetClassSize(value.Length);
        if (classSize > byteBudget)
        {
            return false;
        }

        if (_entries.Remove(key, out Entry previous))
        {
            _logicalBytes -= previous.Value.Length;
            _occupiedBytes -= previous.ClassSize;
            ReplacementCount++;
        }

        Entry entry = new(value.ToArray(), expiration, ++_sequence, classSize);
        _entries.Add(key, entry);
        _logicalBytes += value.Length;
        _occupiedBytes += classSize;
        Evict(byteBudget);
        return _entries.ContainsKey(key);
    }

    internal bool TryRead(ulong key, out byte[] value)
    {
        if (!_entries.TryGetValue(key, out Entry entry))
        {
            value = [];
            return false;
        }

        if (CacheExpiration.IsExpired(clock, entry.ExpiresAtTimestamp))
        {
            _entries.Remove(key);
            _logicalBytes -= entry.Value.Length;
            _occupiedBytes -= entry.ClassSize;
            ExpiredCount++;
            value = [];
            return false;
        }

        value = entry.Value;
        return true;
    }

    internal bool Remove(ulong key)
    {
        if (!_entries.Remove(key, out Entry entry))
        {
            return false;
        }

        _logicalBytes -= entry.Value.Length;
        _occupiedBytes -= entry.ClassSize;
        if (CacheExpiration.IsExpired(clock, entry.ExpiresAtTimestamp))
        {
            ExpiredCount++;
            return false;
        }

        return true;
    }

    internal int RemoveExpired()
    {
        long now = clock.GetTimestamp();
        ulong[] expired = _entries
            .Where(pair => pair.Value.ExpiresAtTimestamp <= now)
            .Select(static pair => pair.Key)
            .ToArray();
        foreach (ulong key in expired)
        {
            Entry entry = _entries[key];
            _entries.Remove(key);
            _logicalBytes -= entry.Value.Length;
            _occupiedBytes -= entry.ClassSize;
            ExpiredCount++;
        }

        return expired.Length;
    }

    internal int Evict(long targetBytes)
    {
        RemoveExpired();
        int count = 0;
        while (_occupiedBytes > targetBytes)
        {
            KeyValuePair<ulong, Entry> oldest = _entries
                .OrderBy(static pair => pair.Value.Sequence)
                .ThenBy(static pair => pair.Key)
                .First();
            _entries.Remove(oldest.Key);
            _logicalBytes -= oldest.Value.Value.Length;
            _occupiedBytes -= oldest.Value.ClassSize;
            EvictedCount++;
            count++;
        }

        return count;
    }

    internal (long Items, long LogicalBytes) Metrics => (_entries.Count, _logicalBytes);

    internal IEnumerable<KeyValuePair<ulong, byte[]>> Items =>
        _entries.OrderBy(static pair => pair.Key)
            .Select(static pair => KeyValuePair.Create(pair.Key, pair.Value.Value));

    internal ulong Checksum()
    {
        ulong hash = 14695981039346656037UL;
        foreach ((ulong key, Entry entry) in _entries.OrderBy(static pair => pair.Key))
        {
            hash = Mix(hash, key);
            foreach (byte value in entry.Value)
            {
                hash = Mix(hash, value);
            }
        }

        return hash;
    }

    internal static ulong Mix(ulong hash, ulong value)
    {
        hash ^= value;
        return hash * 1099511628211UL;
    }

    private readonly record struct Entry(byte[] Value, long ExpiresAtTimestamp, ulong Sequence, int ClassSize);
}

internal sealed class ManualTimeProvider(DateTimeOffset initial) : TimeProvider
{
    private long _utcTicks = initial.UtcTicks;
    private long _timestamp;

    public override long TimestampFrequency => TimeSpan.TicksPerSecond;

    public override DateTimeOffset GetUtcNow() => new(Interlocked.Read(ref _utcTicks), TimeSpan.Zero);

    public override long GetTimestamp() => Interlocked.Read(ref _timestamp);

    internal void Advance(TimeSpan amount)
    {
        Interlocked.Add(ref _utcTicks, amount.Ticks);
        Interlocked.Add(ref _timestamp, amount.Ticks);
    }
}
