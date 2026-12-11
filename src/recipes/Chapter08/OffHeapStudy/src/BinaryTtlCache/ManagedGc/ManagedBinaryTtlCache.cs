using ManagedVsOffHeap.Storage;

namespace ManagedVsOffHeap.BinaryTtlCache.Managed;

public sealed class ManagedBinaryTtlCache : IBinaryTtlCache
{
    private const int QueueCompactionFloor = 1024;

    private readonly ReaderWriterLockSlim _lock = new(LockRecursionPolicy.NoRecursion);
    private readonly Dictionary<ulong, CacheEntry> _index = [];
    private readonly Dictionary<long, ManagedSlabPage> _pages = [];
    private readonly Dictionary<int, ManagedSlabPage?> _availablePages = [];
    private PriorityQueue<CacheQueueToken, (long ExpiresAtTimestamp, ulong Sequence)> _expirations = new();
    private PriorityQueue<CacheQueueToken, ulong> _evictions = new();
    private readonly TimeProvider _timeProvider;
    private readonly long _byteBudget;
    private readonly int _pageBytes;
    private readonly bool _zeroOnRelease;
    private readonly int _disposalTimeoutMilliseconds;

    private long _nextPageId = 1;
    private ulong _nextSequence;
    private long _logicalBytes;
    private long _liveBytes;
    private long _reservedBytes;
    private long _highWaterBytes;
    private long _allocationCount;
    private long _freeCount;
    private long _allocationFailures;
    private long _activeReaders;
    private long _generationMismatches;
    private long _boundsRejections;
    private long _expiredCount;
    private long _evictedCount;
    private long _replacementCount;
    private int _disposeState;

    public ManagedBinaryTtlCache()
        : this(new BinaryCacheOptions())
    {
    }

    public ManagedBinaryTtlCache(BinaryCacheOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        options.Validate();

        _timeProvider = options.TimeProvider;
        _byteBudget = options.ByteBudget;
        _pageBytes = options.PageBytes;
        _zeroOnRelease = options.ZeroOnRelease;
        _disposalTimeoutMilliseconds = ToMonitorTimeoutMilliseconds(options.DisposalTimeout);
    }

