using BenchmarkDotNet.Running;

switch (args)
{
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
#if NET11_0_OR_GREATER
        BenchmarkSwitcher.FromAssembly(typeof(CompletionBenchmarks).Assembly).Run(args);
        return 0;
#else
        Console.Error.WriteLine("Run the timed default and Runtime Async cases from the two .NET 11 projects. This project supports --verify and diagnostic commands.");
        return 2;
#endif
}
