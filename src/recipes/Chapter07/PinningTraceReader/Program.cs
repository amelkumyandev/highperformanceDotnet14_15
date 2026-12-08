using Microsoft.Diagnostics.Tracing;

if (args is not [var path] || !File.Exists(path))
{
    Console.Error.WriteLine("Usage: PinningTraceReader <capture.nettrace>");
    return 2;
}

using var trace = new EventPipeEventSource(path);
bool inCollection = false;
bool completed = false;
int pins = 0;
int collections = 0;

trace.Dynamic.All += data =>
{
    if (data.ProviderName != "Chapter07-Pinning" || data.EventName != "Phase")
        return;

    object phase = data.PayloadValue(0);
    Console.WriteLine(FormattableString.Invariant($"{data.TimeStampRelativeMSec:F3} ms  {phase}"));
    if (phase is "BeforeCollection")
        inCollection = true;
    if (phase is "AfterCollection")
    {
        inCollection = false;
        completed = true;
    }
};

trace.Clr.GCStart += data =>
{
    if (!inCollection)
        return;
    collections++;
    Console.WriteLine(FormattableString.Invariant(
        $"{data.TimeStampRelativeMSec:F3} ms  GCStart #{data.Count}, depth {data.Depth}, {data.Reason}"));
};

trace.Clr.GCPinObjectAtGCTime += data =>
{
    if (!inCollection)
        return;
    pins++;
    Console.WriteLine(FormattableString.Invariant(
        $"{data.TimeStampRelativeMSec:F3} ms  PinObjectAtGCTime 0x{data.ObjectID:X}, {data.ObjectSize} B, {data.TypeName}"));
};

trace.Clr.GCHeapStats += data =>
{
    if (!inCollection)
        return;
    Console.WriteLine(FormattableString.Invariant(
        $"{data.TimeStampRelativeMSec:F3} ms  GCHeapStats: {data.PinnedObjectCount} pinned; LOH {data.GenerationSize3} B; POH {data.GenerationSize4} B"));
};

trace.Process();
Console.WriteLine($"Selected interval: {collections} GC start event(s), {pins} pin event(s).");
return completed && collections > 0 ? 0 : 1;
