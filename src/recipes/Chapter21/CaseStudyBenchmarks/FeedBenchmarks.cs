using System.Diagnostics;
using System.Net;
using System.Threading.Channels;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

[MemoryDiagnoser]
public class FeedBenchmarks
{
    private FeedFixture fixture = null!;

    [GlobalSetup]
    public async Task OpenAsync() => fixture = await FeedFixture.OpenAsync();

    [GlobalCleanup]
    public ValueTask CloseAsync() => fixture.DisposeAsync();

    [Benchmark(Baseline = true)]
    public Task<FeedResult> WaitForSlow() => fixture.SendAsync(BoundedChannelFullMode.Wait);

    [Benchmark]
    public Task<FeedResult> DropOldestForSlow() => fixture.SendAsync(BoundedChannelFullMode.DropOldest);

    internal static async Task VerifyAsync(int waves = 1)
    {
        await using var fixture = await FeedFixture.OpenAsync();
        foreach (var policy in new[] { BoundedChannelFullMode.Wait, BoundedChannelFullMode.DropOldest })
        {
            for (int wave = 0; wave < waves; wave++)
            {
                var outcome = await fixture.SendAsync(policy);
                Console.WriteLine(FormattableString.Invariant(
                    $"FEED mode={policy} wave={wave + 1} fast={outcome.Fast} slow={outcome.Slow} dropped={outcome.Dropped} final={outcome.LastSlow} fast-ms={outcome.FastMilliseconds:F3}"));
            }
        }
    }
}

public sealed record FeedResult(int Fast, int Slow, int Dropped, int LastSlow, double FastMilliseconds);

public sealed class CaseFeedHub : Hub
{
    public string ConnectionKey() => Context.ConnectionId;
}

internal sealed class FeedFixture(WebApplication app, HubConnection fast, HubConnection slow,
    ISingleClientProxy fastProxy, ISingleClientProxy slowProxy) : IAsyncDisposable
{
    private const int FastCapacity = 24;
    private const int SlowCapacity = 4;
    private const int SlowDelayMilliseconds = 5;
    private static readonly Reading[] Events = Reading.Create(FastCapacity);

    internal static async Task<FeedFixture> OpenAsync()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0,
            listen => listen.Protocols = HttpProtocols.Http1));
        builder.Services.AddSignalR();
        var app = builder.Build();
        app.MapHub<CaseFeedHub>("/feed", options => options.Transports = HttpTransportType.WebSockets);
        await app.StartAsync();
        var url = new Uri(new Uri(app.Urls.Single()), "feed");
        var fast = await ConnectAsync(url, delayMilliseconds: 0);
        var slow = await ConnectAsync(url, delayMilliseconds: SlowDelayMilliseconds);
        var hub = app.Services.GetRequiredService<IHubContext<CaseFeedHub>>();
        return new FeedFixture(app, fast, slow,
            hub.Clients.Client(await fast.InvokeAsync<string>("ConnectionKey")),
            hub.Clients.Client(await slow.InvokeAsync<string>("ConnectionKey")));
    }

    private static async Task<HubConnection> ConnectAsync(Uri address, int delayMilliseconds)
    {
        var client = new HubConnectionBuilder()
            .WithUrl(address, options => options.Transports = HttpTransportType.WebSockets).Build();
        client.On<Reading, int>("Read", async record =>
        {
            if (record.Sequence < 1 || record.Sequence > Events.Length || record != Events[record.Sequence - 1])
                throw new InvalidDataException("Unexpected SignalR reading.");
            if (delayMilliseconds > 0)
                await Task.Delay(delayMilliseconds);
            return record.Sequence;
        });
        await client.StartAsync();
        return client;
    }

    internal async Task<FeedResult> SendAsync(BoundedChannelFullMode policy)
    {
        var dropped = new List<int>();
        var fastQueue = Channel.CreateBounded<Reading>(Options(FastCapacity, BoundedChannelFullMode.Wait));
        var slowQueue = Channel.CreateBounded<Reading>(Options(SlowCapacity, policy),
            record => dropped.Add(record.Sequence));
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        long start = Stopwatch.GetTimestamp();
        var fastTask = SendQueueAsync(fastQueue.Reader, fastProxy, start, deadline.Token);
        var slowTask = SendQueueAsync(slowQueue.Reader, slowProxy, start, deadline.Token);
        try
        {
            foreach (var record in Events)
            {
                await fastQueue.Writer.WriteAsync(record, deadline.Token);
                await slowQueue.Writer.WriteAsync(record, deadline.Token);
            }
        }
        finally
        {
            fastQueue.Writer.TryComplete();
            slowQueue.Writer.TryComplete();
        }

        await Task.WhenAll(fastTask, slowTask);
        var f = await fastTask;
        var s = await slowTask;
        var all = Events.Select(r => r.Sequence);
        if (!f.Ids.SequenceEqual(all) || !s.Ids.SequenceEqual(s.Ids.Order()) ||
            !s.Ids.Concat(dropped).Order().SequenceEqual(all) || s.Ids[^1] != Events.Length ||
            (policy == BoundedChannelFullMode.Wait && dropped.Count != 0))
            throw new InvalidOperationException("SignalR acknowledgments and skips do not reconcile.");
        return new FeedResult(f.Ids.Count, s.Ids.Count, dropped.Count, s.Ids[^1], f.LastMilliseconds);
    }

    private static BoundedChannelOptions Options(int capacity, BoundedChannelFullMode mode) => new(capacity)
    {
        SingleReader = true,
        SingleWriter = true,
        AllowSynchronousContinuations = false,
        FullMode = mode
    };

    private static async Task<(List<int> Ids, double LastMilliseconds)> SendQueueAsync(
        ChannelReader<Reading> queue, ISingleClientProxy client, long start, CancellationToken token)
    {
        var ids = new List<int>();
        double last = 0;
        await foreach (var record in queue.ReadAllAsync(token))
        {
            int ack = await client.InvokeAsync<int>("Read", record, token);
            if (ack != record.Sequence)
                throw new InvalidDataException("SignalR client acknowledged a different reading.");
            ids.Add(ack);
            last = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        }
        return (ids, last);
    }

    public async ValueTask DisposeAsync()
    {
        await fast.DisposeAsync();
        await slow.DisposeAsync();
        await app.StopAsync();
        await app.DisposeAsync();
    }
}
