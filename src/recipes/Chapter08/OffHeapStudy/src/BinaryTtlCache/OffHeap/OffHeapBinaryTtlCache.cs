using ManagedVsOffHeap.NativeMemory;
using ManagedVsOffHeap.Storage;

namespace ManagedVsOffHeap.BinaryTtlCache.OffHeap;

public sealed class OffHeapBinaryTtlCache : IBinaryTtlCache
{
    private const int QueueCompactionFloor = 1024;

    private readonly ReaderWriterLockSlim _gate = new(LockRecursionPolicy.NoRecursion);
    private readonly BinaryCacheOptions _options;
    private readonly NativeMemoryLedger _ledger = new();
    private readonly Dictionary<ulong, CacheEntry> _entries = new();
    private readonly Dictionary<long, SlabPage> _pages = new();
    private readonly Dictionary<int, SlabPage?> _availablePages = new();
    private PriorityQueue<CacheQueueToken, (long ExpiresAtTimestamp, ulong Sequence)> _expirations = new();
    private PriorityQueue<CacheQueueToken, ulong> _evictions = new();
    private long _nextPageId = 1;
    private long _logicalBytes;
    private long _occupiedBytes;
    private ulong _nextSequence;
    private long _expiredCount;
    private long _evictedCount;
    private long _replacementCount;
    private readonly int _disposalTimeoutMilliseconds;
    private int _disposeState;

    public OffHeapBinaryTtlCache(BinaryCacheOptions? options = null, bool testMode = false)
    {
        _options = options ?? new BinaryCacheOptions();
        _options.Validate();
        TestMode = testMode;
        _disposalTimeoutMilliseconds = ToMonitorTimeoutMilliseconds(_options.DisposalTimeout);
    }

    public bool TestMode { get; }

    public bool Put(ulong key, ReadOnlySpan<byte> value, TimeSpan ttl)
    {
        _gate.EnterWriteLock();
        try
        {
            ThrowIfDisposed();

            if (ttl <= TimeSpan.Zero)
            {
                if (_entries.Remove(key, out CacheEntry expiringEntry))
                {
                    Release(key, expiringEntry);
                    _logicalBytes -= expiringEntry.Length;
                    _occupiedBytes -= expiringEntry.ClassSize;
                }

                TryCompactQueues();
                return true;
            }

            if (value.Length > CacheSizeClasses.MaximumValueBytes || value.Length > _options.ByteBudget)
            {
                return false;
            }

            long nowTimestamp = _options.TimeProvider.GetTimestamp();
            long expiresAtTimestamp = CacheExpiration.GetDeadline(_options.TimeProvider, ttl);
            RemoveExpiredCore(nowTimestamp);
            int classSize = CacheSizeClasses.GetClassSize(value.Length);
            if (classSize > _options.ByteBudget)
            {
                return false;
            }

            bool isReplacement = _entries.TryGetValue(key, out CacheEntry previous);
            try
            {
                EnsureControlCapacity(isReplacement);
            }
            catch (OutOfMemoryException)
            {
                _ledger.RecordControlAllocationFailure();
                return false;
            }

            if (!TryAllocate(key, value, classSize, out _, out RecordHandle handle))
            {
                return false;
            }

            ulong sequence = NextSequence();
            CacheEntry replacement = new(handle, value.Length, classSize, expiresAtTimestamp, sequence);
            if (isReplacement)
            {
                _entries[key] = replacement;
                Release(key, previous);
                _logicalBytes -= previous.Length;
                _occupiedBytes -= previous.ClassSize;
                _replacementCount++;
            }
            else
            {
                _entries.Add(key, replacement);
            }

            CacheQueueToken token = new(key, sequence);
            _expirations.Enqueue(token, (expiresAtTimestamp, sequence));
            _evictions.Enqueue(token, sequence);

            _logicalBytes += value.Length;
            _occupiedBytes += classSize;
            EvictToBudgetCore(_options.ByteBudget);
            TryCompactQueues();
            return _entries.ContainsKey(key);
        }
        finally
        {
            _gate.ExitWriteLock();
        }
    }

