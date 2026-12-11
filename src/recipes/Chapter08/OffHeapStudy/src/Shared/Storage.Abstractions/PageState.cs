namespace ManagedVsOffHeap.Storage;

public enum PageState
{
    Free = 0,
    Active = 1,
    Retiring = 2,
    Reclaimable = 3,
    Disposed = 4,
}
