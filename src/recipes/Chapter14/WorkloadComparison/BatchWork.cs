using System.Buffers;
using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Threading.Channels;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

public readonly record struct ItemResult(int Bytes, ulong Signature);

internal sealed class BatchWork : IAsyncDisposable
{
    internal const int Count = 96;
    internal const int PayloadBytes = 32 * 1024;
    internal const int Quality = 7;
    internal const int Window = 22;
    internal const int QueueCapacity = 8;
    private static readonly TimeSpan BatchDeadline = TimeSpan.FromSeconds(30);
    private static readonly int[] Ids = Enumerable.Range(0, Count).ToArray();
    private static readonly byte[][] Bodies = Ids.Select(CreateBody).ToArray();
    private static readonly string[] Paths = Ids.Select(id => $"/part/{id}").ToArray();
    private readonly WebApplication? app;
    private readonly HttpClient client;

    private BatchWork(Uri address, WebApplication? app = null)
    {
        this.app = app;
        client = LocalHttp.Client(address, connectionLimit: Count);
    }

    internal static async Task<BatchWork> StartAsync()
    {
        var app = await ServeAsync();
        return new BatchWork(new Uri(app.Urls.Single()), app);
    }

    internal static BatchWork Connect(Uri address) => new(address);

    internal static Task<WebApplication> ServeAsync() => LocalHttp.StartAsync(server =>
        server.MapGet("/part/{id:int}", (int id) =>
            (uint)id < Count ? Results.Bytes(Bodies[id], "application/octet-stream")
                : Results.NotFound()));

    internal async Task<ItemResult[]> Sequential(bool compress, BatchObservation? observation = null)
    {
        using var stop = new CancellationTokenSource(BatchDeadline);
        var results = new ItemResult[Count];
        foreach (int id in Ids)
        {
            byte[] payload = await FetchAsync(id, stop.Token, observation);
            Finish(id, payload, results, compress, observation);
        }
        return results;
    }

    internal async Task<ItemResult[]> Bound(
        int degree, bool compress, BatchObservation? observation = null)
    {
        using var stop = new CancellationTokenSource(BatchDeadline);
        var results = new ItemResult[Count];
        await Parallel.ForEachAsync(Ids, Options(degree, stop.Token), async (id, token) =>
        {
            byte[] payload = await FetchAsync(id, token, observation);
            Finish(id, payload, results, compress, observation);
        });
        return results;
    }

    internal async Task<ItemResult[]> Eager(BatchObservation? observation = null)
    {
        using var stop = new CancellationTokenSource(BatchDeadline);
        var results = new ItemResult[Count];
        var tasks = new Task[Count];
        foreach (int id in Ids)
            tasks[id] = ReadAsync(id);
        await Task.WhenAll(tasks);
        return results;

        async Task ReadAsync(int id)
        {
            byte[] payload = await FetchAsync(id, stop.Token, observation);
            Finish(id, payload, results, compress: false, observation);
        }
    }

    internal async Task<ItemResult[]> Staged(
        int fetchers, int encoders, BatchObservation? observation = null)
    {
        using var stop = new CancellationTokenSource(BatchDeadline);
        var results = new ItemResult[Count];
        var queue = Channel.CreateBounded<(int Id, byte[] Payload)>(
            new BoundedChannelOptions(QueueCapacity)
            {
                FullMode = BoundedChannelFullMode.Wait,
                SingleWriter = false,
                SingleReader = encoders == 1
            });

        var tasks = new Task[encoders + 1];
        for (int i = 0; i < encoders; i++)
            tasks[i] = ConsumeAsync();
        tasks[^1] = ProduceAsync();
        await Task.WhenAll(tasks);
        return results;

        async Task ProduceAsync()
        {
            Exception? failure = null;
            try
            {
                await Parallel.ForEachAsync(Ids, Options(fetchers, stop.Token), async (id, token) =>
                {
                    byte[] payload = await FetchAsync(id, token, observation);
                    await queue.Writer.WriteAsync((id, payload), token);
                    if (observation?.TrackQueue == true)
                        observation.Queue.Observe(queue.Reader.Count);
                });
            }
            catch (Exception error)
            {
                failure = error;
                stop.Cancel();
                throw;
            }
            finally
            {
                queue.Writer.TryComplete(failure);
            }
        }

        async Task ConsumeAsync()
        {
            try
            {
                await foreach (var (id, payload) in queue.Reader.ReadAllAsync(stop.Token))
                    Finish(id, payload, results, compress: true, observation);
            }
            catch
            {
                stop.Cancel();
                throw;
            }
        }
    }

    private static ParallelOptions Options(int degree, CancellationToken token) =>
        new() { MaxDegreeOfParallelism = degree, CancellationToken = token };

    private async Task<byte[]> FetchAsync(
        int id, CancellationToken token, BatchObservation? observation)
    {
        observation?.Http.Enter();
        try
        {
            byte[] payload = await client.GetByteArrayAsync(Paths[id], token);
            if (payload.Length != PayloadBytes)
                throw new InvalidOperationException("The HTTP body length differs from the fixture.");
            if (observation?.VerifyBytes == true && !payload.AsSpan().SequenceEqual(Bodies[id]))
                throw new InvalidOperationException("The HTTP body bytes differ from the fixture.");
            return payload;
        }
        finally
        {
            observation?.Http.Exit();
        }
    }

    private static void Finish(
        int id, byte[] payload, ItemResult[] results, bool compress, BatchObservation? observation)
    {
        results[id] = compress
            ? Encode(payload, observation)
            : new ItemResult(payload.Length, ((ulong)payload[0] << 8) | payload[^1]);
        observation?.Complete(id);
    }

    private static ItemResult Encode(byte[] payload, BatchObservation? observation)
    {
        observation?.Cpu.Enter();
        byte[] output = ArrayPool<byte>.Shared.Rent(BrotliEncoder.GetMaxCompressedLength(payload.Length));
        try
        {
            if (!BrotliEncoder.TryCompress(payload, output, out int bytes, Quality, Window))
                throw new InvalidOperationException("The compression output did not fit.");
            if (observation?.VerifyBytes == true)
            {
                byte[] roundTrip = new byte[PayloadBytes];
                if (!BrotliDecoder.TryDecompress(output.AsSpan(0, bytes), roundTrip, out int restored)
                    || restored != payload.Length || !roundTrip.AsSpan().SequenceEqual(payload))
                    throw new InvalidOperationException("The decompressed bytes differ from the HTTP body.");
            }
            Span<byte> digest = stackalloc byte[32];
            SHA256.HashData(output.AsSpan(0, bytes), digest);
            return new ItemResult(bytes, BinaryPrimitives.ReadUInt64LittleEndian(digest));
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(output);
            observation?.Cpu.Exit();
        }
    }

    private static byte[] CreateBody(int id)
    {
        byte[] payload = new byte[PayloadBytes];
        var record = new byte[256];
        new Random(14000 + id).NextBytes(record);
        for (int offset = 0; offset < payload.Length; offset += record.Length)
        {
            record.CopyTo(payload, offset);
            BinaryPrimitives.WriteInt32LittleEndian(payload.AsSpan(offset), id * PayloadBytes + offset);
        }
        return payload;
    }

    public async ValueTask DisposeAsync()
    {
        client.Dispose();
        if (app is not null)
            await app.DisposeAsync();
    }
}
