using System.Runtime.CompilerServices;
using System.Threading.Channels;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class QueueBenchmarks
{
    [GlobalSetup]
    public void Check()
    {
        ChannelWork.VerifyLossless(ChannelWork.Unbounded<int>()).GetAwaiter().GetResult();
        ChannelWork.VerifyLossless(ChannelWork.Bounded<int>(32)).GetAwaiter().GetResult();
        ChannelWork.VerifyLossless(ChannelWork.Bounded<int>(1024)).GetAwaiter().GetResult();
    }

    [Benchmark(Baseline = true)]
    public Task<long> UnboundedFifo() => ChannelWork.VerifyLossless(ChannelWork.Unbounded<int>());

    [Benchmark]
    public Task<long> Bounded32() => ChannelWork.VerifyLossless(ChannelWork.Bounded<int>(32));

    [Benchmark]
    public Task<long> Bounded1024() => ChannelWork.VerifyLossless(ChannelWork.Bounded<int>(1024));
}

internal static class ChannelWork
{
    private const int Items = 16_384;

    internal static Channel<T> Bounded<T>(int capacity, BoundedChannelFullMode full = BoundedChannelFullMode.Wait,
        Action<T>? dropped = null) => Channel.CreateBounded(new BoundedChannelOptions(capacity)
    {
        SingleReader = true,
        SingleWriter = true,
        AllowSynchronousContinuations = false,
        FullMode = full
    }, dropped);

    internal static Channel<T> Unbounded<T>() => Channel.CreateUnbounded<T>(new UnboundedChannelOptions
    {
        SingleReader = true,
        SingleWriter = true,
        AllowSynchronousContinuations = false
    });

    internal static async Task<long> VerifyLossless(Channel<int> queue)
    {
        Task<(int Count, long Sum, bool Ordered)> consumer = Task.Run(() => Drain(queue.Reader));
        try
        {
            for (int index = 0; index < Items; index++)
                await queue.Writer.WriteAsync(index).ConfigureAwait(false);
        }
        finally
        {
            queue.Writer.TryComplete();
        }

        var result = await consumer.ConfigureAwait(false);
        if (!result.Ordered || result.Count != Items || result.Sum != (long)Items * (Items - 1) / 2)
            throw new InvalidOperationException("The FIFO checksum or order differed.");
        return result.Sum;
    }

    private static async Task<(int Count, long Sum, bool Ordered)> Drain(ChannelReader<int> reader)
    {
        int count = 0;
        long sum = 0;
        bool ordered = true;
        await foreach (int value in reader.ReadAllAsync().ConfigureAwait(false))
        {
            ordered &= value == count;
            count++;
            sum += value;
        }
        return (count, sum, ordered);
    }

    internal static async Task VerifyPolicies()
    {
        VerifyDrop(BoundedChannelFullMode.DropWrite, 2, [0, 1]);
        VerifyDrop(BoundedChannelFullMode.DropOldest, 0, [1, 2]);
        VerifyDrop(BoundedChannelFullMode.DropNewest, 1, [0, 2]);

        Channel<int> queue = Bounded<int>(1);
        if (!queue.Writer.TryWrite(7) || queue.Writer.TryWrite(8))
            throw new InvalidOperationException("Immediate rejection on a full wait-mode channel differed.");

        using var cancel = new CancellationTokenSource();
        ValueTask waiting = queue.Writer.WriteAsync(9, cancel.Token);
        if (waiting.IsCompleted)
            throw new InvalidOperationException("The full channel did not leave a writer waiting.");
        cancel.Cancel();
        try
        {
            await waiting;
            throw new InvalidOperationException("The canceled write completed successfully.");
        }
        catch (OperationCanceledException e) when (e.CancellationToken == cancel.Token)
        {
        }

        var expected = new FormatException("Fixture producer fault");
        queue.Writer.TryComplete(expected);
        if (!queue.Reader.TryRead(out int value) || value != 7 || queue.Reader.TryRead(out _))
            throw new InvalidOperationException("Failure did not leave the accepted item available to drain.");
        try
        {
            await queue.Reader.Completion;
            throw new InvalidOperationException("Expected faulted completion after draining.");
        }
        catch (FormatException e) when (ReferenceEquals(e, expected))
        {
        }
    }

