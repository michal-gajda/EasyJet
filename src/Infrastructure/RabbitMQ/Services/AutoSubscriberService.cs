namespace EasyJet.Infrastructure.RabbitMQ.Services;

using EasyJet.Infrastructure.RabbitMQ.Consumers;
using EasyJet.Infrastructure.RabbitMQ.Models;
using Microsoft.Extensions.Hosting;

internal sealed class AutoSubscriberService(
    IBus bus,
    OrderCreatedQueueConsumer queueConsumer,
    OrderCreatedTopicConsumer topicConsumer,
    ILogger<AutoSubscriberService> logger) : BackgroundService
{
    private IAsyncDisposable? queueSubscription;
    private IAsyncDisposable? topicSubscription;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // QUEUE: odbiera wiadomości z konkretnej kolejki (point-to-point)
        logger.LogInformation("Starting [QUEUE orders.queue] subscription");
        queueSubscription = await bus.SendReceive.ReceiveAsync<OrderCreatedQueueRequest>(
            queue: "orders.queue",
            onMessage: msg => queueConsumer.ConsumeAsync(msg, stoppingToken),
            cancellationToken: stoppingToken);

        // TOPIC: odbiera wiadomości z exchange przez filtr topic (publish/subscribe)
        logger.LogInformation("Starting [TOPIC order.created] subscription");
        topicSubscription = await bus.PubSub.SubscribeAsync<OrderCreatedTopicRequest>(
            subscriptionId: "orders-topic-sub",
            onMessage: msg => topicConsumer.ConsumeAsync(msg, stoppingToken),
            configure: cfg => cfg.WithTopic("order.created"),
            cancellationToken: stoppingToken);

        logger.LogInformation("All subscriptions started");

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (queueSubscription is not null)
        {
            await queueSubscription.DisposeAsync();
            queueSubscription = null;
        }

        if (topicSubscription is not null)
        {
            await topicSubscription.DisposeAsync();
            topicSubscription = null;
        }

        await base.StopAsync(cancellationToken);
    }
}
