using System.Diagnostics;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;

[MemoryDiagnoser]
public class CacheBenchmarks
{
    private ExpiryFixture fixture = null!;

    [GlobalSetup]
    public async Task SetUpAsync() => fixture = await ExpiryFixture.OpenAsync();

    [IterationSetup]
    public void WaitForExpiry() => fixture.ExpireEntry();

    [GlobalCleanup]
    public async Task CleanUpAsync() => await fixture.DisposeAsync();

    [Benchmark(Baseline = true)]
    public Task<int> IndependentRefresh() => fixture.RunAsync(coalesce: false);

    [Benchmark]
    public Task<int> CoalescedRefresh() => fixture.RunAsync(coalesce: true);

    internal static async Task VerifyAsync()
    {
        await using var host = await ExpiryFixture.OpenAsync();
        foreach (bool coalesce in new[] { false, true })
        {
            host.ExpireEntry();
            int calls = await host.RunAsync(coalesce, verify: true);
            Console.WriteLine($"CACHE coalesce={coalesce} callers={ExpiryFixture.Callers} fills={calls} payload={ExpiryFixture.PayloadBytes} warm-hit=True");
        }
    }
}

internal sealed class ExpiryFixture : IAsyncDisposable
{
    internal const int Callers = 8;
    internal const int PayloadBytes = 8192;
    private const string Key = "catalog";
    private static readonly byte[] Payload = CreatePayload();
    private readonly MemoryCache cache = new(new MemoryCacheOptions());
    private readonly SemaphoreSlim refresh = new(1);
    private WebApplication app = null!;
    private HttpClient origin = null!;
    private int originCalls;

    internal static async Task<ExpiryFixture> OpenAsync()
    {
        var fixture = new ExpiryFixture();
        fixture.app = await LocalHttp.StartAsync(app => app.MapGet("/catalog", fixture.ServeAsync));
        fixture.origin = LocalHttp.Client(fixture.app, Callers);
        return fixture;
    }

    internal void ExpireEntry()
    {
        cache.Set(Key, Payload, TimeSpan.FromMilliseconds(5));
        long start = Stopwatch.GetTimestamp();
        while (cache.TryGetValue(Key, out _))
        {
            if (Stopwatch.GetElapsedTime(start) > TimeSpan.FromSeconds(2))
                throw new InvalidOperationException("Cache entry did not expire.");
            Thread.Sleep(1);
        }
    }

    internal async Task<int> RunAsync(bool coalesce, bool verify = false)
    {
        int before = Volatile.Read(ref originCalls);
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var misses = new MissGate();
        var calls = new Task<byte[]>[Callers];
        for (int i = 0; i < calls.Length; i++)
            calls[i] = ReadAsync(coalesce, misses, deadline.Token);
        byte[][] replies = await Task.WhenAll(calls);
        int fills = Volatile.Read(ref originCalls) - before;
        if (fills != (coalesce ? 1 : Callers) || !cache.TryGetValue<byte[]>(Key, out var warm))
            throw new InvalidOperationException("Unexpected number of refreshes or no warm value.");
        if (verify && (!warm.AsSpan().SequenceEqual(Payload) ||
                       replies.Any(bytes => !bytes.AsSpan().SequenceEqual(Payload))))
            throw new InvalidOperationException("A caller saw a different value.");
        return fills;
    }

    private async Task<byte[]> ReadAsync(bool coalesce, MissGate misses, CancellationToken cancellationToken)
    {
        if (cache.TryGetValue<byte[]>(Key, out var cached) && cached is not null)
            return cached;
        await misses.ArriveAsync(cancellationToken);
        if (!coalesce)
            return await RefreshAsync(cancellationToken);

        await refresh.WaitAsync(cancellationToken);
        try
        {
            if (cache.TryGetValue<byte[]>(Key, out cached) && cached is not null)
                return cached;
            return await RefreshAsync(cancellationToken);
        }
        finally
        {
            refresh.Release();
        }
    }

    private async Task<byte[]> RefreshAsync(CancellationToken cancellationToken)
    {
        byte[] bytes = await origin.GetByteArrayAsync("/catalog", cancellationToken);
        cache.Set(Key, bytes, TimeSpan.FromMinutes(1));
        return bytes;
    }

    private async Task ServeAsync(HttpContext context)
    {
        Interlocked.Increment(ref originCalls);
        await Task.Delay(TimeSpan.FromMilliseconds(5), context.RequestAborted);
        context.Response.ContentLength = Payload.Length;
        await context.Response.Body.WriteAsync(Payload, context.RequestAborted);
    }

    private static byte[] CreatePayload()
    {
        var data = new byte[PayloadBytes];
        new Random(1919).NextBytes(data);
        return data;
    }

    public async ValueTask DisposeAsync()
    {
        origin.Dispose();
        await app.DisposeAsync();
        refresh.Dispose();
        cache.Dispose();
    }

    private sealed class MissGate
    {
        private readonly TaskCompletionSource ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int arrived;

        internal Task ArriveAsync(CancellationToken cancellationToken)
        {
            if (Interlocked.Increment(ref arrived) == Callers)
                ready.SetResult();
            return ready.Task.WaitAsync(cancellationToken);
        }
    }
}
