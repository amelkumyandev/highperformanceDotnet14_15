using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class LayoutBenchmarks
{
    private Chapter11Sample[] rows = null!;
    private SampleColumns columns = null!;

    [Params(4_096, 2_097_152)]
    public int Length { get; set; }

    [GlobalSetup]
    public void SetUp() => (rows, columns) = TelemetryLayouts.Create(Length);

    [Benchmark(Baseline = true)]
    public ulong ArrayOfStructs() => TelemetryLayouts.SumRows(rows);

    [Benchmark]
    public ulong StructOfArrays() => TelemetryLayouts.SumValues(columns.Values);
}

[MemoryDiagnoser]
public class SimdBenchmarks
{
    private uint[] input = null!;

    [Params(16_384, 16_387)]
    public int Length { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        input = SimdChecksums.CreateInput(Length);
        SimdChecksums.Verify(input);
    }

    [Benchmark(Baseline = true)]
    public uint Scalar() => SimdChecksums.SumScalar(input);

    [Benchmark]
    public uint PortableVector() => SimdChecksums.SumVector(input);

    [Benchmark]
    public uint Dispatched() => SimdChecksums.SumBest(input);
}
