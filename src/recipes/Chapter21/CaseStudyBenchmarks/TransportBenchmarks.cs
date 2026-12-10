using System.Buffers.Binary;
using System.Net;
using BenchmarkDotNet.Attributes;
using CaseStudy.Wire;
using Google.Protobuf;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

[MemoryDiagnoser]
public class TransportBenchmarks
{
    private TransportFixture fixture = null!;

    [GlobalSetup]
    public async Task SetupAsync() => fixture = await TransportFixture.OpenAsync(Reading.Create(128));

    [GlobalCleanup]
    public ValueTask CleanupAsync() => fixture.DisposeAsync();

    [Benchmark(Baseline = true)]
    public Task<int> FramedHttp11() => fixture.ReadHttpAsync();

    [Benchmark]
    public Task<int> GrpcHttp2() => fixture.ReadGrpcAsync();

    internal static async Task VerifyAsync()
    {
        var rows = Reading.Create(128);
        await using var fixture = await TransportFixture.OpenAsync(rows);
        int plain = await fixture.ReadHttpAsync();
        int grpc = await fixture.ReadGrpcAsync();
        Console.WriteLine($"TRANSPORT http11={plain} grpc-http2={grpc} protobuf-record-bytes={rows.Sum(r => r.ToWire().CalculateSize())}");
    }
}

internal sealed class TransportFixture(
    WebApplication app, HttpClient http, GrpcChannel channel, Reading[] source) : IAsyncDisposable
{
    private readonly ReadingFeed.ReadingFeedClient grpc = new(channel);

    internal static async Task<TransportFixture> OpenAsync(Reading[] source)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        ListenOptions httpListen = null!;
        ListenOptions grpcListen = null!;
        builder.WebHost.ConfigureKestrel(options =>
        {
            options.Listen(IPAddress.Loopback, 0, listen =>
            {
                listen.Protocols = HttpProtocols.Http1;
                httpListen = listen;
            });
            options.Listen(IPAddress.Loopback, 0, listen =>
            {
                listen.Protocols = HttpProtocols.Http2;
                grpcListen = listen;
            });
        });
        builder.Services.AddGrpc();
        builder.Services.AddSingleton(source);
        var app = builder.Build();
        app.MapGet("/stream", (HttpContext context) => WriteHttpAsync(context, source));
        app.MapGrpcService<ReadingService>();
        await app.StartAsync();

        var http = new HttpClient(new SocketsHttpHandler { UseProxy = false })
        {
            BaseAddress = Address(httpListen),
            DefaultRequestVersion = HttpVersion.Version11,
            DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact
        };
        var channel = GrpcChannel.ForAddress(Address(grpcListen), new GrpcChannelOptions
        {
            HttpHandler = new SocketsHttpHandler { UseProxy = false },
            DisposeHttpClient = true
        });
        return new TransportFixture(app, http, channel, source);
    }

    private static Uri Address(ListenOptions listen) =>
        new($"http://127.0.0.1:{((IPEndPoint)listen.EndPoint).Port}");

    private static async Task WriteHttpAsync(HttpContext context, Reading[] rows)
    {
        context.Response.ContentType = "application/octet-stream";
        byte[] prefix = new byte[sizeof(int)];
        foreach (var record in rows)
        {
            byte[] body = record.ToWire().ToByteArray();
            BinaryPrimitives.WriteInt32LittleEndian(prefix, body.Length);
            await context.Response.Body.WriteAsync(prefix, context.RequestAborted);
            await context.Response.Body.WriteAsync(body, context.RequestAborted);
            await context.Response.Body.FlushAsync(context.RequestAborted);
        }
    }

    internal async Task<int> ReadHttpAsync()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        using var reply = await http.GetAsync("/stream", HttpCompletionOption.ResponseHeadersRead, timeout.Token);
        reply.EnsureSuccessStatusCode();
        if (reply.Version != HttpVersion.Version11)
            throw new InvalidOperationException("Expected HTTP/1.1.");
        await using var stream = await reply.Content.ReadAsStreamAsync(timeout.Token);
        byte[] prefix = new byte[sizeof(int)];
        for (int i = 0; i < source.Length; i++)
        {
            await stream.ReadExactlyAsync(prefix, timeout.Token);
            int length = BinaryPrimitives.ReadInt32LittleEndian(prefix);
            if (length is <= 0 or > 1024)
                throw new InvalidDataException("Unexpected frame length.");
            byte[] body = new byte[length];
            await stream.ReadExactlyAsync(body, timeout.Token);
            Check(i, ReadingMessage.Parser.ParseFrom(body));
        }
        if (await stream.ReadAsync(prefix.AsMemory(0, 1), timeout.Token) != 0)
            throw new InvalidDataException("Unexpected trailing stream data.");
        return source.Length;
    }

    internal async Task<int> ReadGrpcAsync(int consumerDelayMilliseconds = 0)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        using var call = grpc.Subscribe(new StreamRequest(), cancellationToken: timeout.Token);
        int count = 0;
        await foreach (var record in call.ResponseStream.ReadAllAsync(timeout.Token))
        {
            Check(count++, record);
            if (consumerDelayMilliseconds != 0)
                await Task.Delay(consumerDelayMilliseconds, timeout.Token);
        }
        if (count != source.Length || call.GetStatus().StatusCode != StatusCode.OK)
            throw new InvalidOperationException("The gRPC stream did not complete.");
        return count;
    }

    private void Check(int position, ReadingMessage message)
    {
        if (position >= source.Length || Reading.FromWire(message) != source[position])
            throw new InvalidDataException($"Different reading at position {position}.");
    }

    public async ValueTask DisposeAsync()
    {
        http.Dispose();
        channel.Dispose();
        await app.StopAsync();
        await app.DisposeAsync();
    }
}

public sealed class ReadingService(Reading[] source) : ReadingFeed.ReadingFeedBase
{
    public override async Task Subscribe(StreamRequest request, IServerStreamWriter<ReadingMessage> output,
        ServerCallContext context)
    {
        foreach (var row in source)
            await output.WriteAsync(row.ToWire(), context.CancellationToken);
    }
}