    public bool TryRead<TState>(ulong key, TState state, CacheValueReader<TState> reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        CacheEntry expiredEntry = default;
        bool observedExpired = false;
        _gate.EnterReadLock();
        try
        {
            ThrowIfDisposed();
            if (!_entries.TryGetValue(key, out CacheEntry entry))
            {
                return false;
            }

            if (CacheExpiration.IsExpired(_options.TimeProvider, entry.ExpiresAtTimestamp))
            {
                expiredEntry = entry;
                observedExpired = true;
            }
            else
            {
                if (!_pages.TryGetValue(entry.Handle.PageId, out SlabPage? page))
                {
                    return false;
                }

                return page.TryRead(entry.Handle, key, state, reader);
            }
        }
        finally
        {
            _gate.ExitReadLock();
        }

        if (!observedExpired)
        {
            return false;
        }

        _gate.EnterWriteLock();
        try
        {
            ThrowIfDisposed();
            if (_entries.TryGetValue(key, out CacheEntry current) &&
                current == expiredEntry &&
                CacheExpiration.IsExpired(_options.TimeProvider, current.ExpiresAtTimestamp))
            {
                _entries.Remove(key);
                Release(key, current);
                _logicalBytes -= current.Length;
                _occupiedBytes -= current.ClassSize;
                _expiredCount++;
            }

            return false;
        }
        finally
        {
            _gate.ExitWriteLock();
        }
    }

    public bool Remove(ulong key)
    {
        _gate.EnterWriteLock();
        try
        {
            ThrowIfDisposed();
            if (!_entries.Remove(key, out CacheEntry entry))
            {
                return false;
            }

            bool expired = CacheExpiration.IsExpired(_options.TimeProvider, entry.ExpiresAtTimestamp);
            Release(key, entry);
            _logicalBytes -= entry.Length;
            _occupiedBytes -= entry.ClassSize;
            if (expired)
            {
                _expiredCount++;
                TryCompactQueues();
                return false;
            }

            TryCompactQueues();
            return true;
        }
        finally
        {
            _gate.ExitWriteLock();
        }
    }

    public int RemoveExpired()
    {
        _gate.EnterWriteLock();
        try
        {
            ThrowIfDisposed();
            int removed = RemoveExpiredCore(_options.TimeProvider.GetTimestamp());
            TryCompactQueues();
            return removed;
        }
        finally
        {
            _gate.ExitWriteLock();
        }
    }

    public int EvictToByteBudget(long targetBytes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(targetBytes);
        _gate.EnterWriteLock();
        try
        {
            ThrowIfDisposed();
            RemoveExpiredCore(_options.TimeProvider.GetTimestamp());
            int removed = EvictToBudgetCore(targetBytes);
            TryCompactQueues();
            return removed;
        }
        finally
        {
            _gate.ExitWriteLock();
        }
    }

