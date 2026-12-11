using System.Buffers;
using System.IO.Pipelines;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class PipelineBenchmarks
{
    private byte[] payload = null!;

    [Params(1024, 16_384)]
    public int ChunkBytes { get; set; }

    [GlobalSetup]
    public async Task SetUpAsync()
    {
        payload = Ndjson.Create();
        Ndjson.Check(await FlattenRead());
        Ndjson.Check(await BorrowSegments());
    }

    [Benchmark(Baseline = true)]
    public ValueTask<RecordSummary> FlattenRead() => RunAsync(flatten: true);

    [Benchmark]
    public ValueTask<RecordSummary> BorrowSegments() => RunAsync(flatten: false);

    private async ValueTask<RecordSummary> RunAsync(bool flatten, Action<int, int>? verifyFields = null)
    {
        Pipe pipe = CreatePipe(ChunkBytes);
        StagePayload(pipe.Writer, payload, ChunkBytes);
        pipe.Writer.Complete();
        return await Ndjson.ReadAsync(pipe.Reader, flatten, verifyFields: verifyFields);
    }

    internal static Pipe CreatePipe(int chunkBytes) =>
        new(new PipeOptions(pauseWriterThreshold: 0, minimumSegmentSize: chunkBytes,
            useSynchronizationContext: false));

    internal static void StagePayload(PipeWriter writer, ReadOnlySpan<byte> payload, int chunkBytes)
    {
        while (!payload.IsEmpty)
        {
            int length = Math.Min(payload.Length, chunkBytes);
            payload[..length].CopyTo(writer.GetSpan(length));
            writer.Advance(length);
            payload = payload[length..];
        }
    }

    internal static async Task VerifyAsync()
    {
        foreach (int chunkBytes in new[] { 1024, 16_384 })
        {
            var group = new PipelineBenchmarks { ChunkBytes = chunkBytes };
            await group.SetUpAsync();
            foreach (bool flatten in new[] { false, true })
            {
                int index = 0;
                Ndjson.Check(await group.RunAsync(flatten, (id, value) =>
                {
                    if (id != index || value != index * 17 % 997)
                        throw new InvalidOperationException($"Decoded fields differ at record {index}.");
                    index++;
                }));
                if (index != Ndjson.Records)
                    throw new InvalidOperationException("The ordered record check was incomplete.");
            }
            Pipe pipe = CreatePipe(chunkBytes);
            StagePayload(pipe.Writer, group.payload, chunkBytes);
            pipe.Writer.Complete();
            ReadResult read = await pipe.Reader.ReadAsync();
            var shape = Describe(read.Buffer);
            pipe.Reader.AdvanceTo(read.Buffer.End);
            pipe.Reader.Complete();
            if (shape.Segments < 2 || shape.SplitRecords == 0)
                throw new InvalidOperationException("The experiment needs actual split records.");
            Console.WriteLine($"PIPE chunk={chunkBytes} bytes={group.payload.Length} segments={shape.Segments} split-records={shape.SplitRecords} records={Ndjson.Expected.Count} checksum={Ndjson.Expected.Checksum}");
        }

        foreach (bool flatten in new[] { false, true })
        {
            await VerifyIncrementalAsync(flatten);
            await VerifyBackpressureAsync(flatten);
            await VerifyFailureAsync(flatten, "{\"id\":3"u8.ToArray());
            await VerifyFailureAsync(flatten, "{bad}\n"u8.ToArray());
            await VerifyFailureAsync(flatten, new byte[Ndjson.MaxRecordBytes + 1]);
            Pipe canceled = CreatePipe(1024);
            using var cancellation = new CancellationTokenSource();
            ValueTask<RecordSummary> pending = Ndjson.ReadAsync(canceled.Reader, flatten, cancellation.Token);
            cancellation.Cancel();
            try
            {
                await pending;
                throw new InvalidOperationException("The pending read did not cancel.");
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
            }
            finally
            {
                canceled.Writer.Complete();
            }
        }
        Console.WriteLine("PIPE both readers verified delayed continuation, malformed and truncated records, oversize rejection, and cancellation");
    }

    private static async Task VerifyBackpressureAsync(bool flatten)
    {
        byte[] frame = "{\"id\":3,\"value\":14,\"note\":\"São Paulo\"}\n"u8.ToArray();
        var pipe = new Pipe(new PipeOptions(pauseWriterThreshold: 32, resumeWriterThreshold: 16,
            useSynchronizationContext: false));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        StagePayload(pipe.Writer, frame, 16);
        ValueTask<FlushResult> flush = pipe.Writer.FlushAsync(timeout.Token);
        bool suspended = !flush.IsCompleted;
        ValueTask<RecordSummary> reading = Ndjson.ReadAsync(pipe.Reader, flatten, timeout.Token);
        FlushResult resumed;
        try { resumed = await flush; }
        finally { await pipe.Writer.CompleteAsync(); }
        if (await reading != new RecordSummary(1, Ndjson.RowChecksum(3, 14)) ||
            !suspended || resumed.IsCanceled || resumed.IsCompleted)
            throw new InvalidOperationException("The finite-threshold pipe did not resume after the record was consumed.");
        Console.WriteLine($"PIPE BACKPRESSURE flatten={flatten} frame={frame.Length} paused=32 resumed=16 verified=true");
    }

    internal static (int Segments, int SplitRecords) Describe(ReadOnlySequence<byte> buffer)
    {
        int segments = 0;
        foreach (ReadOnlyMemory<byte> _ in buffer)
            segments++;

        int split = 0;
        var reader = new SequenceReader<byte>(buffer);
        while (reader.TryReadTo(out ReadOnlySequence<byte> line, (byte)'\n'))
            if (!line.IsSingleSegment)
                split++;
        return (segments, split);
    }

    private static async Task VerifyIncrementalAsync(bool flatten)
    {
        const int chunkBytes = 16;
        byte[] bytes = "{\"id\":3,\"value\":14,\"note\":\"São Paulo\"}\n"u8.ToArray();
        Pipe pipe = CreatePipe(chunkBytes);
        StagePayload(pipe.Writer, bytes.AsSpan(0, chunkBytes), chunkBytes);
        await pipe.Writer.FlushAsync();
        ValueTask<RecordSummary> reading = Ndjson.ReadAsync(pipe.Reader, flatten);
        if (reading.IsCompleted)
            throw new InvalidOperationException("The first read should leave an incomplete record.");
        StagePayload(pipe.Writer, bytes.AsSpan(chunkBytes), chunkBytes);
        pipe.Writer.Complete();
        if (await reading != new RecordSummary(1, Ndjson.RowChecksum(3, 14)))
            throw new InvalidOperationException("The split record was not delivered exactly once.");
    }

    private static async Task VerifyFailureAsync(bool flatten, byte[] bytes)
    {
        Pipe pipe = CreatePipe(1024);
        StagePayload(pipe.Writer, bytes, 1024);
        pipe.Writer.Complete();
        try
        {
            await Ndjson.ReadAsync(pipe.Reader, flatten);
            throw new InvalidOperationException("Invalid input was accepted.");
        }
        catch (Exception e) when (e is System.Text.Json.JsonException or InvalidDataException)
        {
        }
    }
}
