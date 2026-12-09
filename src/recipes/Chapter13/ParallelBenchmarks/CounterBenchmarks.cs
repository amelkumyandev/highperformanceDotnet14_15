using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class CounterBenchmarks
{
    private CounterTeam team = null!;

    [GlobalSetup]
    public void SetUp()
    {
        team = new CounterTeam();
        team.Verify(team.Packed);
        team.Verify(team.Spaced);
    }

    [GlobalCleanup]
    public void TearDown() => team.Dispose();

    [Benchmark(Baseline = true)]
    public long PackedUpdates() => team.Update(team.Packed);

    [Benchmark]
    public long SpacedUpdates() => team.Update(team.Spaced);
}

internal sealed class CounterBlock
{
    internal readonly long[] Slots = GC.AllocateArray<long>(64, pinned: true);
    internal readonly int Origin;
    internal readonly int Stride;
    internal readonly nuint DataAddress;

    internal unsafe CounterBlock(int stride)
    {
        Stride = stride;
        fixed (long* start = Slots)
            DataAddress = (nuint)start;

        // Both layouts use a 128-byte boundary inside an equally sized array.
        Origin = (int)(((128 - (DataAddress & 127)) & 127) / sizeof(long));
    }

    internal int Slot(int worker) => Origin + worker * Stride;

    internal nuint Address(int worker) => DataAddress + (nuint)Slot(worker) * sizeof(long);
}

internal sealed class CounterTeam : IDisposable
{
    internal const int WorkerCount = 4;
    internal const int Updates = 150_000;

    private readonly Thread[] workers = new Thread[WorkerCount];
    private readonly Barrier phase = new(WorkerCount + 1);
    private CounterBlock? active;

    internal CounterBlock Packed { get; } = new(stride: 1);
    internal CounterBlock Spaced { get; } = new(stride: 16);

    internal CounterTeam()
    {
        for (int worker = 0; worker < workers.Length; worker++)
        {
            int index = worker;
            var thread = new Thread(() => Run(index)) { IsBackground = true, Name = $"Counter-{index}" };
            workers[worker] = thread;
            thread.Start();
        }
    }

    internal long Update(CounterBlock block)
    {
        for (int worker = 0; worker < WorkerCount; worker++)
            block.Slots[block.Slot(worker)] = 0;

        active = block;
        phase.SignalAndWait();
        phase.SignalAndWait();

        long sum = 0;
        for (int worker = 0; worker < WorkerCount; worker++)
            sum += block.Slots[block.Slot(worker)];
        return sum;
    }

    internal void Verify(CounterBlock block)
    {
        if (Update(block) != WorkerCount * Updates)
            throw new InvalidOperationException("The counter checksum differed.");
        for (int worker = 0; worker < WorkerCount; worker++)
        {
            if (block.Slots[block.Slot(worker)] != Updates)
                throw new InvalidOperationException("A worker counter differed.");
        }
    }

    private void Run(int worker)
    {
        while (true)
        {
            phase.SignalAndWait();
            CounterBlock? block = active;
            if (block is null)
                return;
            ref long counter = ref block.Slots[block.Slot(worker)];
            for (int i = 0; i < Updates; i++)
                Volatile.Write(ref counter, Volatile.Read(ref counter) + 1);
            phase.SignalAndWait();
        }
    }

    public void Dispose()
    {
        active = null;
        phase.SignalAndWait();
        foreach (Thread worker in workers)
            worker.Join();
        phase.Dispose();
    }
}

internal static class CounterProbe
{
    private static CounterBlock? retained;

    internal static void Hold(int stride)
    {
        retained = Observe(stride);
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        Console.WriteLine($"READY PID {Environment.ProcessId} stride {retained.Stride} origin {retained.Origin} data 0x{retained.DataAddress:X} length {retained.Slots.Length}.");
        for (int worker = 0; worker < CounterTeam.WorkerCount; worker++)
        {
            nuint address = retained.Address(worker);
            Console.WriteLine($"Worker {worker}: slot {retained.Slot(worker)} address 0x{address:X} value {retained.Slots[retained.Slot(worker)]}.");
        }
        Console.ReadLine();
        GC.KeepAlive(retained);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static CounterBlock Observe(int stride)
    {
        using var team = new CounterTeam();
        CounterBlock block = stride == 1 ? team.Packed : team.Spaced;
        team.Verify(block);
        return block;
    }
}
