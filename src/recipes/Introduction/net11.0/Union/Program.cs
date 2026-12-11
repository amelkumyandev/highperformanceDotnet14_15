FetchResult result = new CacheHit(42);
Console.WriteLine(result switch
{
    CacheHit hit => hit.Value,
    CacheMiss => -1
});

sealed record CacheHit(int Value);
sealed record CacheMiss;
union FetchResult(CacheHit, CacheMiss);
