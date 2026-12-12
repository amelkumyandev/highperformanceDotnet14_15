FetchResult result = new CacheHit(42);
Console.WriteLine(Describe(result));
Console.WriteLine(Describe(default));

static string Describe(FetchResult result) => result switch
{
    CacheHit hit => $"hit {hit.Value}",
    CacheMiss => "miss",
    null => "uninitialized"
};

sealed record CacheHit(int Value);
sealed record CacheMiss;
union FetchResult(CacheHit, CacheMiss);
