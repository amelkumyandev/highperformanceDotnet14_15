using System.Buffers;
using System.IO.Pipelines;
using System.Runtime.InteropServices;

internal static class PipelineProbe
{
    private static HeldPipeRead? retained;

    internal static async Task HoldAsync(bool flatten)
    {
        const int chunkBytes = 1024;
        Pipe pipe = PipelineBenchmarks.CreatePipe(chunkBytes);
        PipelineBenchmarks.StagePayload(pipe.Writer, Ndjson.Create(), chunkBytes);
        pipe.Writer.Complete();
        ReadResult read = await pipe.Reader.ReadAsync();
        try
        {
            ReadOnlySequence<byte> source = read.Buffer;
            ReadOnlySequence<byte> view = Ndjson.ReadView(source, flatten);
            if (!MemoryMarshal.TryGetArray(source.First, out ArraySegment<byte> first) ||
                !MemoryMarshal.TryGetArray(view.First, out ArraySegment<byte> firstView))
                throw new InvalidOperationException("The probe needs array-backed pipe segments.");

            byte[] originalSegment = first.Array!;
            byte[]? snapshot = ReferenceEquals(originalSegment, firstView.Array) ? null : firstView.Array;
            if ((snapshot is not null) != flatten)
                throw new InvalidOperationException("Unexpected ownership for the held view.");
            retained = new HeldPipeRead(originalSegment, snapshot);
            var shape = PipelineBenchmarks.Describe(source);
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
            Console.WriteLine($"READY PID {Environment.ProcessId} {(flatten ? "flatten" : "borrow")} payload={source.Length} segments={shape.Segments} first={originalSegment.Length} copy={snapshot?.Length ?? 0}");
            Console.ReadLine();
            GC.KeepAlive(retained);
        }
        finally
        {
            retained = null;
            pipe.Reader.AdvanceTo(read.Buffer.End);
            pipe.Reader.Complete();
        }
    }
}

internal sealed class HeldPipeRead(byte[] firstSegment, byte[]? snapshot)
{
    internal readonly byte[] FirstSegment = firstSegment;
    internal readonly byte[]? Snapshot = snapshot;
}
