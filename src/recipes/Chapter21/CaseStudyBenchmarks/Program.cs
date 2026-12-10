using BenchmarkDotNet.Running;

if (args is ["--verify"])
{
    CodecBenchmarks.Verify();
    SearchBenchmarks.Verify();
    await TransportBenchmarks.VerifyAsync();
    await FeedBenchmarks.VerifyAsync();
    return;
}

if (args is ["--hold", "json" or "protobuf"])
{
    CodecBenchmarks.Hold(args[1] == "json");
    return;
}

if (args is ["--feed-sample"])
{
    await FeedBenchmarks.VerifyAsync(waves: 20);
    return;
}

if (args is ["--flow", var path])
{
    await FlowProbe.RunAsync(path);
    return;
}

BenchmarkSwitcher.FromAssembly(typeof(CodecBenchmarks).Assembly).Run(args);
