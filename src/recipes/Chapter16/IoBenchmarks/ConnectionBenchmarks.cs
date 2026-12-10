using System.Net;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Logging;

[MemoryDiagnoser]
public class ConnectionBenchmarks
{
    private const string ConnectionHeader = "X-Chapter16-Connection";
    private static readonly byte[] Payload = CreatePayload();
    private WebApplication? server;
    private HttpClient? client;

    [GlobalSetup]
    public async Task SetUpAsync()
    {
        try
        {
            server = BuildServer();
            await server.StartAsync();
            client = CreateClient(new Uri(server.Urls.Single()));
            await CheckConnectionsAsync(print: false);
        }
        catch
        {
            await CleanUpAsync();
            throw;
        }
    }

    [GlobalCleanup]
    public async Task CleanUpAsync()
    {
        client?.Dispose();
        if (server is not null)
            await server.DisposeAsync();
    }

    [Benchmark(Baseline = true)]
    public async Task<byte[]> CloseAfterReply() => (await GetAsync(close: true)).Body;

    [Benchmark]
    public async Task<byte[]> ReuseConnection() => (await GetAsync(close: false)).Body;

    private async Task<(string ConnectionId, byte[] Body)> GetAsync(bool close)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/payload")
        {
            Version = HttpVersion.Version11,
            VersionPolicy = HttpVersionPolicy.RequestVersionExact
        };
        if (close)
            request.Headers.ConnectionClose = true;
        using HttpResponseMessage response =
            await client!.SendAsync(request, HttpCompletionOption.ResponseContentRead);
        response.EnsureSuccessStatusCode();
        return (response.Headers.GetValues(ConnectionHeader).Single(),
            await response.Content.ReadAsByteArrayAsync());
    }

    private static WebApplication BuildServer()
    {
        var builder = WebApplication.CreateSlimBuilder([]);
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(options =>
            options.Listen(IPAddress.Loopback, 0, endpoint => endpoint.Protocols = HttpProtocols.Http1));
        WebApplication app = builder.Build();
        app.MapGet("/payload", async (HttpContext context) =>
        {
            context.Response.Headers[ConnectionHeader] = context.Connection.Id;
            context.Response.ContentType = "application/octet-stream";
            context.Response.ContentLength = Payload.Length;
            await context.Response.Body.WriteAsync(Payload, context.RequestAborted);
        });
        return app;
    }

    private static HttpClient CreateClient(Uri endpoint) =>
        new(new SocketsHttpHandler
        {
            UseProxy = false,
            UseCookies = false,
            AutomaticDecompression = DecompressionMethods.None,
            MaxConnectionsPerServer = 1,
            PooledConnectionIdleTimeout = TimeSpan.FromMinutes(1),
            PooledConnectionLifetime = Timeout.InfiniteTimeSpan
        })
        {
            BaseAddress = endpoint,
            Timeout = TimeSpan.FromSeconds(15)
        };

    private static byte[] CreatePayload()
    {
        var payload = new byte[8192];
        new Random(16).NextBytes(payload);
        return payload;
    }

    internal static async Task VerifyAsync()
    {
        var fixture = new ConnectionBenchmarks();
        await fixture.SetUpAsync();
        try
        {
            await fixture.CheckConnectionsAsync(print: true);
        }
        finally
        {
            await fixture.CleanUpAsync();
        }
    }

    private async Task CheckConnectionsAsync(bool print)
    {
        var fresh1 = await GetAsync(close: true);
        var fresh2 = await GetAsync(close: true);
        var reuse1 = await GetAsync(close: false);
        var reuse2 = await GetAsync(close: false);
        if (!fresh1.Body.AsSpan().SequenceEqual(Payload) ||
            !fresh2.Body.AsSpan().SequenceEqual(Payload) ||
            !reuse1.Body.AsSpan().SequenceEqual(Payload) ||
            !reuse2.Body.AsSpan().SequenceEqual(Payload))
            throw new InvalidOperationException("The requests returned different payloads.");
        if (fresh1.ConnectionId == fresh2.ConnectionId || fresh2.ConnectionId == reuse1.ConnectionId ||
            reuse1.ConnectionId != reuse2.ConnectionId)
            throw new InvalidOperationException("Connection IDs do not match the reuse policy.");
        if (print)
            Console.WriteLine($"HTTP bytes={Payload.Length} close={fresh1.ConnectionId},{fresh2.ConnectionId} reuse={reuse1.ConnectionId},{reuse2.ConnectionId}");
    }
}
