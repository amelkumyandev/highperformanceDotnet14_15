using BenchmarkDotNet.Running;

if (args is ["--verify"])
{
    await RequestBenchmarks.VerifyAsync();
    SamplingBenchmarks.Verify();
    RetentionBenchmarks.Verify();
    return;
}

if (args is ["--hold", "all" or "latest32"])
{
    RetentionBenchmarks.Hold(args[1] == "latest32");
    return;
}

if (args is ["--exercise", "rebuild" or "reuse", "spans" or "plain"])
{
    await RequestBenchmarks.ExerciseAsync(args[1] == "reuse", args[2] == "spans");
    return;
}

if (args is ["--read-trace" or "--verify-trace", var path])
{
    TraceReader.Read(path, verifyChains: args[0] == "--verify-trace");
    return;
}

BenchmarkSwitcher.FromAssembly(typeof(RequestBenchmarks).Assembly).Run(args);
