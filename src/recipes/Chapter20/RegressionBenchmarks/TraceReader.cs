using System.Diagnostics;
using System.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing;

internal static class TraceReader
{
    internal static ActivityListener Listen()
    {
        var listener = new ActivityListener
        {
            ShouldListenTo = static source => source.Name == "Chapter20.Regression",
            Sample = static (ref ActivityCreationOptions<ActivityContext> _) =>
                ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = static span => RegressionEvents.Log.Span(
                span.DisplayName, span.TraceId.ToHexString(), span.SpanId.ToHexString(),
                span.ParentSpanId.ToHexString(), span.Duration.TotalMicroseconds)
        };
        ActivitySource.AddActivityListener(listener);
        return listener;
    }

    internal static void Read(string path)
    {
        using var trace = new EventPipeEventSource(path);
        var types = new Dictionary<string, (long Count, long WeightedBytes)>();
        trace.Clr.GCAllocationTick += tick =>
        {
            string name = tick.TypeName ?? "(unknown)";
            var current = types.GetValueOrDefault(name);
            types[name] = (current.Count + 1, current.WeightedBytes + tick.AllocationAmount64);
        };
        trace.Dynamic.All += record =>
        {
            if (record.ProviderName == "Chapter20-Regression" && record.ID == (TraceEventID)1)
                Console.WriteLine(FormattableString.Invariant(
                    $"SPAN {record.PayloadValue(0)} {record.PayloadValue(1)} {record.PayloadValue(2)} {record.PayloadValue(3)} {record.PayloadValue(4):F1}us end={record.TimeStampRelativeMSec:F3}ms"));
        };
        trace.Process();
        foreach (var row in types.OrderByDescending(pair => pair.Value.WeightedBytes).Take(14))
            Console.WriteLine($"ALLOC ticks={row.Value.Count} weighted-bytes={row.Value.WeightedBytes} {row.Key}");
    }
}

[EventSource(Name = "Chapter20-Regression")]
internal sealed class RegressionEvents : EventSource
{
    internal static readonly RegressionEvents Log = new();

    [Event(1, Level = EventLevel.Informational)]
    public void Span(string name, string trace, string span, string parent, double microseconds) =>
        WriteEvent(1, name, trace, span, parent, microseconds);
}
