using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Exporters.Json;
using BenchmarkDotNet.Running;

ManualConfig config = ManualConfig
    .Create(DefaultConfig.Instance)
    .WithArtifactsPath(Path.GetFullPath("artifacts/benchmarks"))
    // DefaultConfig already provides the standard CSV, HTML, and GitHub Markdown
    // exporters. Register only the additional full-fidelity JSON exporter so each
    // format is emitted exactly once.
    .AddExporter(JsonExporter.Full);

BenchmarkSwitcher.FromAssembly(typeof(ManagedVsOffHeap.Benchmarks.BinaryTtlCacheBenchmarks).Assembly)
    .Run(args, config);
