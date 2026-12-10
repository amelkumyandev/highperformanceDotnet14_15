using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class RetentionBenchmarks
{
    private static ReplyStore? retained;

    [Benchmark(Baseline = true)]
    public int RetainAll() => Process(latestOnly: false).Checksum;

    [Benchmark]
    public int KeepLatest32() => Process(latestOnly: true).Checksum;

    private static ReplyStore Process(bool latestOnly)
    {
        var store = new ReplyStore(latestOnly);
        for (int id = 0; id < ReplyStore.Requests; id++)
        {
            var payload = new byte[ReplyStore.PayloadBytes];
            payload.AsSpan().Fill((byte)id);
            store.Record(id, payload);
        }
        return store;
    }

    internal static void Verify()
    {
        foreach (bool latestOnly in new[] { false, true })
        {
            var store = Process(latestOnly);
            store.Verify();
            Console.WriteLine($"RETENTION latest-only={latestOnly} processed={ReplyStore.Requests} live={store.Count} checksum={store.Checksum}");
        }
    }

    internal static void Hold(bool latestOnly)
    {
        retained = Process(latestOnly);
        retained.Verify();
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
        Console.WriteLine($"READY PID {Environment.ProcessId} latest-only={latestOnly} processed={ReplyStore.Requests} live={retained.Count} payload={retained.Count * ReplyStore.PayloadBytes}");
        Console.ReadLine();
        retained.Verify();
        Console.WriteLine($"VERIFIED {retained.Count} owned replies after capture.");
        retained = null;
    }
}

internal sealed class ReplyStore(bool latestOnly)
{
    internal const int Requests = 2048;
    internal const int PayloadBytes = 8192;
    internal const int Window = 32;
    private readonly Dictionary<int, OwnedReply> replies = new(Window);

    internal int Checksum { get; private set; }
    internal int Count => replies.Count;

    internal void Record(int id, byte[] payload)
    {
        if (latestOnly && id >= Window)
            replies.Remove(id - Window);
        replies.Add(id, new OwnedReply(id, payload));
        Checksum += payload[0];
    }

    internal void Verify()
    {
        int count = latestOnly ? Window : Requests;
        if (Count != count || Checksum != Enumerable.Range(0, Requests).Sum(static id => (byte)id))
            throw new InvalidOperationException("Unexpected retained count or checksum.");
        for (int id = Requests - count; id < Requests; id++)
        {
            if (!replies.TryGetValue(id, out var reply) || reply.Id != id ||
                reply.Body.Length != PayloadBytes || reply.Body.AsSpan().ContainsAnyExcept((byte)id))
                throw new InvalidOperationException($"Reply {id} differs.");
        }
    }
}

internal sealed record OwnedReply(int Id, byte[] Body);
