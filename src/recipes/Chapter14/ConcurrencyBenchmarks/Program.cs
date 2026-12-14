using BenchmarkDotNet.Running;

switch (args)
{
    case ["--verify-primitives"]:
        var update = new ExclusiveUpdateBenchmarks();
        try { update.Verify(); }
        finally { update.Close(); }
        var readers = new SharedReadBenchmarks();
        try { readers.Verify(); }
        finally { readers.Close(); }
        new VolatilePublicationBenchmarks().Verify();
        return 0;
    case ["--verify-handoff"]:
        await PooledHandoff.VerifyAsync();
        return 0;
    case ["--verify"]:
        foreach (int workers in new[] { 1, 4 })
            new ReservationBenchmarks { Workers = workers }.SetUp();

        await ChannelWork.VerifyPolicies();
        await ChannelWork.VerifyReaderFault();
        foreach (int capacity in new[] { 32, 1024 })
            await ChannelWork.VerifyLossless(ChannelWork.Bounded<int>(capacity));
        await ChannelWork.VerifyLossless(ChannelWork.Unbounded<int>());

        Console.WriteLine("Reservations, FIFO delivery, wait, rejection, all drop policies, cancellation and faulted completion verified.");
        return 0;
    case ["--hold", "bounded"]:
        ChannelProbe.Hold(bounded: true);
        return 0;
    case ["--hold", "unbounded"]:
        ChannelProbe.Hold(bounded: false);
        return 0;
    default:
        BenchmarkSwitcher.FromAssembly(typeof(ReservationBenchmarks).Assembly).Run(args);
        return 0;
}
