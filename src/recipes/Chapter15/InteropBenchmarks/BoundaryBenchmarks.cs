using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public unsafe class BoundaryBenchmarks
{
    private uint[] values = null!;
    private NativeBuffer scratch = null!;

    [Params(64, 4_096)]
    public int Length { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        values = CreateValues(Length);
        scratch = new NativeBuffer(Length);
        try
        {
            Verify();
        }
        catch
        {
            scratch.Dispose();
            throw;
        }
    }

    [GlobalCleanup]
    public void CleanUp() => scratch.Dispose();

    [Benchmark(Baseline = true)]
    public uint ManagedLoop()
    {
        uint sum = 0;
        foreach (uint value in values)
            sum = unchecked(sum + value);
        return sum;
    }

    [Benchmark]
    public uint DllImportPerItem()
    {
        uint sum = 0;
        foreach (uint value in values)
            sum = NativeMethods.AddDll(sum, value);
        return sum;
    }

    [Benchmark]
    public uint LibraryImportPerItem()
    {
        uint sum = 0;
        foreach (uint value in values)
            sum = NativeMethods.AddGenerated(sum, value);
        return sum;
    }

    [Benchmark]
    public uint DllImportBatchPinned()
    {
        fixed (uint* start = values)
            return NativeMethods.SumDll(start, (nuint)values.Length);
    }

    [Benchmark]
    public uint LibraryImportBatchPinned()
    {
        fixed (uint* start = values)
            return NativeMethods.SumGenerated(start, (nuint)values.Length);
    }

    [Benchmark]
    public uint LibraryImportBatchCopy() => scratch.CopyAndSum(values);

    internal static uint[] CreateValues(int length)
    {
        var input = new uint[length];
        for (int i = 0; i < input.Length; i++)
            input[i] = unchecked(0x9e3779b9u * (uint)(i + 1));
        return input;
    }

    private void Verify()
    {
        ulong wide = 0;
        foreach (uint value in values)
            wide += value;
        uint expected = unchecked((uint)wide);
        if (ManagedLoop() != expected || DllImportPerItem() != expected ||
            LibraryImportPerItem() != expected || DllImportBatchPinned() != expected ||
            LibraryImportBatchPinned() != expected || LibraryImportBatchCopy() != expected)
            throw new InvalidOperationException("The checksum differs from the reference.");
    }
}
