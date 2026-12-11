using BenchmarkDotNet.Running;

switch (args)
{
    case ["--verify"]:
        await CacheBenchmarks.VerifyAsync();
        await RetryBenchmarks.VerifyAsync();
        await BrokerBenchmarks.VerifyAsync();
        return 0;
    case ["--verify-http"]:
        await CacheBenchmarks.VerifyAsync();
        await RetryBenchmarks.VerifyAsync();
        return 0;
    case ["--verify-broker"]:
        await BrokerBenchmarks.VerifyAsync();
        return 0;
    case ["--hold", "1"]:
        await DeliveryProbe.HoldAsync(1);
        return 0;
    case ["--hold", "32"]:
        await DeliveryProbe.HoldAsync(32);
        return 0;
    default:
        BenchmarkSwitcher.FromAssembly(typeof(CacheBenchmarks).Assembly).Run(args);
        return 0;
}
