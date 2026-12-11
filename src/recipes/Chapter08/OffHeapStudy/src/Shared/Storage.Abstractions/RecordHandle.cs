namespace ManagedVsOffHeap.Storage;

public readonly record struct RecordHandle(
    long PageId,
    uint Offset,
    uint Length,
    ulong Generation)
{
    public bool IsValid => PageId > 0 && Generation != 0;
}
