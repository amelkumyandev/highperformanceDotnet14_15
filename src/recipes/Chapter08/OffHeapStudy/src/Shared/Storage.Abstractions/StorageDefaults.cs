namespace ManagedVsOffHeap.Storage;

public static class StorageDefaults
{
    public const int LogicalPageBytes = 2 * 1024 * 1024;
    public const int CachePageBytes = LogicalPageBytes;
    public const int NativeAlignment = 0;
    public const ulong InitialGeneration = 1;
    public static readonly TimeSpan DisposalTimeout = TimeSpan.FromSeconds(30);
}
