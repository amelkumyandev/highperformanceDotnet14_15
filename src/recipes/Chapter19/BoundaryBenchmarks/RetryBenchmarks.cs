using System.Globalization;
using System.Net;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

public enum DependencyScenario { BriefFault, PersistentFault }

public readonly record struct RetryResult(int GatewayCalls, int DependencyCalls, int Status);

[MemoryDiagnoser]
public class RetryBenchmarks
{
    private RetryFixture fixture = null!;

    [Params(DependencyScenario.BriefFault, DependencyScenario.PersistentFault)]
    public DependencyScenario Scenario { get; set; }

    [GlobalSetup]
    public async Task SetUpAsync() => fixture = await RetryFixture.OpenAsync();

    [GlobalCleanup]
    public async Task CleanUpAsync() => await fixture.DisposeAsync();

    [Benchmark(Baseline = true)]
    public Task<RetryResult> StackedRetries() => fixture.RunAsync(Scenario, callerAttempts: 3);

    [Benchmark]
    public Task<RetryResult> SharedBudget() => fixture.RunAsync(Scenario, callerAttempts: 1);

    internal static async Task VerifyAsync()
    {
        await using var host = await RetryFixture.OpenAsync();
        foreach (DependencyScenario scenario in Enum.GetValues<DependencyScenario>())
        {
            foreach (int outer in new[] { 3, 1 })
            {
                RetryResult actual = await host.RunAsync(scenario, outer, verify: true);
                int expectedGateway = scenario == DependencyScenario.BriefFault ? 1 : outer;
                int expectedAttempts = scenario == DependencyScenario.BriefFault ? 2 : 3 * outer;
                int expectedStatus = scenario == DependencyScenario.BriefFault ? 200 : 503;
                if (actual != new RetryResult(expectedGateway, expectedAttempts, expectedStatus))
                    throw new InvalidOperationException("Unexpected request outcomes or attempt counts.");
                Console.WriteLine($"RETRY workload={scenario} caller-limit={outer} gateway={actual.GatewayCalls} origin={actual.DependencyCalls} status={actual.Status}");
            }
        }
    }
}

internal sealed class RetryFixture : IAsyncDisposable
{
    private const string DeadlineHeader = "X-Chapter19-Deadline";
    private const int GatewayAttempts = 3;
    private static readonly TimeSpan RequestBudget = TimeSpan.FromSeconds(5);
    private static readonly byte[] Payload = "catalog-v1"u8.ToArray();
    private WebApplication app = null!;
    private HttpClient caller = null!;
    private HttpClient origin = null!;
    private int failures;
    private int gatewayCalls;
    private int dependencyCalls;

    internal static async Task<RetryFixture> OpenAsync()
    {
        var fixture = new RetryFixture();
        fixture.app = await LocalHttp.StartAsync(app =>
        {
            app.MapGet("/gateway", fixture.GatewayAsync);
            app.MapGet("/dependency", fixture.DependencyAsync);
        });
        fixture.caller = LocalHttp.Client(fixture.app, 1);
        fixture.origin = LocalHttp.Client(fixture.app, 1);
        return fixture;
    }

    internal async Task<RetryResult> RunAsync(DependencyScenario scenario, int callerAttempts, bool verify = false)
    {
        failures = scenario == DependencyScenario.BriefFault ? 1 : int.MaxValue;
        Interlocked.Exchange(ref gatewayCalls, 0);
        Interlocked.Exchange(ref dependencyCalls, 0);
        using var cancellation = new CancellationTokenSource(RequestBudget);
        DateTimeOffset deadline = DateTimeOffset.UtcNow + RequestBudget;
        for (int attempt = 1; attempt <= callerAttempts; attempt++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "/gateway")
            {
                Version = HttpVersion.Version11,
                VersionPolicy = HttpVersionPolicy.RequestVersionExact
            };
            request.Headers.Add(DeadlineHeader, deadline.UtcTicks.ToString(CultureInfo.InvariantCulture));
            using var response = await caller.SendAsync(request, HttpCompletionOption.ResponseContentRead, cancellation.Token);
            if (response.StatusCode == HttpStatusCode.ServiceUnavailable && attempt < callerAttempts)
                continue;
            if (verify)
            {
                byte[] body = await response.Content.ReadAsByteArrayAsync(cancellation.Token);
                if (response.IsSuccessStatusCode ? !body.AsSpan().SequenceEqual(Payload) : body.Length != 0)
                    throw new InvalidOperationException("Unexpected gateway response body.");
            }
            return new(Volatile.Read(ref gatewayCalls), Volatile.Read(ref dependencyCalls), (int)response.StatusCode);
        }
        throw new InvalidOperationException("No caller attempt was configured.");
    }

    private async Task GatewayAsync(HttpContext context)
    {
        Interlocked.Increment(ref gatewayCalls);
        long ticks = long.Parse(context.Request.Headers[DeadlineHeader].ToString(), CultureInfo.InvariantCulture);
        TimeSpan remaining = new DateTimeOffset(ticks, TimeSpan.Zero) - DateTimeOffset.UtcNow;
        if (remaining <= TimeSpan.Zero)
        {
            context.Response.StatusCode = StatusCodes.Status504GatewayTimeout;
            return;
        }
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted);
        deadline.CancelAfter(remaining < RequestBudget ? remaining : RequestBudget);
        for (int attempt = 1; attempt <= GatewayAttempts; attempt++)
        {
            using var response = await origin.GetAsync("/dependency", HttpCompletionOption.ResponseContentRead, deadline.Token);
            if (response.StatusCode == HttpStatusCode.ServiceUnavailable && attempt < GatewayAttempts)
                continue;
            context.Response.StatusCode = (int)response.StatusCode;
            byte[] body = await response.Content.ReadAsByteArrayAsync(deadline.Token);
            context.Response.ContentLength = body.Length;
            await context.Response.Body.WriteAsync(body, deadline.Token);
            return;
        }
    }

    private Task DependencyAsync(HttpContext context)
    {
        int attempt = Interlocked.Increment(ref dependencyCalls);
        if (attempt <= failures)
        {
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            return Task.CompletedTask;
        }
        context.Response.ContentLength = Payload.Length;
        return context.Response.Body.WriteAsync(Payload, context.RequestAborted).AsTask();
    }

    public async ValueTask DisposeAsync()
    {
        caller.Dispose();
        origin.Dispose();
        await app.DisposeAsync();
    }
}
