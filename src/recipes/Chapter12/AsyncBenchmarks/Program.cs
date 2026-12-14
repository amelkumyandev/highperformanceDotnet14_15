using BenchmarkDotNet.Running;

switch (args)
{
    case ["--verify-join"]:
        await JoinProbe.VerifyAsync();
        return 0;
    case ["--verify-schedulers"]:
        var scheduling = new TaskSchedulingBenchmarks();
        try { await scheduling.VerifyAsync(); }
        finally { await scheduling.CloseAsync(); }
        return 0;
    case ["--verify"]:
        await AsyncOperations.Verify();
        return 0;
    case ["--inspect"]:
        await AsyncOperations.Inspect();
        return 0;
    case ["--read-trace", var path]:
        return AsyncEvents.Read(path);
    case ["--heap", "pending"]:
        HeapProbe.Hold(complete: false);
        return 0;
    case ["--heap", "completed"]:
        HeapProbe.Hold(complete: true);
        return 0;
    case ["--pool", "block"]:
    case ["--pool", "block", "--hold"]:
        new PoolProbe().Run(blocking: true, hold: args.Length == 3);
        return 0;
    case ["--pool", "await"]:
    case ["--pool", "await", "--hold"]:
        new PoolProbe().Run(blocking: false, hold: args.Length == 3);
        return 0;
    default:
        BenchmarkSwitcher.FromAssembly(typeof(CompletionBenchmarks).Assembly).Run(args);
        return 0;
}
