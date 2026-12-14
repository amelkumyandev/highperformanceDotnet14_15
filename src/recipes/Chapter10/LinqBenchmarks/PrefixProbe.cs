using System.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing;

[EventSource(Name = "Chapter10-Prefix")]
internal sealed class PrefixEvents : EventSource
{
    internal static readonly PrefixEvents Log = new();
    [Event(1)] public void StartCase(string name) => WriteEvent(1, name);
    [Event(2)] public void EndCase(string name) => WriteEvent(2, name);
}

internal static class PrefixProbe
{
    internal static void Run(string name)
    {
        var test = new PrefixCostBenchmarks();
        test.Setup();
        var query = ReadingQueries.Project(ReadingQueries.Create(4096));
        Console.WriteLine($"Projected={query.GetType().Name} Limited={query.Take(1024).GetType().Name}");
        Func<long> operation = name switch
        {
            "BufferAll" => test.BufferAll,
            "BufferPrefix" => test.BufferPrefix,
            _ => throw new ArgumentException("Expected BufferAll or BufferPrefix.")
        };
        const int count = 32768;
        for (int i = 0; i < count; i++)
            _ = operation();
        PrefixEvents.Log.StartCase(name);
        long start = GC.GetAllocatedBytesForCurrentThread();
        long sum = 0;
        for (int i = 0; i < count; i++)
            sum += operation();
        long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
        PrefixEvents.Log.EndCase(name);
        if (sum != count * 1024L * (11 + 12 * 1023 / 2))
            throw new InvalidOperationException("Incorrect sum.");
        Console.WriteLine($"{name} operations={count} sum={sum} bytes={bytes} B/op={(double)bytes/count}");
    }

    internal static void Read(string name, string path)
    {
        using var trace = new EventPipeEventSource(path);
        var samples = new SortedDictionary<string, int>(StringComparer.Ordinal);
        int phase = 0, thread = 0;
        trace.Dynamic.All += e =>
        {
            if (e.ProviderName != "Chapter10-Prefix" || (int)e.ID == 0) return;
            if ((int)e.ID != phase + 1 || (string)e.PayloadValue(0) != name
                || (phase == 1 && thread != e.ThreadID))
                throw new InvalidDataException("Unexpected case or marker.");
            thread = e.ThreadID;
            phase++;
        };
        trace.Clr.GCAllocationTick += e =>
        {
            if (phase != 1 || e.ThreadID != thread) return;
            string key = $"{e.TypeName} size={e.ObjectSize}";
            samples[key] = samples.GetValueOrDefault(key) + 1;
        };
        trace.Process();
        if (phase != 2 || trace.EventsLost != 0 || samples.Count == 0)
            throw new InvalidDataException("Missing markers, lost events or no allocation samples.");
        Console.WriteLine($"{name} lost={trace.EventsLost} ticks={samples.Values.Sum()}");
        foreach (var pair in samples)
            Console.WriteLine($"{pair.Key} samples={pair.Value}");
    }
}
