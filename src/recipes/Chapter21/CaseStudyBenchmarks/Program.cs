using BenchmarkDotNet.Running;

if (args is ["--verify"])
{
    CodecBenchmarks.Verify();
    SearchBenchmarks.Verify();
    await TransportBenchmarks.VerifyAsync();
    await FeedBenchmarks.VerifyAsync();
    await FeedBenchmarks.VerifyCleanupAsync();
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

if (args is ["--flow" or "--verify-flow-cancellation", var path])
{
    await FlowProbe.RunAsync(path, cancelAfterFirstConfirm: args[0] == "--verify-flow-cancellation");
    return;
}

BenchmarkSwitcher.FromAssembly(typeof(CodecBenchmarks).Assembly).Run(args);
