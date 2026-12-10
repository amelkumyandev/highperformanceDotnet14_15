internal sealed class BurstBufferPool(int budget)
{
    internal const int BufferBytes = 128 * 1024;
    private readonly object gate = new();
    private readonly byte[]?[] available = new byte[budget][];
    private int count;
    private long allocated;
    private long discarded;

    internal byte[] Rent()
    {
        lock (gate)
        {
            if (count != 0)
            {
                int slot = --count;
                byte[] buffer = available[slot]!;
                available[slot] = null;
                return buffer;
            }
            allocated++;
        }
        return new byte[BufferBytes];
    }

    internal void Return(byte[] buffer)
    {
        lock (gate)
        {
            if (count == available.Length)
                discarded++;
            else
                available[count++] = buffer;
        }
    }

    internal (int Retained, long Allocated, long Discarded) Snapshot()
    {
        lock (gate)
            return (count, allocated, discarded);
    }
}
