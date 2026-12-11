using BenchmarkDotNet.Attributes;
using Microsoft.EntityFrameworkCore;

public sealed record PartResult(int Id, int PriceCents);

[MemoryDiagnoser]
public class CollectionBenchmarks
{
    private int[] ids = null!;
    private DbContextOptions<ChapterDb> options = null!;

    [Params(8, 40)]
    public int Count { get; set; }

    [GlobalSetup]
    public async Task SetUpAsync()
    {
        await ChapterDb.PrintEnvironmentAsync(print: false);
        ids = MakeIds(Count);
        options = ChapterDb.Options();
        Check(ids, await PaddedScalars());
        Check(ids, await JsonParameter());
        Check(ids, await InlineConstants());
    }

    [Benchmark(Baseline = true)]
    public Task<PartResult[]> PaddedScalars() =>
        ReadAsync(options, ids, ParameterTranslationMode.MultipleParameters);

    [Benchmark]
    public Task<PartResult[]> JsonParameter() =>
        ReadAsync(options, ids, ParameterTranslationMode.Parameter);

    [Benchmark]
    public Task<PartResult[]> InlineConstants() =>
        ReadAsync(options, ids, ParameterTranslationMode.Constant);

    internal static int[] MakeIds(int count, int offset = 0) =>
        Enumerable.Range(1, count).Select(i => i * 173 + offset).ToArray();

    internal static async Task<PartResult[]> ReadAsync(DbContextOptions<ChapterDb> options, int[] ids,
        ParameterTranslationMode mode)
    {
        await using var db = new ChapterDb(options);
        IQueryable<Part> parts = db.Parts.AsNoTracking();
        IQueryable<Part> matches = mode switch
        {
            ParameterTranslationMode.MultipleParameters => parts.Where(p => EF.MultipleParameters(ids).Contains(p.Id)),
            ParameterTranslationMode.Parameter => parts.Where(p => EF.Parameter(ids).Contains(p.Id)),
            ParameterTranslationMode.Constant => parts.Where(p => EF.Constant(ids).Contains(p.Id)),
            _ => throw new ArgumentOutOfRangeException(nameof(mode))
        };
        return await matches
            .OrderBy(p => p.Id).Select(p => new PartResult(p.Id, p.PriceCents)).ToArrayAsync();
    }

    internal static void Check(int[] ids, PartResult[] actual)
    {
        var expected = ids.Select(id => new PartResult(id, 31 + id * 9 % 7500));
        if (!actual.SequenceEqual(expected))
            throw new InvalidOperationException("Membership query returned different ordered parts.");
    }
}
