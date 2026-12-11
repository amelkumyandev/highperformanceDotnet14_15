using Microsoft.Diagnostics.Tracing;

if (args is not [var path] || !File.Exists(path))
{
    Console.Error.WriteLine("Usage: PinningTraceReader <capture.nettrace>");
    return 2;
}

using var trace = new EventPipeEventSource(path);
bool inCollection = false;
bool completed = false;
bool invalidWindow = false;
int? processId = null;
int pins = 0;
int fixturePins = 0;
int collections = 0;
int? activeCollection = null;
int completedCollections = 0;

trace.Dynamic.All += data =>
{
    if (data.ProviderName != "Chapter07-Pinning" || data.EventName != "Phase")
        return;

    object phase = data.PayloadValue(0);
    Console.WriteLine(FormattableString.Invariant($"{data.TimeStampRelativeMSec:F3} ms  {phase}"));
    if (phase is "BeforeCollection")
    {
        invalidWindow |= inCollection || completed;
        processId = data.ProcessID;
        inCollection = true;
    }
    if (phase is "AfterCollection")
    {
        invalidWindow |= !inCollection || processId != data.ProcessID || activeCollection.HasValue;
        inCollection = false;
        completed = true;
    }
};

trace.Clr.GCStart += data =>
{
    if (!inCollection || data.ProcessID != processId)
        return;
    collections++;
    invalidWindow |= activeCollection.HasValue || data.Depth != 2;
    activeCollection = data.Count;
    Console.WriteLine(FormattableString.Invariant(
        $"{data.TimeStampRelativeMSec:F3} ms  GCStart #{data.Count}, depth {data.Depth}, {data.Reason}"));
};

trace.Clr.GCStop += data =>
{
    if (!inCollection || data.ProcessID != processId)
        return;
    invalidWindow |= activeCollection != data.Count;
    completedCollections++;
    activeCollection = null;
};

trace.Clr.GCPinObjectAtGCTime += data =>
{
    if (!inCollection || data.ProcessID != processId)
        return;
    pins++;
    if (activeCollection.HasValue && data.TypeName == "Chapter07Cell[]" && data.ObjectSize == 4_120)
        fixturePins++;
    Console.WriteLine(FormattableString.Invariant(
        $"{data.TimeStampRelativeMSec:F3} ms  PinObjectAtGCTime 0x{data.ObjectID:X}, {data.ObjectSize} B, {data.TypeName}"));
};

trace.Clr.GCHeapStats += data =>
{
    if (!inCollection || data.ProcessID != processId)
        return;
    Console.WriteLine(FormattableString.Invariant(
        $"{data.TimeStampRelativeMSec:F3} ms  GCHeapStats: {data.PinnedObjectCount} pinned; LOH {data.GenerationSize3} B; POH {data.GenerationSize4} B"));
};

trace.Process();
Console.WriteLine($"Selected interval: {collections} GC start event(s), {pins} pin event(s).");
Console.WriteLine($"Fixture pins: {fixturePins}; matched GC stops: {completedCollections}; lost events: {trace.EventsLost}.");
return completed && !invalidWindow && trace.EventsLost == 0 && collections == 1 &&
    completedCollections == 1 && fixturePins == 1 ? 0 : 1;
