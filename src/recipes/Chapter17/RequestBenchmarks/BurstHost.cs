using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Logging;

internal sealed class BurstHost(int budget) : IAsyncDisposable
{
    internal const int Requests = 8;
    internal const int PayloadBytes = 64 * 1024;
    private static readonly byte[] Payload = CreatePayload();
    private WebApplication? app;
    private HttpClient? client;
    private Burst? active;
    internal BurstBufferPool Pool { get; } = new(budget);

    internal async Task StartAsync()
    {
        var builder = WebApplication.CreateSlimBuilder([]);
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(options =>
            options.Listen(IPAddress.Loopback, 0, endpoint => endpoint.Protocols = HttpProtocols.Http1));
        app = builder.Build();
        app.MapGet("/payload", WritePayloadAsync);
        await app.StartAsync();
        client = new HttpClient(new SocketsHttpHandler
        {
            MaxConnectionsPerServer = Requests,
            UseProxy = false,
            UseCookies = false
        })
        {
            BaseAddress = new Uri(app.Urls.Single()),
            DefaultRequestVersion = HttpVersion.Version11,
            DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact,
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

    internal async Task<int> RunBatchAsync(bool verify = false,
        CancellationToken cancellationToken = default, Action? firstArrival = null)
    {
        var burst = new Burst(firstArrival);
        if (Interlocked.CompareExchange(ref active, burst, null) is not null)
            throw new InvalidOperationException("A burst is active or this host must be replaced after failure.");

        var requests = new Task<byte[]>[Requests];
        for (int i = 0; i < requests.Length; i++)
            requests[i] = client!.GetByteArrayAsync("/payload", cancellationToken);
        byte[][] bodies = await Task.WhenAll(requests);
        await burst.Returned.Task.WaitAsync(TimeSpan.FromSeconds(15), cancellationToken);

        int bytes = 0;
        foreach (byte[] body in bodies)
        {
            if (body.Length != PayloadBytes || (verify && !body.AsSpan().SequenceEqual(Payload)))
                throw new InvalidOperationException("The observed response differs from the fixture.");
            bytes += body.Length;
        }
        // Only a verified drain permits reuse. A faulted host is disposed by its owner.
        Volatile.Write(ref active, null);
        return bytes;
    }

    private async Task WritePayloadAsync(HttpContext context)
    {
        Burst burst = Volatile.Read(ref active) ??
            throw new InvalidOperationException("The request belongs to a burst.");
        byte[] buffer = Pool.Rent();
        try
        {
            Payload.CopyTo(buffer, 0);
            await burst.ArriveAsync(context.RequestAborted);
            context.Response.ContentType = "application/octet-stream";
            context.Response.ContentLength = PayloadBytes;
            await context.Response.Body.WriteAsync(buffer.AsMemory(0, PayloadBytes), context.RequestAborted);
        }
        finally
        {
            Pool.Return(buffer);
            burst.MarkReturned();
        }
    }

    public async ValueTask DisposeAsync()
    {
        client?.Dispose();
        if (app is not null)
            await app.DisposeAsync();
    }

    private static byte[] CreatePayload()
    {
        var payload = new byte[PayloadBytes];
        new Random(1717).NextBytes(payload);
        return payload;
    }

    private sealed class Burst(Action? firstArrival)
    {
        private readonly TaskCompletionSource ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int arrivals;
        private int returns;
        internal TaskCompletionSource Returned { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        internal Task ArriveAsync(CancellationToken cancellationToken)
        {
            int ordinal = Interlocked.Increment(ref arrivals);
            if (ordinal == 1)
                firstArrival?.Invoke();
            if (ordinal == Requests)
                ready.SetResult();
            return ready.Task.WaitAsync(cancellationToken);
        }

        internal void MarkReturned()
        {
            if (Interlocked.Increment(ref returns) == Requests)
                Returned.SetResult();
        }
    }
}