    public bool Put(ulong key, ReadOnlySpan<byte> value, TimeSpan ttl)
    {
        _lock.EnterWriteLock();
        try
        {
            ThrowIfDisposed();

            if (ttl <= TimeSpan.Zero)
            {
                if (_index.TryGetValue(key, out CacheEntry expiringEntry))
                {
                    RemoveEntry(key, expiringEntry);
                }

                TryCompactQueues();
                return true;
            }

            if (value.Length > CacheSizeClasses.MaximumValueBytes)
            {
                return false;
            }

            long nowTimestamp = _timeProvider.GetTimestamp();
            long expiresAtTimestamp = CacheExpiration.GetDeadline(_timeProvider, ttl);
            RemoveExpiredCore(nowTimestamp);

            int allocationSize = CacheSizeClasses.GetClassSize(value.Length);
            if (allocationSize > _byteBudget)
            {
                return false;
            }

            bool isReplacement = _index.TryGetValue(key, out CacheEntry previousEntry);
            try
            {
                EnsureControlCapacity(isReplacement);
            }
            catch (OutOfMemoryException)
            {
                _allocationFailures++;
                return false;
            }

            ulong sequence = NextSequence();
            if (!TryAllocate(key, value.Length, allocationSize, out ManagedSlabPage page, out RecordHandle handle))
            {
                return false;
            }

            page.Write(handle, value);
            CacheEntry entry = new(handle, expiresAtTimestamp, sequence, allocationSize);

            _index[key] = entry;
            _expirations.Enqueue(new CacheQueueToken(key, sequence), (expiresAtTimestamp, sequence));
            _evictions.Enqueue(new CacheQueueToken(key, sequence), sequence);
            _logicalBytes = checked(_logicalBytes + value.Length);
            _liveBytes = checked(_liveBytes + allocationSize);

            if (isReplacement)
            {
                ReleaseEntryStorage(key, previousEntry);
                _logicalBytes = checked(_logicalBytes - previousEntry.Handle.Length);
                _liveBytes = checked(_liveBytes - previousEntry.AllocationSize);
                _replacementCount++;
            }

            EvictCore(_byteBudget);
            TryCompactQueues();
            return true;
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    public bool TryRead<TState>(ulong key, TState state, CacheValueReader<TState> reader)
    {
        ArgumentNullException.ThrowIfNull(reader);

        CacheEntry expiredEntry = default;
        bool observedExpired = false;

        _lock.EnterReadLock();
        try
        {
            ThrowIfDisposed();

            if (!_index.TryGetValue(key, out CacheEntry entry))
            {
                return false;
            }

            if (CacheExpiration.IsExpired(_timeProvider, entry.ExpiresAtTimestamp))
            {
                expiredEntry = entry;
                observedExpired = true;
            }
            else
            {
                if (!TryResolve(key, entry, out ReadOnlySpan<byte> value))
                {
                    throw new InvalidOperationException("The cache index referred to an invalid slab slot.");
                }

                Interlocked.Increment(ref _activeReaders);
                try
                {
                    reader(value, state);
                    return true;
                }
                finally
                {
                    Interlocked.Decrement(ref _activeReaders);
                }
            }
        }
        finally
        {
            _lock.ExitReadLock();
        }

        if (!observedExpired)
        {
            return false;
        }

        _lock.EnterWriteLock();
        try
        {
            ThrowIfDisposed();
            if (_index.TryGetValue(key, out CacheEntry current) &&
                current.Sequence == expiredEntry.Sequence &&
                CacheExpiration.IsExpired(_timeProvider, current.ExpiresAtTimestamp))
            {
                RemoveEntry(key, current);
                _expiredCount++;
            }

            return false;
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    public bool Remove(ulong key)
    {
        _lock.EnterWriteLock();
        try
        {
            ThrowIfDisposed();

            if (!_index.TryGetValue(key, out CacheEntry entry))
            {
                return false;
            }

            if (CacheExpiration.IsExpired(_timeProvider, entry.ExpiresAtTimestamp))
            {
                RemoveEntry(key, entry);
                _expiredCount++;
                TryCompactQueues();
                return false;
            }

            RemoveEntry(key, entry);
            TryCompactQueues();
            return true;
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    public int RemoveExpired()
    {
        _lock.EnterWriteLock();
        try
        {
            ThrowIfDisposed();
            int removed = RemoveExpiredCore(_timeProvider.GetTimestamp());
            TryCompactQueues();
            return removed;
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    public int EvictToByteBudget(long targetBytes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(targetBytes);

        _lock.EnterWriteLock();
        try
        {
            ThrowIfDisposed();
            RemoveExpiredCore(_timeProvider.GetTimestamp());
            int evicted = EvictCore(targetBytes);
            TryCompactQueues();
            return evicted;
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    public BinaryCacheMetrics GetMetrics()
    {
        _lock.EnterReadLock();
        try
        {
            ThrowIfDisposed();

            double fragmentationRatio = _reservedBytes == 0
                ? 0
                : (double)(_reservedBytes - _logicalBytes) / _reservedBytes;
            StorageMetrics storage = new(
                LogicalBytes: _logicalBytes,
                LiveBytes: _liveBytes,
                ReservedBytes: _reservedBytes,
                CommittedBytes: _reservedBytes,
                RetiredBytes: 0,
                HighWaterBytes: _highWaterBytes,
                AllocationCount: _allocationCount,
                FreeCount: _freeCount,
                AllocationFailures: _allocationFailures,
                ActiveReaders: Volatile.Read(ref _activeReaders),
                RetiredPages: 0,
                OldestRetirementAge: TimeSpan.Zero,
                FragmentationRatio: fragmentationRatio,
                GenerationMismatches: _generationMismatches,
                BoundsRejections: _boundsRejections);

            return new BinaryCacheMetrics(
                storage,
                ItemCount: _index.Count,
                ExpiredCount: _expiredCount,
                EvictedCount: _evictedCount,
                ReplacementCount: _replacementCount);
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    public void Dispose()
    {
        if (Volatile.Read(ref _disposeState) == 2)
        {
            return;
        }

        bool lockTaken = false;
        try
        {
            lockTaken = _lock.TryEnterWriteLock(_disposalTimeoutMilliseconds);
            if (!lockTaken)
            {
                if (Volatile.Read(ref _disposeState) == 2)
                {
                    return;
                }

                throw new TimeoutException("Timed out waiting for active cache operations to finish during disposal.");
            }

            if (_disposeState == 2)
            {
                return;
            }

            Volatile.Write(ref _disposeState, 1);
            try
            {
                foreach (ManagedSlabPage page in _pages.Values)
                {
                    page.DisposePage(_zeroOnRelease);
                    _freeCount++;
                }

                _index.Clear();
                _pages.Clear();
                _availablePages.Clear();
                _expirations.Clear();
                _evictions.Clear();
                _logicalBytes = 0;
                _liveBytes = 0;
                _reservedBytes = 0;
            }
            finally
            {
                Volatile.Write(ref _disposeState, 2);
            }
        }
        finally
        {
            if (lockTaken)
            {
                _lock.ExitWriteLock();
            }
        }
    }

    private bool TryAllocate(
        ulong key,
        int valueLength,
        int allocationSize,
        out ManagedSlabPage selectedPage,
        out RecordHandle handle)
    {
        if (!_availablePages.ContainsKey(allocationSize))
        {
            try
            {
                _availablePages.Add(allocationSize, null);
            }
            catch (OutOfMemoryException)
            {
                _allocationFailures++;
                selectedPage = null!;
                handle = default;
                return false;
            }
        }

        while (_availablePages[allocationSize] is ManagedSlabPage availablePage)
        {
            ManagedSlabPage page = availablePage;
            _availablePages[allocationSize] = page.NextAvailablePage;
            page.NextAvailablePage = null;
            page.IsAllocationQueued = false;
            if (page.TryAllocate(key, valueLength, out handle))
            {
                QueueForAllocation(page);
                selectedPage = page;
                return true;
            }

            if (page.IsPermanentlyExhausted)
            {
                RetirePermanentlyExhaustedPage(page);
            }
        }

        try
        {
            int capacity = Math.Max(_pageBytes, allocationSize);
            if (_nextPageId == long.MaxValue)
            {
                _allocationFailures++;
                selectedPage = null!;
                handle = default;
                return false;
            }

            long pageId = _nextPageId++;
            ManagedSlabPage newPage = new(pageId, capacity, allocationSize);
            _pages.Add(pageId, newPage);
            _reservedBytes = checked(_reservedBytes + capacity);
            _highWaterBytes = Math.Max(_highWaterBytes, _reservedBytes);
            _allocationCount++;

            if (!newPage.TryAllocate(key, valueLength, out handle))
            {
                throw new InvalidOperationException("A newly allocated slab page did not contain a reusable slot.");
            }

            QueueForAllocation(newPage);
            selectedPage = newPage;
            return true;
        }
        catch (OutOfMemoryException)
        {
            _allocationFailures++;
            selectedPage = null!;
            handle = default;
            return false;
        }
    }

    private bool TryResolve(ulong key, in CacheEntry entry, out ReadOnlySpan<byte> value)
    {
        if (!_pages.TryGetValue(entry.Handle.PageId, out ManagedSlabPage? page))
        {
            Interlocked.Increment(ref _boundsRejections);
            value = default;
            return false;
        }

        bool resolved = page.TryGetValue(
            entry.Handle,
            key,
            out value,
            out bool generationMismatch,
            out bool boundsRejected);
        if (generationMismatch)
        {
            Interlocked.Increment(ref _generationMismatches);
        }

        if (boundsRejected)
        {
            Interlocked.Increment(ref _boundsRejections);
        }

        return resolved;
    }

    private int RemoveExpiredCore(long nowTicks)
    {
        int removed = 0;
        while (_expirations.TryPeek(out CacheQueueToken token, out var priority) &&
            priority.ExpiresAtTimestamp <= nowTicks)
        {
            _expirations.Dequeue();
            if (!_index.TryGetValue(token.Key, out CacheEntry entry) ||
                entry.Sequence != token.Sequence ||
                entry.ExpiresAtTimestamp > nowTicks)
            {
                continue;
            }

            RemoveEntry(token.Key, entry);
            removed++;
        }

        _expiredCount = checked(_expiredCount + removed);
        return removed;
    }

    private int EvictCore(long targetBytes)
    {
        int evicted = 0;
        while (_liveBytes > targetBytes)
        {
            if (!_evictions.TryDequeue(out CacheQueueToken token, out _))
            {
                throw new InvalidOperationException("The eviction index is inconsistent with live cache bytes.");
            }

            if (!_index.TryGetValue(token.Key, out CacheEntry entry) || entry.Sequence != token.Sequence)
            {
                continue;
            }

            RemoveEntry(token.Key, entry);
            evicted++;
        }

        _evictedCount = checked(_evictedCount + evicted);
        return evicted;
    }

    private void RemoveEntry(ulong key, in CacheEntry entry)
    {
        if (!_index.Remove(key))
        {
            return;
        }

        ReleaseEntryStorage(key, entry);
        _logicalBytes = checked(_logicalBytes - entry.Handle.Length);
        _liveBytes = checked(_liveBytes - entry.AllocationSize);
    }

    private void ReleaseEntryStorage(ulong key, in CacheEntry entry)
    {
        if (!_pages.TryGetValue(entry.Handle.PageId, out ManagedSlabPage? page) ||
            !page.Release(entry.Handle, key, _zeroOnRelease))
        {
            throw new InvalidOperationException("The cache index referred to an invalid slab slot.");
        }

        QueueForAllocation(page);
    }

    private void QueueForAllocation(ManagedSlabPage page)
    {
        if (!page.HasReusableSlots || page.IsAllocationQueued)
        {
            return;
        }

        if (!_availablePages.TryGetValue(page.SlotSize, out ManagedSlabPage? head))
        {
            throw new InvalidOperationException("The slab class has no allocation free-list.");
        }

        page.NextAvailablePage = head;
        _availablePages[page.SlotSize] = page;
        page.IsAllocationQueued = true;
    }

    private void RetirePermanentlyExhaustedPage(ManagedSlabPage page)
    {
        if (!_pages.Remove(page.PageId))
        {
            return;
        }

        page.DisposePage(_zeroOnRelease);
        _reservedBytes = checked(_reservedBytes - page.Capacity);
        _freeCount++;
    }

    private void EnsureControlCapacity(bool isReplacement)
    {
        if (!isReplacement)
        {
            _index.EnsureCapacity(checked(_index.Count + 1));
        }

        _expirations.EnsureCapacity(checked(_expirations.Count + 1));
        _evictions.EnsureCapacity(checked(_evictions.Count + 1));
    }

    private void TryCompactQueues()
    {
        int scaledCount = _index.Count > (int.MaxValue - 16) / 4
            ? int.MaxValue
            : (_index.Count * 4) + 16;
        int threshold = Math.Max(QueueCompactionFloor, scaledCount);
        if (_expirations.Count <= threshold && _evictions.Count <= threshold)
        {
            return;
        }

        try
        {
            PriorityQueue<CacheQueueToken, (long ExpiresAtTimestamp, ulong Sequence)> expirations =
                new(_index.Count);
            PriorityQueue<CacheQueueToken, ulong> evictions = new(_index.Count);
            foreach ((ulong key, CacheEntry entry) in _index)
            {
                CacheQueueToken token = new(key, entry.Sequence);
                expirations.Enqueue(token, (entry.ExpiresAtTimestamp, entry.Sequence));
                evictions.Enqueue(token, entry.Sequence);
            }

            _expirations = expirations;
            _evictions = evictions;
        }
        catch (OutOfMemoryException)
        {
            // The cache remains correct with stale queue records; compaction is an
            // opportunistic bound on control-plane memory rather than a mutation.
            _allocationFailures++;
        }
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposeState) != 0, this);
    }

    private ulong NextSequence()
    {
        if (_nextSequence == ulong.MaxValue)
        {
            throw new InvalidOperationException("The cache operation sequence is exhausted.");
        }

        return ++_nextSequence;
    }

    private static int ToMonitorTimeoutMilliseconds(TimeSpan timeout)
    {
        double totalMilliseconds = Math.Ceiling(timeout.TotalMilliseconds);
        return totalMilliseconds >= int.MaxValue ? int.MaxValue : checked((int)totalMilliseconds);
    }
}
