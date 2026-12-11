using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class IoBenchmarks
{
    private BatchWork work = null!;

    [GlobalSetup]
    public async Task SetUp() => work = await BatchWork.StartAsync();

    [GlobalCleanup]
    public async Task CleanUp() => await work.DisposeAsync();

    [Benchmark(Baseline = true)]
    public Task<ItemResult[]> SequentialIo() => work.Sequential(compress: false);

    [Benchmark]
    public Task<ItemResult[]> Bounded4() => work.Bound(4, compress: false);

    [Benchmark]
    public Task<ItemResult[]> Bounded8() => work.Bound(8, compress: false);

    [Benchmark]
    public Task<ItemResult[]> Bounded16() => work.Bound(16, compress: false);

    [Benchmark]
    public Task<ItemResult[]> Eager96() => work.Eager();
}

[MemoryDiagnoser]
public class MixedBenchmarks
{
    private BatchWork work = null!;

    [GlobalSetup]
    public async Task SetUp() => work = await BatchWork.StartAsync();

    [GlobalCleanup]
    public async Task CleanUp() => await work.DisposeAsync();

    [Benchmark(Baseline = true)]
    public Task<ItemResult[]> SequentialMixed() => work.Sequential(compress: true);

    [Benchmark]
    public Task<ItemResult[]> Fused8() => work.Bound(8, compress: true);

    [Benchmark]
    public Task<ItemResult[]> Staged8Io1Cpu() => work.Staged(8, 1);

    [Benchmark]
    public Task<ItemResult[]> Staged8Io4Cpu() => work.Staged(8, 4);
}
