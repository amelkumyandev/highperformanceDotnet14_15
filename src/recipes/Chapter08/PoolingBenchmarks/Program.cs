using System.Buffers;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

if (args is ["--hold", "owned"])
    RetentionProbe.Run(usePool: false);
else if (args is ["--hold", "pooled"])
    RetentionProbe.Run(usePool: true);
else if (args is ["--verify"])
{
    foreach (int length in new[] { 1_024, 65_536 })
        new PoolingBenchmarks { Length = length }.CheckResults();
    Console.WriteLine("Pool results match at both buffer sizes.");
    new LargeBufferBenchmarks().Verify();
    Console.WriteLine("Large shared rental matches the owned buffer.");
}
else
    BenchmarkSwitcher.FromAssembly(typeof(PoolingBenchmarks).Assembly).Run(args);

[MemoryDiagnoser]
public class PoolingBenchmarks
{
    private readonly ArrayPool<Chapter08Cell> pool = ArrayPool<Chapter08Cell>.Create(65_536, 4);

    [Params(1_024, 65_536)]
    public int Length { get; set; }

    [GlobalSetup]
    public void CheckResults()
    {
        int expected = Length + 84;
        if (Owned() != expected || Pooled() != expected || PooledCleared() != expected)
            throw new InvalidOperationException("The buffer variants produced different checksums.");
    }

    [Benchmark(Baseline = true)]
    public int Owned() => BufferWork.Write(new Chapter08Cell[Length]);

    [Benchmark]
    public int Pooled() => RentAndWrite(clear: false);

    [Benchmark]
    public int PooledCleared() => RentAndWrite(clear: true);

    private int RentAndWrite(bool clear)
    {
        Chapter08Cell[] buffer = pool.Rent(Length);
        try
        {
            return BufferWork.Write(buffer.AsSpan(0, Length));
        }
        finally
        {
            pool.Return(buffer, clearArray: clear);
        }
    }
}

internal readonly record struct Chapter08Cell(byte Value);

internal static class BufferWork
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int Write(Span<Chapter08Cell> used)
    {
        used.Fill(new Chapter08Cell(42));
        return used[0].Value + used[^1].Value + used.Length;
    }
}

internal static class RetentionProbe
{
    private const int LeaseCount = 4;
    private const int Length = 65_536;
    private static ArrayPool<Chapter08Cell>? retainedPool;

    public static void Run(bool usePool)
    {
        int checksum = UseBuffers(usePool);
        if (checksum != LeaseCount * (Length + 84))
            throw new InvalidOperationException("The retention fixture checksum differed.");

        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        Console.WriteLine($"READY PID {Environment.ProcessId}; mode {(usePool ? "pooled" : "owned")}; checksum {checksum}.");
        Console.ReadLine();
        GC.KeepAlive(retainedPool);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int UseBuffers(bool usePool)
    {
        retainedPool = usePool ? ArrayPool<Chapter08Cell>.Create(Length, LeaseCount) : null;
        var leases = new Chapter08Cell[LeaseCount][];
        int rented = 0;
        int checksum = 0;

        try
        {
            while (rented < leases.Length)
            {
                Chapter08Cell[] buffer = retainedPool?.Rent(Length) ?? new Chapter08Cell[Length];
                leases[rented++] = buffer;
                checksum += BufferWork.Write(buffer.AsSpan(0, Length));
            }
            return checksum;
        }
        finally
        {
            if (retainedPool is not null)
            {
                for (int i = 0; i < rented; i++)
                    retainedPool.Return(leases[i], clearArray: true);
            }
        }
    }
}
