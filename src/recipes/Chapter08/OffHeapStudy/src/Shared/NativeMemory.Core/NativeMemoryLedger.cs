using System.Diagnostics;
using ManagedVsOffHeap.Storage;

namespace ManagedVsOffHeap.NativeMemory;

public sealed class NativeMemoryLedger
{
    private long _liveBytes;
    private long _reservedBytes;
    private long _committedBytes;
    private long _retiredBytes;
    private long _highWaterBytes;
    private long _allocationCount;
    private long _freeCount;
    private long _allocationFailures;
    private long _activeReaders;
    private long _retiredPages;
    private long _oldestRetirementTimestamp;
    private long _generationMismatches;
    private long _boundsRejections;

    internal void AllocationSucceeded(long bytes)
    {
        long live = Interlocked.Add(ref _liveBytes, bytes);
        Interlocked.Add(ref _reservedBytes, bytes);
        Interlocked.Add(ref _committedBytes, bytes);
        Interlocked.Increment(ref _allocationCount);
        UpdateHighWater(live);
    }

    internal void AllocationFailed() => Interlocked.Increment(ref _allocationFailures);

    public void RecordControlAllocationFailure() => Interlocked.Increment(ref _allocationFailures);

    internal void Freed(long bytes)
    {
        Interlocked.Add(ref _liveBytes, -bytes);
        Interlocked.Add(ref _reservedBytes, -bytes);
        Interlocked.Add(ref _committedBytes, -bytes);
        Interlocked.Increment(ref _freeCount);
    }

    internal void ReaderEntered() => Interlocked.Increment(ref _activeReaders);

    internal void ReaderExited() => Interlocked.Decrement(ref _activeReaders);

    internal void PageRetired(long bytes)
    {
        Interlocked.Add(ref _retiredBytes, bytes);
        if (Interlocked.Increment(ref _retiredPages) == 1)
        {
            Interlocked.Exchange(ref _oldestRetirementTimestamp, Stopwatch.GetTimestamp());
        }
    }

    internal void PageReclaimed(long bytes)
    {
        Interlocked.Add(ref _retiredBytes, -bytes);
        if (Interlocked.Decrement(ref _retiredPages) == 0)
        {
            Interlocked.Exchange(ref _oldestRetirementTimestamp, 0);
        }
    }

    public void RecordGenerationMismatch() => Interlocked.Increment(ref _generationMismatches);

    public void RecordBoundsRejection() => Interlocked.Increment(ref _boundsRejections);

    public StorageMetrics Snapshot(long logicalBytes, long? occupiedBytes = null)
    {
        long allocatedPageBytes = Volatile.Read(ref _liveBytes);
        long live = occupiedBytes ?? allocatedPageBytes;
        ArgumentOutOfRangeException.ThrowIfNegative(live);
        long reserved = Volatile.Read(ref _reservedBytes);
        long retired = Volatile.Read(ref _retiredBytes);
        long oldestTimestamp = Volatile.Read(ref _oldestRetirementTimestamp);
        long elapsedTicks = oldestTimestamp == 0 ? 0 : Stopwatch.GetTimestamp() - oldestTimestamp;
        TimeSpan oldestAge = elapsedTicks <= 0
            ? TimeSpan.Zero
            : TimeSpan.FromSeconds((double)elapsedTicks / Stopwatch.Frequency);
        double fragmentation = reserved == 0 ? 0 : Math.Clamp((double)(reserved - logicalBytes) / reserved, 0, 1);

        return new StorageMetrics(
            logicalBytes,
            live,
            reserved,
            Volatile.Read(ref _committedBytes),
            retired,
            Volatile.Read(ref _highWaterBytes),
            Volatile.Read(ref _allocationCount),
            Volatile.Read(ref _freeCount),
            Volatile.Read(ref _allocationFailures),
            Volatile.Read(ref _activeReaders),
            Volatile.Read(ref _retiredPages),
            oldestAge,
            fragmentation,
            Volatile.Read(ref _generationMismatches),
            Volatile.Read(ref _boundsRejections));
    }

    private void UpdateHighWater(long value)
    {
        long observed = Volatile.Read(ref _highWaterBytes);
        while (value > observed)
        {
            long prior = Interlocked.CompareExchange(ref _highWaterBytes, value, observed);
            if (prior == observed)
            {
                return;
            }

            observed = prior;
        }
    }
}