    internal static async Task VerifyReaderFault()
    {
        var queue = Bounded<int>(1);
        await queue.Writer.WriteAsync(0);
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        var expected = new InvalidOperationException("Fixture reader failure");
        Task writer = ProduceAsync();
        if (writer.IsCompleted)
            throw new InvalidOperationException("Expected the producer to wait on the full queue.");
        Task reader = ReadAsync();
        try
        {
            await Task.WhenAll(writer, reader);
            throw new InvalidOperationException("Expected reader failure.");
        }
        catch (InvalidOperationException error) when (ReferenceEquals(error, expected) && writer.IsCanceled)
        {
            Console.WriteLine("Reader fault canceled the blocked producer and both tasks finished.");
        }

        async Task ProduceAsync()
        {
            try { await queue.Writer.WriteAsync(1, stop.Token); }
            finally { queue.Writer.TryComplete(); }
        }

        async Task ReadAsync()
        {
            try
            {
                if (!await queue.Reader.WaitToReadAsync(stop.Token))
                    throw new InvalidOperationException("Expected the accepted item.");
                throw expected;
            }
            finally { await stop.CancelAsync(); }
        }
    }

    private static void VerifyDrop(BoundedChannelFullMode full, int expectedDrop, int[] remaining)
    {
        var dropped = new List<int>();
        Channel<int> queue = Bounded<int>(2, full, dropped.Add);
        for (int i = 0; i < 3; i++)
        {
            if (!queue.Writer.TryWrite(i))
                throw new InvalidOperationException("The configured dropping write did not succeed.");
        }

        queue.Writer.TryComplete();
        foreach (int expected in remaining)
        {
            if (!queue.Reader.TryRead(out int actual) || actual != expected)
                throw new InvalidOperationException("The drop policy retained an unexpected sequence.");
        }
        if (queue.Reader.TryRead(out _) || dropped.Count != 1 || dropped[0] != expectedDrop)
            throw new InvalidOperationException("The drop callback did not report the displaced item.");
    }
}

internal sealed record Chapter14Message(int Sequence);

internal static class ChannelProbe
{
    private static Channel<Chapter14Message>? retained;

    internal static void Hold(bool bounded)
    {
        (retained, ValueTask pending, int accepted) = Fill(bounded);
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        string mode = bounded ? "bounded" : "unbounded";
        int? readerCount = retained.Reader.CanCount ? retained.Reader.Count : null;
        if (readerCount is int counted && counted != accepted)
            throw new InvalidOperationException("Reader count differed from accepted writes while the consumer was held.");
        Console.WriteLine($"READY PID {Environment.ProcessId} {mode} accepted {accepted} waiting {(bounded && !pending.IsCompleted ? 1 : 0)} reader-count {readerCount?.ToString() ?? "unavailable"}.");
        Console.ReadLine();

        int first = 0;
        if (bounded)
        {
            ReadExpected(retained.Reader, first++);
            pending.AsTask().GetAwaiter().GetResult();
        }
        retained.Writer.TryComplete();
        int end = bounded ? 65 : 4096;
        for (int sequence = first; sequence < end; sequence++)
            ReadExpected(retained.Reader, sequence);
        if (retained.Reader.TryRead(out _))
            throw new InvalidOperationException("The queue delivered an unexpected extra item.");
        retained.Reader.Completion.GetAwaiter().GetResult();
        Console.WriteLine($"Drained {end} sequential messages.");
        GC.KeepAlive(retained);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (Channel<Chapter14Message>, ValueTask, int Accepted) Fill(bool bounded)
    {
        Channel<Chapter14Message> queue = bounded
            ? ChannelWork.Bounded<Chapter14Message>(64)
            : ChannelWork.Unbounded<Chapter14Message>();
        int count = bounded ? 64 : 4096;
        for (int sequence = 0; sequence < count; sequence++)
        {
            if (!queue.Writer.TryWrite(new Chapter14Message(sequence)))
                throw new InvalidOperationException("Unexpected rejection during the controlled fill.");
        }
        ValueTask waiting = bounded ? queue.Writer.WriteAsync(new Chapter14Message(count)) : default;
        if (bounded && waiting.IsCompleted)
            throw new InvalidOperationException("The excess item should have waited.");
        return (queue, waiting, count);
    }

    private static void ReadExpected(ChannelReader<Chapter14Message> reader, int sequence)
    {
        if (!reader.TryRead(out Chapter14Message? message) || message.Sequence != sequence)
            throw new InvalidOperationException($"Expected queued message {sequence}.");
    }
}
