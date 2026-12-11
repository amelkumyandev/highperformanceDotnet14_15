namespace ManagedVsOffHeap.Storage;

public static class StorageValidation
{
    public static bool IsRangeValid(uint offset, uint length, nuint capacity)
    {
        ulong end = (ulong)offset + length;
        return end <= capacity;
    }

    public static bool IsRecordRangeValid(
        uint offset,
        uint length,
        nuint capacity,
        uint recordSize)
    {
        return recordSize != 0 &&
            length == recordSize &&
            offset % recordSize == 0 &&
            IsRangeValid(offset, length, capacity);
    }

    public static ulong NextGeneration(ulong current)
    {
        if (current == ulong.MaxValue)
        {
            throw new InvalidOperationException("Generation rollover requires permanent page retirement.");
        }

        ulong next = current + 1;
        return next == 0 ? throw new InvalidOperationException("Generation zero is invalid.") : next;
    }
}
