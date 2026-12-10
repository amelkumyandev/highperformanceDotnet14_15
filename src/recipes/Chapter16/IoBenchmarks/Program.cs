using BenchmarkDotNet.Running;

switch (args)
{
    case ["--verify"]:
        await PipelineBenchmarks.VerifyAsync();
        await ConnectionBenchmarks.VerifyAsync();
        CompressionBenchmarks.Verify();
        return 0;
    case ["--hold", "borrow"]:
        await PipelineProbe.HoldAsync(flatten: false);
        return 0;
    case ["--hold", "flatten"]:
        await PipelineProbe.HoldAsync(flatten: true);
        return 0;
    default:
        BenchmarkSwitcher.FromAssembly(typeof(PipelineBenchmarks).Assembly).Run(args);
        return 0;
}
