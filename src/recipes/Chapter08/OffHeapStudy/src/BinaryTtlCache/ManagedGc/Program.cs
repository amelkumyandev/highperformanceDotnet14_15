using ManagedVsOffHeap.BinaryTtlCache;
using ManagedVsOffHeap.BinaryTtlCache.Managed;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
BinaryCacheOptions options = CacheHostConfiguration.Read(builder.Configuration);
builder.Services.AddSingleton(options);
builder.Services.AddSingleton<IBinaryTtlCache>(static services =>
    new ManagedBinaryTtlCache(services.GetRequiredService<BinaryCacheOptions>()));

WebApplication app = builder.Build();
CacheHostEndpoints.Map(app, "managed-gc", usesNativeMemory: false);
app.Lifetime.ApplicationStopping.Register(() =>
    app.Services.GetRequiredService<IBinaryTtlCache>().Dispose());
await app.RunAsync();

internal static class CacheHostConfiguration
{
    internal static BinaryCacheOptions Read(IConfiguration configuration)
    {
        BinaryCacheOptions options = new()
        {
            ByteBudget = configuration.GetValue("Cache:ByteBudget", 256L * 1024 * 1024),
            PageBytes = configuration.GetValue("Cache:PageBytes", 2 * 1024 * 1024),
            ZeroOnRelease = configuration.GetValue("Cache:ZeroOnRelease", false),
            DisposalTimeout = TimeSpan.FromSeconds(
                configuration.GetValue("Cache:DisposalTimeoutSeconds", 30)),
        };
        options.Validate();
        return options;
    }
}

internal static class CacheHostEndpoints
{
    internal static void Map(WebApplication app, string mode, bool usesNativeMemory)
    {
        app.MapPut("/cache/{key}", PutAsync).DisableAntiforgery();
        app.MapGet("/cache/{key}", Get);
        app.MapDelete("/cache/{key}", Delete);
        app.MapPost("/cache/remove-expired", RemoveExpired);
        app.MapPost("/cache/evict", Evict);
        app.MapGet("/metrics/storage", Metrics);
        app.MapGet("/health", () => Results.Ok(new
        {
            Status = "healthy",
            Mode = mode,
            UsesNativeMemory = usesNativeMemory,
        }));
    }

    private static async Task<IResult> PutAsync(
        ulong key,
        double ttlSeconds,
        HttpRequest request,
        IBinaryTtlCache cache,
        CancellationToken cancellationToken)
    {
        if (!double.IsFinite(ttlSeconds) || ttlSeconds <= 0 ||
            request.ContentLength > CacheSizeClasses.MaximumValueBytes)
        {
            return Results.BadRequest();
        }

        using MemoryStream staging = request.ContentLength is > 0 and <= CacheSizeClasses.MaximumValueBytes
            ? new MemoryStream(checked((int)request.ContentLength.Value))
            : new MemoryStream();
        await request.Body.CopyToAsync(staging, cancellationToken);
        if (staging.Length > CacheSizeClasses.MaximumValueBytes)
        {
            return Results.BadRequest();
        }

        bool stored = cache.Put(
            key,
            staging.GetBuffer().AsSpan(0, checked((int)staging.Length)),
            TimeSpan.FromSeconds(ttlSeconds));
        return stored ? Results.Accepted() : Results.BadRequest();
    }

    private static IResult Get(ulong key, IBinaryTtlCache cache)
    {
        byte[]? copy = null;
        bool found = cache.TryRead(key, 0, (value, _) => copy = value.ToArray());
        return found ? Results.Bytes(copy!, "application/octet-stream") : Results.NotFound();
    }

    private static IResult Delete(ulong key, IBinaryTtlCache cache) =>
        cache.Remove(key) ? Results.NoContent() : Results.NotFound();

    private static IResult RemoveExpired(IBinaryTtlCache cache) =>
        Results.Ok(new { Removed = cache.RemoveExpired() });

    private static IResult Evict(long targetBytes, IBinaryTtlCache cache) =>
        Results.Ok(new { Removed = cache.EvictToByteBudget(targetBytes) });

    private static BinaryCacheMetrics Metrics(IBinaryTtlCache cache) => cache.GetMetrics();
}
