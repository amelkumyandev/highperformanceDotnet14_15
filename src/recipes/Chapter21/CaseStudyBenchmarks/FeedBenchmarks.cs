using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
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

    internal static async Task VerifyCleanupAsync()
    {
        using var startup = new CancellationTokenSource();
        HubConnection? connected = null;
        Uri? endpoint = null;
        try
        {
            await using var unexpected = await FeedFixture.OpenAsync(startup.Token, (client, url) =>
            {
                connected = client;
                endpoint = url;
                startup.Cancel();
            });
            throw new InvalidOperationException("The partial startup should have been canceled.");
        }
        catch (OperationCanceledException) when (startup.IsCancellationRequested)
        {
        }
        if (connected?.State != HubConnectionState.Disconnected || endpoint is null)
            throw new InvalidOperationException("Partial startup left a connection open.");
        using var socket = new TcpClient();
        using var probe = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        try
        {
            await socket.ConnectAsync(endpoint.Host, endpoint.Port, probe.Token);
            throw new InvalidOperationException("Partial startup left the listener open.");
        }
        catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionRefused)
        {
        }

        await using var fixture = await FeedFixture.OpenAsync();
        using var wave = new CancellationTokenSource();
        try
        {
            await fixture.SendAsync(BoundedChannelFullMode.Wait, wave.Token, readersStarted: wave.Cancel);
            throw new InvalidOperationException("The feed wave should have been canceled.");
        }
        catch (OperationCanceledException) when (wave.IsCancellationRequested)
        {
        }
        var recovered = await fixture.SendAsync(BoundedChannelFullMode.Wait);
        Console.WriteLine($"FEED-CLEANUP partial-start=disconnected listener=closed canceled-wave=joined recovered-fast={recovered.Fast} recovered-slow={recovered.Slow}");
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

    internal static async Task<FeedFixture> OpenAsync(CancellationToken token = default,
        Action<HubConnection, Uri>? firstConnected = null)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0,
            listen => listen.Protocols = HttpProtocols.Http1));
        builder.Services.AddSignalR();
        var app = builder.Build();
        app.MapHub<CaseFeedHub>("/feed", options => options.Transports = HttpTransportType.WebSockets);
        HubConnection? fast = null;
        HubConnection? slow = null;
        try
        {
            await app.StartAsync(token);
            var url = new Uri(new Uri(app.Urls.Single()), "feed");
            fast = await ConnectAsync(url, delayMilliseconds: 0, token);
            firstConnected?.Invoke(fast, url);
            slow = await ConnectAsync(url, delayMilliseconds: SlowDelayMilliseconds, token);
            var hub = app.Services.GetRequiredService<IHubContext<CaseFeedHub>>();
            return new FeedFixture(app, fast, slow,
                hub.Clients.Client(await fast.InvokeAsync<string>("ConnectionKey", token)),
                hub.Clients.Client(await slow.InvokeAsync<string>("ConnectionKey", token)));
        }
        catch
        {
            await CloseAsync(app, fast, slow);
            throw;
        }
    }

    private static async Task<HubConnection> ConnectAsync(Uri address, int delayMilliseconds, CancellationToken token)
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
        try
        {
            await client.StartAsync(token);
            return client;
        }
        catch
        {
            await client.DisposeAsync();
            throw;
        }
    }

    internal async Task<FeedResult> SendAsync(BoundedChannelFullMode policy,
        CancellationToken token = default, Action? readersStarted = null)
    {
        var dropped = new List<int>();
        var fastQueue = Channel.CreateBounded<Reading>(Options(FastCapacity, BoundedChannelFullMode.Wait));
        var slowQueue = Channel.CreateBounded<Reading>(Options(SlowCapacity, policy),
            record => dropped.Add(record.Sequence));
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
        deadline.CancelAfter(TimeSpan.FromSeconds(10));
        long start = Stopwatch.GetTimestamp();
        var fastTask = SendQueueAsync(fastQueue.Reader, fastProxy, start, deadline);
        var slowTask = SendQueueAsync(slowQueue.Reader, slowProxy, start, deadline);
        var producer = ProduceAsync();
        await Task.WhenAll(producer, fastTask, slowTask);
        var f = await fastTask;
        var s = await slowTask;
        var all = Events.Select(r => r.Sequence);
        if (!f.Ids.SequenceEqual(all) || !s.Ids.SequenceEqual(s.Ids.Order()) ||
            !s.Ids.Concat(dropped).Order().SequenceEqual(all) || s.Ids[^1] != Events.Length ||
            (policy == BoundedChannelFullMode.Wait && dropped.Count != 0))
            throw new InvalidOperationException("SignalR acknowledgments and skips do not reconcile.");
        return new FeedResult(f.Ids.Count, s.Ids.Count, dropped.Count, s.Ids[^1], f.LastMilliseconds);

        async Task ProduceAsync()
        {
            try
            {
                readersStarted?.Invoke();
                foreach (var record in Events)
                {
                    await fastQueue.Writer.WriteAsync(record, deadline.Token);
                    await slowQueue.Writer.WriteAsync(record, deadline.Token);
                }
            }
            catch
            {
                await deadline.CancelAsync();
                throw;
            }
            finally
            {
                fastQueue.Writer.TryComplete();
                slowQueue.Writer.TryComplete();
            }
        }
    }

    private static BoundedChannelOptions Options(int capacity, BoundedChannelFullMode mode) => new(capacity)
    {
        SingleReader = true,
        SingleWriter = true,
        AllowSynchronousContinuations = false,
        FullMode = mode
    };

    private static async Task<(List<int> Ids, double LastMilliseconds)> SendQueueAsync(
        ChannelReader<Reading> queue, ISingleClientProxy client, long start, CancellationTokenSource deadline)
    {
        var ids = new List<int>();
        double last = 0;
        try
        {
            await foreach (var record in queue.ReadAllAsync(deadline.Token))
            {
                int ack = await client.InvokeAsync<int>("Read", record, deadline.Token);
                if (ack != record.Sequence)
                    throw new InvalidDataException("SignalR client acknowledged a different reading.");
                ids.Add(ack);
                last = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            }
        }
        catch
        {
            await deadline.CancelAsync();
            throw;
        }
        return (ids, last);
    }

    public ValueTask DisposeAsync() => CloseAsync(app, fast, slow);

    private static async ValueTask CloseAsync(WebApplication app, HubConnection? fast, HubConnection? slow)
    {
        try
        {
            await Task.WhenAll(fast?.DisposeAsync().AsTask() ?? Task.CompletedTask,
                slow?.DisposeAsync().AsTask() ?? Task.CompletedTask);
        }
        finally
        {
            try
            {
                await app.StopAsync();
            }
            finally
            {
                await app.DisposeAsync();
            }
        }
    }
}
