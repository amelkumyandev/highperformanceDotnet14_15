using BenchmarkDotNet.Running;

switch (args)
{
    case ["--verify"]:
        await ChapterDb.PrintEnvironmentAsync();
        foreach (int count in new[] { 8, 40 })
        {
            await new CollectionBenchmarks { Count = count }.SetUpAsync();
            Console.WriteLine($"MEMBERSHIP list={count} verified three ordered projections.");
        }
        await new ProjectionBenchmarks().SetUpAsync();
        Console.WriteLine($"PROJECTION verified {ProjectionBenchmarks.EndId} ordered summaries.");
        await WriteBenchmarks.VerifyAsync();
        return 0;
    case ["--plans", string directory]:
        await SqlPlanProbe.RunAsync(directory);
        return 0;
    case ["--sparse"]:
        await SparseLoadingBenchmarks.ObserveAsync();
        return 0;
    case ["--loading"]:
        await RelatedLoadingBenchmarks.ObserveAsync();
        return 0;
    case ["--hold", "buffered"]:
        await ReadLifetimeProbe.HoldAsync(buffered: true);
        return 0;
    case ["--hold", "streamed"]:
        await ReadLifetimeProbe.HoldAsync(buffered: false);
        return 0;
    default:
        BenchmarkSwitcher.FromAssembly(typeof(CollectionBenchmarks).Assembly).Run(args);
        return 0;
}
