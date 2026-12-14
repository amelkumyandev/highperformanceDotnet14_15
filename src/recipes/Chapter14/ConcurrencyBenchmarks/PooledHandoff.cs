using System.Buffers;
using System.Threading.Channels;

internal static class PooledHandoff
{
    // A checked owner makes a double release visible to the exercise.
    private sealed class Header : IMemoryOwner<byte>
    {
        private byte[]? bytes = ArrayPool<byte>.Shared.Rent(4);
        public Memory<byte> Memory =>
            (bytes ?? throw new ObjectDisposedException(nameof(Header))).AsMemory(0, 4);
        internal bool Returned => bytes is null;

        public void Dispose()
        {
            byte[] buffer = Interlocked.Exchange(ref bytes, null)
                ?? throw new InvalidOperationException("Double return.");
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    private static void Offer(ChannelWriter<Header> writer, Header item)
    {
        if (!writer.TryWrite(item))
            item.Dispose();
    }

    internal static async Task VerifyAsync()
    {
        var copies = new Queue<byte[]>();
        using (var source = new Header())
        {
            "HEAD"u8.CopyTo(source.Memory.Span);
            copies.Enqueue(source.Memory.ToArray());
            source.Memory.Span.Clear();
            Require(copies.Dequeue().AsSpan().SequenceEqual("HEAD"u8));
        }

        var wait = Channel.CreateBounded<Header>(1);
        var accepted = new Header();
        var rejected = new Header();
        Offer(wait.Writer, accepted);
        Offer(wait.Writer, rejected);
        Require(!accepted.Returned && rejected.Returned);

        // Cancel a producer while the only slot is still occupied.
        var pending = new Header();
        using var stop = new CancellationTokenSource();
        var write = wait.Writer.WriteAsync(pending, stop.Token);
        stop.Cancel();
        try
        {
            await write;
            throw new InvalidOperationException("Pending write unexpectedly succeeded.");
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            pending.Dispose();
        }
        wait.Writer.Complete();
        while (wait.Reader.TryRead(out var leftover))
            leftover.Dispose();
        await wait.Reader.Completion;
        Require(pending.Returned && accepted.Returned);

        var queue = Channel.CreateBounded<Header>(
            new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropOldest },
            itemDropped: item => item.Dispose());
        var first = new Header();
        var second = new Header();
        var last = new Header();
        Offer(queue.Writer, first);
        Offer(queue.Writer, second);
        Require(first.Returned && !second.Returned);

        using var cancel = new CancellationTokenSource();
        try
        {
            using var current = await queue.Reader.ReadAsync();
            Require(ReferenceEquals(current, second));
            Offer(queue.Writer, last);
            cancel.Cancel();
            cancel.Token.ThrowIfCancellationRequested();
        }
        catch (OperationCanceledException) when (cancel.IsCancellationRequested)
        {
            Require(second.Returned && !last.Returned);
        }
        finally
        {
            // Only the coordinator drains, after the producer and consumer have stopped.
            queue.Writer.Complete();
            while (queue.Reader.TryRead(out var remaining))
                remaining.Dispose();
        }
        await queue.Reader.Completion;
        Require(first.Returned && second.Returned && last.Returned);
        Console.WriteLine("Verified copied header, rejection, canceled write, eviction, canceled consumer and shutdown drain.");
    }

    private static void Require(bool condition)
    {
        if (!condition)
            throw new InvalidOperationException("Unexpected ownership state.");
    }
}
