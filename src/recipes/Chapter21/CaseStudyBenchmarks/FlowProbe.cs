using System.Buffers.Binary;
using System.Diagnostics;
using System.Threading.Channels;
using CaseStudy.Wire;
using Google.Protobuf;
using RabbitMQ.Client;

internal static class FlowProbe
{
    internal static async Task RunAsync(string journalPath, bool cancelAfterFirstConfirm = false)
    {
        const int capacity = 2;
        var source = Reading.Create(8);
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var token = deadline.Token;
        var factory = new ConnectionFactory
        {
            HostName = "127.0.0.1",
            Port = 5679,
            UserName = "hpnetchapter19",
            Password = "chapter19-local-fixture",
            AutomaticRecoveryEnabled = false
        };
        await using var connection = await factory.CreateConnectionAsync(token);
        await using var publisher = await connection.CreateChannelAsync(
            new CreateChannelOptions(true, true), token);
        await using var consumer = await connection.CreateChannelAsync(cancellationToken: token);
        var queue = await consumer.QueueDeclareAsync("", durable: false, exclusive: true, autoDelete: false,
            arguments: null, cancellationToken: token);
        var intake = Channel.CreateBounded<Reading>(new BoundedChannelOptions(capacity)
        {
            SingleReader = true,
            SingleWriter = true,
            AllowSynchronousContinuations = false,
            FullMode = BoundedChannelFullMode.Wait
        });

        using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
        await using (var journal = new FileStream(journalPath, FileMode.CreateNew, FileAccess.Write,
                         FileShare.Read, bufferSize: 4096, useAsync: true))
        {
            await intake.Writer.WriteAsync(source[0], token);
            await intake.Writer.WriteAsync(source[1], token);
            var waiting = intake.Writer.WriteAsync(source[2], stop.Token);
            if (waiting.IsCompleted)
                throw new InvalidOperationException("Expected intake to pause while the journal reader was stopped.");

            var stage = PersistAndPublishAsync(intake.Reader, journal, publisher, queue.QueueName, stop,
                cancelAfterFirstConfirm);
            var producer = ProduceAsync(waiting, intake.Writer, source, stop);
            try
            {
                await Task.WhenAll(producer, stage);
            }
            catch (OperationCanceledException) when (cancelAfterFirstConfirm && stop.IsCancellationRequested &&
                                                      !token.IsCancellationRequested)
            {
            }
        }
        if (cancelAfterFirstConfirm)
        {
            await CheckJournalAsync(journalPath, [source[0]], token);
            if (await consumer.MessageCountAsync(queue.QueueName, token) != 1)
                throw new InvalidDataException("Cancellation did not leave exactly one confirmed message.");
            Console.WriteLine("FLOW-CLEANUP stage=joined journal-prefix=1 confirmed=1 ready=1");
            return;
        }
        await CheckJournalAsync(journalPath, source, token);
        uint ready = await consumer.MessageCountAsync(queue.QueueName, token);
        if (ready != source.Length)
            throw new InvalidDataException("The confirmed backlog is incomplete.");
        Console.WriteLine($"FLOW capacity={capacity} blocked-third=True journal={source.Length} confirmed={source.Length} ready={ready}");

        var first = await PullAsync(consumer, queue.QueueName, token);
        if (first.Redelivered || Reading.FromWire(ReadingMessage.Parser.ParseFrom(first.Body.Span)) != source[0])
            throw new InvalidDataException("Unexpected first delivery.");
        await consumer.BasicNackAsync(first.DeliveryTag, multiple: false, requeue: true, cancellationToken: token);
        var delivery = new Reading[source.Length];
        for (int i = 0; i < delivery.Length; i++)
        {
            var message = await PullAsync(consumer, queue.QueueName, token);
            delivery[i] = Reading.FromWire(ReadingMessage.Parser.ParseFrom(message.Body.Span));
            if (delivery[i] != source[i] || message.Redelivered != (i == 0))
                throw new InvalidDataException("Unexpected broker result or redelivery flag.");
            await consumer.BasicAckAsync(message.DeliveryTag, multiple: false, cancellationToken: token);
        }
        if (await consumer.MessageCountAsync(queue.QueueName, token) != 0)
            throw new InvalidDataException("The queue did not drain.");

        await using var transport = await TransportFixture.OpenAsync(delivery);
        var clock = Stopwatch.StartNew();
        int read = await transport.ReadGrpcAsync(consumerDelayMilliseconds: 5);
        Console.WriteLine(FormattableString.Invariant(
            $"FLOW redelivered=1 flag=True acknowledged={delivery.Length} ready=0 grpc-slow={read} configured-delay-ms=5 elapsed-ms={clock.Elapsed.TotalMilliseconds:F3}"));
    }

    private static async Task ProduceAsync(ValueTask waiting, ChannelWriter<Reading> writer,
        Reading[] source, CancellationTokenSource stop)
    {
        try
        {
            await waiting;
            foreach (var reading in source.Skip(3))
                await writer.WriteAsync(reading, stop.Token);
        }
        catch
        {
            await stop.CancelAsync();
            throw;
        }
        finally
        {
            writer.TryComplete();
        }
    }

    private static async Task PersistAndPublishAsync(ChannelReader<Reading> intake, FileStream journal,
        IChannel publisher, string queue, CancellationTokenSource stop, bool cancelAfterFirstConfirm)
    {
        byte[] prefix = new byte[sizeof(int)];
        var properties = new BasicProperties { Persistent = false };
        try
        {
            await foreach (var reading in intake.ReadAllAsync(stop.Token))
            {
                byte[] body = reading.ToWire().ToByteArray();
                BinaryPrimitives.WriteInt32LittleEndian(prefix, body.Length);
                await journal.WriteAsync(prefix, stop.Token);
                await journal.WriteAsync(body, stop.Token);
                journal.Flush(flushToDisk: true);
                await publisher.BasicPublishAsync("", queue, mandatory: true, properties, body, stop.Token);
                if (cancelAfterFirstConfirm)
                    await stop.CancelAsync();
                stop.Token.ThrowIfCancellationRequested();
            }
        }
        catch
        {
            await stop.CancelAsync();
            throw;
        }
    }

    private static async Task CheckJournalAsync(string path, Reading[] source, CancellationToken token)
    {
        await using var stream = File.OpenRead(path);
        byte[] prefix = new byte[sizeof(int)];
        foreach (var expected in source)
        {
            await stream.ReadExactlyAsync(prefix, token);
            int length = BinaryPrimitives.ReadInt32LittleEndian(prefix);
            if (length is <= 0 or > 1024)
                throw new InvalidDataException("Unexpected journal frame length.");
            byte[] body = new byte[length];
            await stream.ReadExactlyAsync(body, token);
            if (Reading.FromWire(ReadingMessage.Parser.ParseFrom(body)) != expected)
                throw new InvalidDataException("A journal record differs.");
        }
        if (await stream.ReadAsync(prefix.AsMemory(0, 1), token) != 0)
            throw new InvalidDataException("Unexpected trailing journal data.");
    }

    private static async Task<BasicGetResult> PullAsync(IChannel consumer, string queue, CancellationToken token) =>
        await consumer.BasicGetAsync(queue, autoAck: false, cancellationToken: token)
        ?? throw new InvalidDataException("Expected a ready message.");
}
