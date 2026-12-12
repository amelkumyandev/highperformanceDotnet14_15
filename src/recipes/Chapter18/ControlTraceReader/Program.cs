using System.Globalization;
using System.Text.Json;
using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.EventPipe;

if (args is not [string tracePath, string outputPath])
{
    Console.Error.WriteLine("Usage: ClientTraceReader <client.nettrace> <events.jsonl>");
    return 2;
}

using var output = File.CreateText(outputPath);
using var trace = new EventPipeEventSource(tracePath);
int requests = 0;
trace.Dynamic.All += data =>
{
    if (data.ProviderName == "HPNet-Ch18-Control")
    {
        if (data.EventName == "Request")
            requests++;
        Write(data);
    }
    else if (data.ProviderName == "Microsoft.Data.SqlClient.EventSource")
        Write(data);
};

trace.Clr.All += data =>
{
    if (data.EventName.StartsWith("GC/SuspendEE", StringComparison.Ordinal)
        || data.EventName.StartsWith("GC/RestartEE", StringComparison.Ordinal)
        || data.EventName.StartsWith("ThreadPool/", StringComparison.Ordinal))
        Write(data);
};

trace.Process();
Console.WriteLine($"Read {requests.ToString(CultureInfo.InvariantCulture)} control requests. Events lost: {trace.EventsLost}.");
return requests > 0 && trace.EventsLost == 0 ? 0 : 1;

void Write(TraceEvent data)
{
    var payload = new Dictionary<string, object?>();
    for (int i = 0; i < data.PayloadNames.Length; i++)
        payload.Add(data.PayloadNames[i], data.PayloadValue(i));
    // Control markers use Windows Stopwatch ticks, so keep the trace's QPC tick for the same-clock join.
#pragma warning disable CS0618
    long qpc = data.TimeStampQPC;
#pragma warning restore CS0618
    output.WriteLine(JsonSerializer.Serialize(new
    {
        provider = data.ProviderName,
        name = data.EventName,
        qpc,
        relativeMs = data.TimeStampRelativeMSec,
        utcTicks = data.TimeStamp.ToUniversalTime().Ticks,
        thread = data.ThreadID,
        activity = data.ActivityID,
        payload
    }));
}
