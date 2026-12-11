using System.Diagnostics;
using System.Runtime;
using System.Runtime.InteropServices;
using System.Text.Json;

internal static class ServerGen2
{
    private const int NodeCount = 1_048_576;
    private const int Laps = 3;

    public static void Run(bool background)
    {
        GCSettings.LatencyMode = GCLatencyMode.Interactive;
        if (!GCSettings.IsServerGC || Environment.ProcessorCount != 4 || GCSettings.LatencyMode != GCLatencyMode.Interactive)
            throw new InvalidOperationException("This experiment requires Server GC, four logical processors and Interactive latency.");

        var nodes = new Node[NodeCount];
        for (int i = 0; i < nodes.Length; i++)
            nodes[i] = new Node(i, i == 0 ? null : nodes[(i - 1) / 2]);

        const long halfMinusOne = NodeCount / 2L - 1;
        const long lapChecksum = NodeCount * (NodeCount - 1L) / 2 + halfMinusOne * halfMinusOne;
        if (Replay(nodes, 1) != lapChecksum)
            throw new InvalidOperationException("The warm-up checksum differed.");

        for (int pass = 0; pass < 2; pass++)
            GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
        if (GC.GetGeneration(nodes[0]) != 2 || GC.GetGeneration(nodes[^1]) != 2)
            throw new InvalidOperationException("The sampled graph nodes did not reach Gen 2.");

        GCKind kind = background ? GCKind.Background : GCKind.FullBlocking;
        long priorIndex = GC.GetGCMemoryInfo(kind).Index;
        int priorCount = GC.CollectionCount(2);

        LabEvents.Log.Phase("ServerGen2Begin");
        GC.Collect(2, GCCollectionMode.Forced, blocking: false, compacting: false);
        LabEvents.Log.Phase("ServerGen2WorkStart");
        long checksum = Replay(nodes, Laps);
        LabEvents.Log.Phase("ServerGen2WorkEnd");

        if (!SpinWait.SpinUntil(() => GC.GetGCMemoryInfo(kind).Index > priorIndex, TimeSpan.FromSeconds(20)))
            throw new InvalidOperationException($"No new {kind} collection completed.");

        LabEvents.Log.Phase("ServerGen2End");
        GC.KeepAlive(nodes);
        int collections = GC.CollectionCount(2) - priorCount;
        if (checksum != Laps * lapChecksum || collections != 1)
            throw new InvalidOperationException("The checksum or Gen 2 collection count differed.");

        Console.WriteLine(JsonSerializer.Serialize(new
        {
            Runtime = RuntimeInformation.FrameworkDescription,
            RuntimeBuild = FileVersionInfo.GetVersionInfo(typeof(object).Assembly.Location).FileVersion,
            Architecture = RuntimeInformation.ProcessArchitecture.ToString(),
            Processors = Environment.ProcessorCount,
            Server = GCSettings.IsServerGC,
            Latency = GCSettings.LatencyMode.ToString(),
            BackgroundRequested = background,
            Nodes = NodeCount,
            Visits = Laps * NodeCount,
            Checksum = checksum,
            Gen2Collections = collections,
            Configuration = GC.GetConfigurationVariables()
        }));
    }

    private static long Replay(Node[] nodes, int laps)
    {
        long checksum = 0;
        int index = 0;
        for (int i = 0; i < laps * nodes.Length; i++)
        {
            index = (index + 317_011) & (nodes.Length - 1);
            Node node = nodes[index];
            checksum += node.Id + (node.Parent?.Id ?? 0);
        }
        return checksum;
    }

    private sealed record Node(int Id, Node? Parent);
}
