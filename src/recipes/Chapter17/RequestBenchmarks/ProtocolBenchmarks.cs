using System.Diagnostics;
using System.Net;
using System.Net.Quic;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Logging;

[MemoryDiagnoser]
public class ProtocolBenchmarks
{
    private const string ConnectionHeader = "X-Chapter17-Connection";
    private static readonly byte[] Payload = CreatePayload();
    private X509Certificate2? certificate;
    private WebApplication? http2Server;
    private WebApplication? http3Server;
    private Uri http2Url = null!;
    private Uri http3Url = null!;
    private byte[] fingerprint = null!;
    private HttpClient reused = null!;
    private string warmHttp2Id = null!;
    private string warmHttp3Id = null!;
    private string? lastFreshHttp2Id;
    private string? lastFreshHttp3Id;

    [GlobalSetup]
    public async Task SetUpAsync()
    {
        if (!QuicListener.IsSupported || !QuicConnection.IsSupported)
            throw new PlatformNotSupportedException("These cases require .NET QUIC server and client support.");
        AppContext.SetSwitch("System.Net.SocketsHttpHandler.Http3Support", true);
        try
        {
            certificate = CreateCertificate();
            http2Server = BuildServer(certificate, HttpProtocols.Http2);
            http3Server = BuildServer(certificate, HttpProtocols.Http3);
            await http2Server.StartAsync();
            await http3Server.StartAsync();
            http2Url = new Uri(new Uri(http2Server.Urls.Single()), "/payload");
            http3Url = new Uri(new Uri(http3Server.Urls.Single()), "/payload");
            fingerprint = certificate.GetCertHash(HashAlgorithmName.SHA256);
            reused = CreateClient(fingerprint);
            await VerifyPoliciesAsync(print: false);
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
        reused?.Dispose();
        if (http3Server is not null)
            await http3Server.DisposeAsync();
        if (http2Server is not null)
            await http2Server.DisposeAsync();
        certificate?.Dispose();
    }

    [Benchmark(Baseline = true)]
    public Task<int> Http2Fresh() => MeasureFreshAsync(http2Url, HttpVersion.Version20, warmHttp2Id);

    [Benchmark]
    public Task<int> Http2Reused() => MeasureReusedAsync(http2Url, HttpVersion.Version20, warmHttp2Id);

    [Benchmark]
    public Task<int> Http3Fresh() => MeasureFreshAsync(http3Url, HttpVersion.Version30, warmHttp3Id);

    [Benchmark]
    public Task<int> Http3Reused() => MeasureReusedAsync(http3Url, HttpVersion.Version30, warmHttp3Id);

    private async Task<int> MeasureFreshAsync(Uri url, Version version, string warmId)
    {
        var response = await SendFreshAsync(url, version);
        ref string? lastId = ref (version == HttpVersion.Version20 ? ref lastFreshHttp2Id : ref lastFreshHttp3Id);
        if (response.Id == lastId || response.Id == warmId)
            throw new InvalidOperationException($"Expected a fresh HTTP/{version} connection.");
        lastId = response.Id;
        return response.Body.Length;
    }

    private async Task<int> MeasureReusedAsync(Uri url, Version version, string warmId)
    {
        var response = await SendAsync(reused, url, version);
        if (response.Id != warmId)
            throw new InvalidOperationException($"Expected the warmed HTTP/{version} connection.");
        return response.Body.Length;
    }

    private async Task<(string Id, byte[] Body)> SendFreshAsync(Uri url, Version version)
    {
        using var client = CreateClient(fingerprint);
        return await SendAsync(client, url, version);
    }

    private static async Task<(string Id, byte[] Body)> SendAsync(HttpClient client, Uri url, Version version)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url)
        {
            Version = version,
            VersionPolicy = HttpVersionPolicy.RequestVersionExact
        };
        using HttpResponseMessage response =
            await client.SendAsync(request, HttpCompletionOption.ResponseContentRead);
        response.EnsureSuccessStatusCode();
        if (response.Version != version)
            throw new InvalidOperationException($"Expected HTTP/{version}, got HTTP/{response.Version}.");
        return (response.Headers.GetValues(ConnectionHeader).Single(),
            await response.Content.ReadAsByteArrayAsync());
    }

    private static WebApplication BuildServer(X509Certificate2 certificate, HttpProtocols protocol)
    {
        var builder = WebApplication.CreateSlimBuilder([]);
        builder.Logging.ClearProviders();
        builder.WebHost.UseQuic();
        builder.WebHost.ConfigureKestrel(options =>
            options.Listen(IPAddress.Loopback, 0, endpoint =>
            {
                endpoint.Protocols = protocol;
                endpoint.UseHttps(https =>
                {
                    https.ServerCertificate = certificate;
                    https.SslProtocols = SslProtocols.Tls13;
                });
            }));
        WebApplication server = builder.Build();
        server.MapGet("/payload", async (HttpContext context) =>
        {
            context.Response.Headers[ConnectionHeader] = context.Connection.Id;
            context.Response.ContentType = "application/octet-stream";
            context.Response.ContentLength = Payload.Length;
            await context.Response.Body.WriteAsync(Payload, context.RequestAborted);
        });
        return server;
    }

    private static HttpClient CreateClient(byte[] fingerprint)
    {
        return new HttpClient(new SocketsHttpHandler
        {
            PooledConnectionLifetime = Timeout.InfiniteTimeSpan,
            PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
            MaxConnectionsPerServer = 1,
            UseProxy = false,
            UseCookies = false,
            SslOptions = new SslClientAuthenticationOptions
            {
                EnabledSslProtocols = SslProtocols.Tls13,
                RemoteCertificateValidationCallback = (_, candidate, _, errors) =>
                    candidate is not null &&
                    (errors & (SslPolicyErrors.RemoteCertificateNotAvailable |
                               SslPolicyErrors.RemoteCertificateNameMismatch)) == SslPolicyErrors.None &&
                    candidate.GetCertHash(HashAlgorithmName.SHA256).AsSpan().SequenceEqual(fingerprint)
            }
        })
        {
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

    private static X509Certificate2 CreateCertificate()
    {
        using ECDsa key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var request = new CertificateRequest("CN=localhost", key, HashAlgorithmName.SHA256);
        var names = new SubjectAlternativeNameBuilder();
        names.AddDnsName("localhost");
        names.AddIpAddress(IPAddress.Loopback);
        request.CertificateExtensions.Add(names.Build());
        var now = DateTimeOffset.UtcNow;
        using X509Certificate2 selfSigned = request.CreateSelfSigned(now.AddMinutes(-5), now.AddHours(1));
        return X509CertificateLoader.LoadPkcs12(selfSigned.Export(X509ContentType.Pkcs12), null);
    }

    private static byte[] CreatePayload()
    {
        var payload = new byte[4096];
        new Random(17).NextBytes(payload);
        return payload;
    }

    private async Task VerifyPoliciesAsync(bool print)
    {
        foreach (var (url, version) in new[] { (http2Url, HttpVersion.Version20), (http3Url, HttpVersion.Version30) })
        {
            var first = await SendFreshAsync(url, version);
            var second = await SendFreshAsync(url, version);
            var warm1 = await SendAsync(reused, url, version);
            var warm2 = await SendAsync(reused, url, version);
            if (first.Id == second.Id || warm1.Id != warm2.Id ||
                first.Id == warm1.Id || second.Id == warm1.Id ||
                !first.Body.AsSpan().SequenceEqual(Payload) ||
                !second.Body.AsSpan().SequenceEqual(Payload) ||
                !warm1.Body.AsSpan().SequenceEqual(Payload) ||
                !warm2.Body.AsSpan().SequenceEqual(Payload))
                throw new InvalidOperationException($"Incorrect connection reuse or response for HTTP/{version}.");
            if (version == HttpVersion.Version20)
                warmHttp2Id = warm1.Id;
            else
                warmHttp3Id = warm1.Id;
            if (print)
                Console.WriteLine($"PROTOCOL version={version} bytes={Payload.Length} fresh={first.Id},{second.Id} reused={warm1.Id},{warm2.Id}");
        }
    }

    internal static async Task VerifyAsync()
    {
        var fixture = new ProtocolBenchmarks();
        await fixture.SetUpAsync();
        try
        {
            await fixture.VerifyPoliciesAsync(print: true);
            using Process process = Process.GetCurrentProcess();
            foreach (ProcessModule module in process.Modules)
                if (module.ModuleName.Contains("msquic", StringComparison.OrdinalIgnoreCase))
                    Console.WriteLine($"QUIC module={module.ModuleName} version={module.FileVersionInfo.FileVersion}");
        }
        finally
        {
            await fixture.CleanUpAsync();
        }
    }
}
