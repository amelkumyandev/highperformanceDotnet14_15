using RabbitMQ.Client;
using RabbitMQ.Client.Events;

internal sealed record RetainedDelivery(ulong Tag, byte[] Body);

internal static class DeliveryProbe
{
    private const int MessageCount = 32;
    private static RetainedDelivery?[]? retained;

    internal static async Task HoldAsync(ushort prefetch)
    {
        await using var broker = await BrokerFixture.OpenAsync();
        await broker.StageAsync(MessageCount);
        IChannel receiver = broker.Receiver;
        await receiver.BasicQosAsync(0, prefetch, global: false);
        var owned = new RetainedDelivery?[prefetch];
        retained = owned;
        var complete = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int delivered = 0;
        var consumer = new AsyncEventingBasicConsumer(receiver);
        consumer.ReceivedAsync += (_, item) =>
        {
            try
            {
                BrokerFixture.CheckBody(item.Body, delivered);
                owned[delivered++] = new RetainedDelivery(item.DeliveryTag, item.Body.ToArray());
                if (delivered == prefetch)
                    complete.SetResult();
            }
            catch (Exception error)
            {
                complete.TrySetException(error);
            }
            return Task.CompletedTask;
        };
        string tag = await receiver.BasicConsumeAsync(broker.Queue, autoAck: false, consumer);
        try
        {
            await complete.Task.WaitAsync(TimeSpan.FromSeconds(15));
            int ready = MessageCount - prefetch;
            await broker.CheckReadyAsync(ready);
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
            Console.WriteLine($"READY PID {Environment.ProcessId} prefetch={prefetch} owned={delivered} ready={ready} payload={delivered * BrokerFixture.PayloadBytes}");
            Console.ReadLine();
        }
        finally
        {
            await receiver.BasicCancelAsync(tag);
            retained = null;
        }
        foreach (RetainedDelivery? item in owned)
            await receiver.BasicAckAsync(item!.Tag, multiple: false);
        for (int i = delivered; i < MessageCount; i++)
        {
            BasicGetResult next = await receiver.BasicGetAsync(broker.Queue, autoAck: false) ??
                throw new InvalidOperationException("An expected queued delivery was missing.");
            BrokerFixture.CheckBody(next.Body, i);
            await receiver.BasicAckAsync(next.DeliveryTag, multiple: false);
        }
        await broker.CheckReadyAsync(0);
        Console.WriteLine($"DRAINED {MessageCount} messages.");
    }
}
