using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;
using BenchmarkDotNet.Running;

switch (args)
{
    case ["--verify"]:
        foreach (int count in new[] { 4_096, 2_097_152 })
        {
            new LayoutBenchmarks { Length = count }.SetUp();
            new FieldOrderBenchmarks { Length = count }.Verify();
        }
        FieldOrderBenchmarks.PrintSizes();

        int genericLanes = Vector<uint>.Count;
        int avxLanes = Vector256<uint>.Count;
        int[] lengths = [0, 1, genericLanes - 1, genericLanes, genericLanes + 1,
            avxLanes - 1, avxLanes, avxLanes + 1, 16_384, 16_387];
        var values = SimdChecksums.CreateInput(16_388);
        foreach (int length in lengths.Distinct())
        {
            SimdChecksums.Verify(values.AsSpan(0, length));
            SimdChecksums.Verify(values.AsSpan(1, length));
        }

        Console.WriteLine($"Architecture: {RuntimeInformation.ProcessArchitecture}; " +
            $"Vector accelerated: {Vector.IsHardwareAccelerated}; UInt32 lanes: {genericLanes}; " +
            $"AVX2: {Avx2.IsSupported}; AdvSimd: {AdvSimd.IsSupported}; selected: {SimdChecksums.SelectedPath}.");
        Console.WriteLine($"Layout: row stride {Unsafe.SizeOf<Chapter11Sample>()} bytes; hot value {sizeof(uint)} bytes; " +
            $"portable vector {genericLanes * sizeof(uint) * 8} bits; AVX2 vector {avxLanes * sizeof(uint) * 8} bits.");
        Console.WriteLine("All layout fields and SIMD checksums verified, including empty, tail and offset slices.");
        return 0;
    case ["--hold", "rows"]:
        LayoutProbe.Hold(split: false);
        return 0;
    case ["--hold", "columns"]:
        LayoutProbe.Hold(split: true);
        return 0;
    default:
        BenchmarkSwitcher.FromAssembly(typeof(LayoutBenchmarks).Assembly).Run(args);
        return 0;
}

internal static class LayoutProbe
{
    private const int Count = 65_536;
    private static object? retained;

    internal static void Hold(bool split)
    {
        ulong checksum = Load(split);
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        string mode = split ? "columns" : "rows";
        Console.WriteLine($"READY PID {Environment.ProcessId} mode {mode} records {Count} checksum {checksum}.");
        Console.ReadLine();
        GC.KeepAlive(retained);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static ulong Load(bool split)
    {
        var layouts = TelemetryLayouts.Create(Count);
        retained = split ? layouts.Columns : layouts.Rows;
        return split ? TelemetryLayouts.SumValues(layouts.Columns.Values) :
            TelemetryLayouts.SumRows(layouts.Rows);
    }
}
