using System.Buffers.Binary;
using BenchmarkDotNet.Attributes;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

[MemoryDiagnoser]
public class BrokerBenchmarks
{
    private BrokerFixture fixture = null!;

    [GlobalSetup]
    public async Task SetUpAsync() => fixture = await BrokerFixture.OpenAsync();

    [IterationSetup]
    public void StageConfirmedMessages() => fixture.StageAsync(BrokerFixture.BatchSize).GetAwaiter().GetResult();

    [GlobalCleanup]
    public async Task CleanUpAsync() => await fixture.DisposeAsync();

    [Benchmark(Baseline = true)]
    public Task<int> PrefetchOneAckEach() => fixture.DrainAsync(prefetch: 1, ackBatch: 1);

    [Benchmark]
    public Task<int> Prefetch32AckEach() => fixture.DrainAsync(prefetch: 32, ackBatch: 1);

    [Benchmark]
    public Task<int> Prefetch32AckEight() => fixture.DrainAsync(prefetch: 32, ackBatch: 8);

    internal static async Task VerifyAsync()
    {
        await using var broker = await BrokerFixture.OpenAsync();
        foreach (var (prefetch, ackBatch) in new (ushort, int)[] { (1, 1), (32, 1), (32, 8) })
        {
            await broker.StageAsync(BrokerFixture.BatchSize);
            int acks = await broker.DrainAsync(prefetch, ackBatch);
            Console.WriteLine($"BROKER prefetch={prefetch} ack-group={ackBatch} delivered={BrokerFixture.BatchSize} ack-frames={acks} bytes={BrokerFixture.BatchSize * BrokerFixture.PayloadBytes} ready=0 confirms=True");
        }
        await broker.VerifyRedeliveryAsync();
    }
}

internal sealed class BrokerFixture(IConnection connection, IChannel publisher, IChannel receiver, string queue)
    : IAsyncDisposable
{
    internal const int BatchSize = 128;
    internal const int PayloadBytes = 8192;
    private static readonly byte[][] Payloads = Enumerable.Range(0, BatchSize).Select(CreatePayload).ToArray();

    internal IChannel Receiver { get; } = receiver;
    internal string Queue { get; } = queue;

    internal static async Task<BrokerFixture> OpenAsync()
    {
        var factory = new ConnectionFactory
        {
            HostName = "127.0.0.1",
            Port = 5679,
            UserName = "hpnetchapter19",
            Password = "chapter19-local-fixture",
            AutomaticRecoveryEnabled = false,
            ConsumerDispatchConcurrency = 1
        };
        IConnection connection = await factory.CreateConnectionAsync();
        try
        {
            IChannel publisher = await connection.CreateChannelAsync(new CreateChannelOptions(
                publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true));
            IChannel receiver = await connection.CreateChannelAsync();
            QueueDeclareOk declared = await receiver.QueueDeclareAsync(queue: "", durable: false, exclusive: true,
                autoDelete: false, arguments: null);
            return new BrokerFixture(connection, publisher, receiver, declared.QueueName);
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    internal async Task StageAsync(int count)
    {
        await CheckReadyAsync(0);
        var props = new BasicProperties { Persistent = false };
        for (int i = 0; i < count; i++)
            await publisher.BasicPublishAsync("", Queue, mandatory: true, basicProperties: props, body: Payloads[i]);
        await CheckReadyAsync(count);
    }

    internal async Task<int> DrainAsync(ushort prefetch, int ackBatch)
    {
        await Receiver.BasicQosAsync(0, prefetch, global: false);
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var consumer = new AsyncEventingBasicConsumer(Receiver);
        int processed = 0;
        int frames = 0;
        consumer.ReceivedAsync += async (_, delivery) =>
        {
            try
            {
                CheckBody(delivery.Body, processed);
                processed++;
                if (processed % ackBatch == 0 || processed == BatchSize)
                {
                    await Receiver.BasicAckAsync(delivery.DeliveryTag, multiple: ackBatch > 1);
                    frames++;
                }
                if (processed == BatchSize)
                    completed.SetResult();
            }
            catch (Exception error)
            {
                completed.TrySetException(error);
            }
        };

        string tag = await Receiver.BasicConsumeAsync(Queue, autoAck: false, consumer);
        try
        {
            await completed.Task.WaitAsync(TimeSpan.FromSeconds(15));
        }
        finally
        {
            await Receiver.BasicCancelAsync(tag);
        }
        if (frames != BatchSize / ackBatch)
            throw new InvalidOperationException("The acknowledgement count differs.");
        await CheckReadyAsync(0);
        return frames;
    }

    internal async Task VerifyRedeliveryAsync()
    {
        await StageAsync(1);
        BasicGetResult first = await Receiver.BasicGetAsync(Queue, autoAck: false) ??
            throw new InvalidOperationException("The staged message was unavailable.");
        CheckBody(first.Body, 0);
        if (first.Redelivered)
            throw new InvalidOperationException("The initial delivery was already marked as redelivered.");
        await Receiver.BasicNackAsync(first.DeliveryTag, multiple: false, requeue: true);
        BasicGetResult second = await Receiver.BasicGetAsync(Queue, autoAck: false) ??
            throw new InvalidOperationException("The requeued message was unavailable.");
        CheckBody(second.Body, 0);
        if (!second.Redelivered)
            throw new InvalidOperationException("The broker did not mark the requeued delivery.");
        await Receiver.BasicAckAsync(second.DeliveryTag, multiple: false);
        await CheckReadyAsync(0);
        Console.WriteLine("BROKER requeue checked same body and actual redelivery flag.");
    }

    internal async Task CheckReadyAsync(int expected)
    {
        QueueDeclareOk status = await Receiver.QueueDeclarePassiveAsync(Queue);
        if (status.MessageCount != expected)
            throw new InvalidOperationException($"Expected {expected} ready messages, got {status.MessageCount}.");
    }

    internal static void CheckBody(ReadOnlyMemory<byte> body, int index)
    {
        if (!body.Span.SequenceEqual(Payloads[index]))
            throw new InvalidOperationException($"Message {index} was missing, reordered, or changed.");
    }

    private static byte[] CreatePayload(int index)
    {
        var bytes = new byte[PayloadBytes];
        bytes.AsSpan(sizeof(int)).Fill(149);
        BinaryPrimitives.WriteInt32LittleEndian(bytes, index);
        return bytes;
    }

    public async ValueTask DisposeAsync()
    {
        await Receiver.DisposeAsync();
        await publisher.DisposeAsync();
        await connection.DisposeAsync();
    }
}
