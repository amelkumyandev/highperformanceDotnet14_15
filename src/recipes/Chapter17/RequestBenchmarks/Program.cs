using BenchmarkDotNet.Running;

switch (args)
{
    case ["--verify"]:
        await BurstBenchmarks.VerifyAsync();
        await ProtocolBenchmarks.VerifyAsync();
        return 0;
    case ["--verify-burst"]:
        await BurstBenchmarks.VerifyAsync();
        return 0;
    case ["--verify-protocols"]:
        await ProtocolBenchmarks.VerifyAsync();
        return 0;
    case ["--check-quic"]:
        return System.Net.Quic.QuicConnection.IsSupported && System.Net.Quic.QuicListener.IsSupported ? 0 : 3;
    case ["--hold", "8"]:
        await BurstProbe.HoldAsync(BurstBenchmarks.BaselineBudget);
        return 0;
    case ["--hold", "2"]:
        await BurstProbe.HoldAsync(BurstBenchmarks.TunedBudget);
        return 0;
    case ["--recovery", "8"]:
        await BurstProbe.RecoveryAsync(BurstBenchmarks.BaselineBudget);
        return 0;
    case ["--recovery", "2"]:
        await BurstProbe.RecoveryAsync(BurstBenchmarks.TunedBudget);
        return 0;
    default:
        BenchmarkSwitcher.FromAssembly(typeof(BurstBenchmarks).Assembly).Run(args);
        return 0;
}