    public BinaryCacheMetrics GetMetrics()
    {
        _gate.EnterReadLock();
        try
        {
            ThrowIfDisposed();
            return new BinaryCacheMetrics(
                _ledger.Snapshot(_logicalBytes, _occupiedBytes),
                _entries.Count,
                _expiredCount,
                _evictedCount,
                _replacementCount);
        }
        finally
        {
            _gate.ExitReadLock();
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
            lockTaken = _gate.TryEnterWriteLock(_disposalTimeoutMilliseconds);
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
                foreach (SlabPage page in _pages.Values)
                {
                    page.Dispose();
                }

                _entries.Clear();
                _pages.Clear();
                _availablePages.Clear();
                _expirations.Clear();
                _evictions.Clear();
                _logicalBytes = 0;
                _occupiedBytes = 0;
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
                _gate.ExitWriteLock();
            }
        }
    }

    private bool TryAllocate(
        ulong key,
        ReadOnlySpan<byte> value,
        int classSize,
        out SlabPage selectedPage,
        out RecordHandle handle)
    {
        if (!_availablePages.ContainsKey(classSize))
        {
            try
            {
                _availablePages.Add(classSize, null);
            }
            catch (OutOfMemoryException)
            {
                _ledger.RecordControlAllocationFailure();
                selectedPage = null!;
                handle = default;
                return false;
            }
        }

        while (_availablePages[classSize] is SlabPage availablePage)
        {
            _availablePages[classSize] = availablePage.NextAvailablePage;
            availablePage.NextAvailablePage = null;
            availablePage.IsAllocationQueued = false;
            if (availablePage.TryAllocate(key, value, out handle))
            {
                QueueForAllocation(availablePage);
                selectedPage = availablePage;
                return true;
            }

            if (availablePage.IsPermanentlyExhausted)
            {
                RetirePermanentlyExhaustedPage(availablePage);
            }
        }

        try
        {
            if (_nextPageId == long.MaxValue)
            {
                _ledger.RecordControlAllocationFailure();
                selectedPage = null!;
                handle = default;
                return false;
            }

            int capacity = Math.Max(_options.PageBytes, classSize);
            SlabPage page = new(
                _nextPageId++,
                capacity,
                classSize,
                _ledger,
                _options.ZeroOnRelease,
                TestMode,
                _options.DisposalTimeout);
            _pages.Add(page.PageId, page);
            if (!page.TryAllocate(key, value, out handle))
            {
                throw new InvalidOperationException("A newly allocated slab could not satisfy the request.");
            }

            QueueForAllocation(page);
            selectedPage = page;
            return true;
        }
        catch (OutOfMemoryException)
        {
            selectedPage = null!;
            handle = default;
            return false;
        }
    }

    private int EvictToBudgetCore(long targetBytes)
    {
        int removed = 0;
        while (_occupiedBytes > targetBytes)
        {
            if (!_evictions.TryDequeue(out CacheQueueToken token, out _))
            {
                throw new InvalidOperationException("The eviction index is inconsistent with live cache bytes.");
            }

            if (!_entries.TryGetValue(token.Key, out CacheEntry entry) ||
                entry.Sequence != token.Sequence)
            {
                continue;
            }

            _entries.Remove(token.Key);
            Release(token.Key, entry);
            _logicalBytes -= entry.Length;
            _occupiedBytes -= entry.ClassSize;
            _evictedCount++;
            removed++;
        }

        return removed;
    }

    private int RemoveExpiredCore(long nowTicks)
    {
        int removed = 0;
        while (_expirations.TryPeek(out CacheQueueToken token, out var priority) &&
            priority.ExpiresAtTimestamp <= nowTicks)
        {
            _expirations.Dequeue();
            if (!_entries.TryGetValue(token.Key, out CacheEntry entry) ||
                entry.Sequence != token.Sequence ||
                entry.ExpiresAtTimestamp > nowTicks)
            {
                continue;
            }

            _entries.Remove(token.Key);
            Release(token.Key, entry);
            _logicalBytes -= entry.Length;
            _occupiedBytes -= entry.ClassSize;
            _expiredCount++;
            removed++;
        }

        return removed;
    }

    private void EnsureControlCapacity(bool isReplacement)
    {
        if (!isReplacement)
        {
            _entries.EnsureCapacity(checked(_entries.Count + 1));
        }

        _expirations.EnsureCapacity(checked(_expirations.Count + 1));
        _evictions.EnsureCapacity(checked(_evictions.Count + 1));
    }

    private void TryCompactQueues()
    {
        int scaledCount = _entries.Count > (int.MaxValue - 16) / 4
            ? int.MaxValue
            : (_entries.Count * 4) + 16;
        int threshold = Math.Max(QueueCompactionFloor, scaledCount);
        if (_expirations.Count <= threshold && _evictions.Count <= threshold)
        {
            return;
        }

        PriorityQueue<CacheQueueToken, (long ExpiresAtTimestamp, ulong Sequence)> expirations =
            new(_entries.Count);
        PriorityQueue<CacheQueueToken, ulong> evictions = new(_entries.Count);
        foreach ((ulong key, CacheEntry entry) in _entries)
        {
            CacheQueueToken token = new(key, entry.Sequence);
            expirations.Enqueue(token, (entry.ExpiresAtTimestamp, entry.Sequence));
            evictions.Enqueue(token, entry.Sequence);
        }

        _expirations = expirations;
        _evictions = evictions;
    }

    private ulong NextSequence()
    {
        if (_nextSequence == ulong.MaxValue)
        {
            throw new InvalidOperationException("The cache operation sequence is exhausted.");
        }

        return ++_nextSequence;
    }

    private void QueueForAllocation(SlabPage page)
    {
        if (!page.HasReusableSlots || page.IsAllocationQueued)
        {
            return;
        }

        if (!_availablePages.TryGetValue(page.SlotSize, out SlabPage? head))
        {
            throw new InvalidOperationException("The slab class has no allocation free-list.");
        }

        page.NextAvailablePage = head;
        _availablePages[page.SlotSize] = page;
        page.IsAllocationQueued = true;
    }

    private void RetirePermanentlyExhaustedPage(SlabPage page)
    {
        if (!_pages.Remove(page.PageId))
        {
            return;
        }

        page.Dispose();
    }

    private void Release(ulong key, CacheEntry entry)
    {
        if (!_pages.TryGetValue(entry.Handle.PageId, out SlabPage? page))
        {
            throw new InvalidOperationException("The cache index referred to a missing native slab page.");
        }

        if (!page.Release(entry.Handle, key))
        {
            throw new InvalidOperationException("The cache index referred to an invalid native slab slot.");
        }

        QueueForAllocation(page);
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposeState) != 0, this);

    private static int ToMonitorTimeoutMilliseconds(TimeSpan timeout)
    {
        double milliseconds = timeout.TotalMilliseconds;
        return milliseconds >= int.MaxValue ? Timeout.Infinite : Math.Max(1, checked((int)Math.Ceiling(milliseconds)));
    }

    private readonly record struct CacheEntry(
        RecordHandle Handle,
        int Length,
        int ClassSize,
        long ExpiresAtTimestamp,
        ulong Sequence);

    private readonly record struct CacheQueueToken(ulong Key, ulong Sequence);

    private sealed class SlabPage : IDisposable
    {
        private readonly NativePage _page;
        private readonly NativeMemoryLedger _ledger;
        private readonly bool _zeroOnRelease;
        private readonly bool _testMode;
        private readonly ulong[] _generations;
        private readonly ulong[] _keys;
        private readonly bool[] _occupied;
        private readonly int[] _freeSlots;
        private int _freeSlotCount;

        internal SlabPage(
            long pageId,
            int capacity,
            int classSize,
            NativeMemoryLedger ledger,
            bool zeroOnRelease,
            bool testMode,
            TimeSpan disposalTimeout)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageId);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(classSize);

            int slotCount = capacity / classSize;
            if (slotCount == 0)
            {
                throw new ArgumentException("The page must contain at least one complete slot.", nameof(capacity));
            }

            PageId = pageId;
            SlotSize = classSize;
            SlotCount = slotCount;
            Capacity = checked(slotCount * classSize);
            State = PageState.Free;
            _ledger = ledger;
            _zeroOnRelease = zeroOnRelease;
            _testMode = testMode;
            _generations = new ulong[slotCount];
            _keys = new ulong[slotCount];
            _occupied = new bool[slotCount];
            _freeSlots = new int[slotCount];
            _freeSlotCount = slotCount;
            for (int slotIndex = 0; slotIndex < slotCount; slotIndex++)
            {
                _freeSlots[slotIndex] = slotCount - slotIndex - 1;
            }

            _page = new NativePage(
                pageId,
                Capacity,
                ledger,
                StorageDefaults.NativeAlignment,
                testMode,
                zeroOnRelease,
                disposalTimeout);
        }

        internal long PageId { get; }

        internal int Capacity { get; }

        internal int SlotSize { get; }

        internal int SlotCount { get; }

        internal int OccupiedCount { get; private set; }

        internal PageState State { get; private set; }

        internal bool IsAllocationQueued { get; set; }

        internal SlabPage? NextAvailablePage { get; set; }

        internal bool HasReusableSlots => _freeSlotCount != 0 && State is PageState.Free or PageState.Active;

        internal bool IsPermanentlyExhausted => OccupiedCount == 0 && _freeSlotCount == 0;

        internal bool TryAllocate(ulong key, ReadOnlySpan<byte> value, out RecordHandle handle)
        {
            if ((uint)value.Length > (uint)SlotSize || State is PageState.Disposed or PageState.Retiring)
            {
                handle = default;
                return false;
            }

            while (_freeSlotCount != 0)
            {
                int slotIndex = _freeSlots[--_freeSlotCount];
                ulong currentGeneration = _generations[slotIndex];
                if (currentGeneration == ulong.MaxValue)
                {
                    continue;
                }

                ulong generation = currentGeneration == 0
                    ? StorageDefaults.InitialGeneration
                    : StorageValidation.NextGeneration(currentGeneration);
                uint offset = checked((uint)(slotIndex * SlotSize));

                // The payload reaches native memory before the logical slot can be
                // published through the cache index (MEM-001).
                _page.WriteBytes(offset, value);
                _generations[slotIndex] = generation;
                _keys[slotIndex] = key;
                _occupied[slotIndex] = true;
                OccupiedCount++;
                State = PageState.Active;
                handle = new RecordHandle(PageId, offset, checked((uint)value.Length), generation);
                return true;
            }

            handle = default;
            return false;
        }

        internal bool TryRead<TState>(
            RecordHandle handle,
            ulong key,
            TState state,
            CacheValueReader<TState> reader)
        {
            if (!TryResolve(handle, key, out _, out bool generationMismatch, out bool boundsRejected))
            {
                if (generationMismatch)
                {
                    _ledger.RecordGenerationMismatch();
                }

                if (boundsRejected)
                {
                    _ledger.RecordBoundsRejection();
                }

                return false;
            }

            RecordHandle physical = new(handle.PageId, handle.Offset, handle.Length, _page.Generation);
            return _page.TryReadBytes(
                physical,
                (Reader: reader, State: state),
                static (value, tuple) => tuple.Reader(value, tuple.State));
        }

        internal bool Release(RecordHandle handle, ulong key)
        {
            if (!TryResolve(handle, key, out int slotIndex, out _, out _))
            {
                return false;
            }

            if (_zeroOnRelease)
            {
                _page.Fill(handle.Offset, checked((uint)SlotSize), 0);
            }
            else if (_testMode)
            {
                _page.Fill(handle.Offset, checked((uint)SlotSize), 0xDD);
            }

            _occupied[slotIndex] = false;
            _keys[slotIndex] = 0;
            _freeSlots[_freeSlotCount++] = slotIndex;
            OccupiedCount--;
            State = OccupiedCount == 0 ? PageState.Free : PageState.Active;
            return true;
        }

        internal bool TestGuards() => _page.TestGuards();

        public void Dispose()
        {
            if (State == PageState.Disposed)
            {
                return;
            }

            State = PageState.Retiring;
            IsAllocationQueued = false;
            NextAvailablePage = null;
            _page.Dispose();
            State = PageState.Disposed;
        }

        private bool TryResolve(
            RecordHandle handle,
            ulong key,
            out int slotIndex,
            out bool generationMismatch,
            out bool boundsRejected)
        {
            slotIndex = 0;
            generationMismatch = false;
            boundsRejected = false;

            if (State != PageState.Active ||
                handle.PageId != PageId ||
                handle.Offset % (uint)SlotSize != 0 ||
                handle.Length > (uint)SlotSize ||
                !StorageValidation.IsRangeValid(handle.Offset, handle.Length, (nuint)Capacity))
            {
                boundsRejected = true;
                return false;
            }

            uint slotNumber = handle.Offset / (uint)SlotSize;
            if (slotNumber >= (uint)SlotCount)
            {
                boundsRejected = true;
                return false;
            }

            slotIndex = checked((int)slotNumber);
            if (handle.Generation == 0 || handle.Generation != _generations[slotIndex])
            {
                generationMismatch = true;
                return false;
            }

            if (!_occupied[slotIndex] || _keys[slotIndex] != key)
            {
                boundsRejected = true;
                return false;
            }

            return true;
        }
    }
}
