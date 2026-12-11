using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

if (args is ["--verify"])
{
    new InliningBenchmarks().Verify();
    Console.WriteLine("All three inlining cases produced the same checksum.");
}
else
{
    BenchmarkSwitcher.FromAssembly(typeof(InliningBenchmarks).Assembly).Run(args);
}

[MemoryDiagnoser]
public class InliningBenchmarks
{
    private const int Count = 1_000_000;

    [GlobalSetup]
    public void Verify()
    {
        uint expected = 17;
        for (int i = 0; i < Count; i++)
            expected = unchecked(expected * 33u + (uint)i) ^ ((uint)i >> 3);
        if (NoInlineLoop() != expected || DefaultLoop() != expected || AggressiveLoop() != expected)
            throw new InvalidOperationException("The loop checksums differ.");
    }

    [Benchmark(Baseline = true)]
    public uint NoInlineLoop()
    {
        uint checksum = 17;
        for (int i = 0; i < Count; i++)
            checksum = NoInline(checksum, (uint)i);
        return checksum;
    }

    [Benchmark]
    public uint DefaultLoop()
    {
        uint checksum = 17;
        for (int i = 0; i < Count; i++)
            checksum = Default(checksum, (uint)i);
        return checksum;
    }

    [Benchmark]
    public uint AggressiveLoop()
    {
        uint checksum = 17;
        for (int i = 0; i < Count; i++)
            checksum = Aggressive(checksum, (uint)i);
        return checksum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static uint NoInline(uint total, uint value) =>
        unchecked(total * 33u + value) ^ (value >> 3);

    private static uint Default(uint total, uint value) =>
        unchecked(total * 33u + value) ^ (value >> 3);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static uint Aggressive(uint total, uint value) =>
        unchecked(total * 33u + value) ^ (value >> 3);
}
