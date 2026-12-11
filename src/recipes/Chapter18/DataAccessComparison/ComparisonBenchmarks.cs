using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using static ReadPaths;

[MemoryDiagnoser]
public class PointReadBenchmarks
{
    [Benchmark(Baseline = true)]
    public Task<long> AdoNet() => Checksum(AdoBuffered(PointSql, PointId));

    [Benchmark]
    public Task<long> Dapper() => Checksum(DapperBuffered(PointSql, PointId));

    [Benchmark]
    public Task<long> EfCore() => Checksum(EfBuffered(PointSql, PointId));
}

[MemoryDiagnoser]
public class AggregateReadBenchmarks
{
    [Params(32, 512)]
    public int Rows { get; set; }

    [Benchmark(Baseline = true)]
    public Task<long> AdoNet() => Checksum(AdoBuffered(SummarySql, Rows));

    [Benchmark]
    public Task<long> Dapper() => Checksum(DapperBuffered(SummarySql, Rows));

    [Benchmark]
    public Task<long> EfCore() => Checksum(EfBuffered(SummarySql, Rows));
}

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class LineReadBenchmarks
{
    [Params(StreamPage, AllLines)]
    public int Rows { get; set; }

    [Benchmark(Baseline = true), BenchmarkCategory("Buffered")]
    public Task<long> AdoBuffered() => Checksum(ReadPaths.AdoBuffered(LineSql, Rows));

    [Benchmark, BenchmarkCategory("Buffered")]
    public Task<long> DapperBuffered() => Checksum(ReadPaths.DapperBuffered(LineSql, Rows));

    [Benchmark, BenchmarkCategory("Buffered")]
    public Task<long> EfBuffered() => Checksum(ReadPaths.EfBuffered(LineSql, Rows));

    [Benchmark(Baseline = true), BenchmarkCategory("Streamed")]
    public Task<long> AdoStreamed() => Checksum(AdoStream(LineSql, Rows));

    [Benchmark, BenchmarkCategory("Streamed")]
    public Task<long> DapperStreamed() => Checksum(DapperStream(LineSql, Rows));

    [Benchmark, BenchmarkCategory("Streamed")]
    public Task<long> EfStreamed() => Checksum(EfStream(LineSql, Rows));
}

[MemoryDiagnoser]
public class CommitBenchmarks
{
    private readonly Guid run = Guid.NewGuid();
    private int batch;

    [Params(16, 128)]
    public int Rows { get; set; }

    [IterationCleanup]
    public void CleanIteration() => WritePaths.Delete(run);

    [Benchmark(Baseline = true)]
    public Task<int> AdoNet() => WritePaths.AdoNet(run, ++batch, Rows, commit: true);

    [Benchmark]
    public Task<int> Dapper() => WritePaths.Dapper(run, ++batch, Rows, commit: true);

    [Benchmark]
    public Task<int> EfCore() => WritePaths.EfCore(run, ++batch, Rows, commit: true);
}
