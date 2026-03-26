namespace EasyJet.Infrastructure.RabbitMQ.Services;

using EasyJet.Infrastructure.RabbitMQ.Consumers;
using EasyJet.Infrastructure.RabbitMQ.Models;
using Microsoft.Extensions.Hosting;

internal sealed class AutoSubscriberService(IBus bus, OrderCreatedConsumer orderCreatedConsumer, ILogger<AutoSubscriberService> logger) : BackgroundService
{
    private IAsyncDisposable? subscription;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Starting EasyNetQ subscription for {MessageType}", nameof(OrderCreatedRequest));
        subscription = await bus.PubSub.SubscribeAsync<OrderCreatedRequest>(subscriptionId: "order-created", onMessage: message => orderCreatedConsumer.ConsumeAsync(message, stoppingToken), cancellationToken: stoppingToken);
        logger.LogInformation("EasyNetQ subscription started for {MessageType}", nameof(OrderCreatedRequest));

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
        if (this.subscription is not null)
        {
            logger.LogInformation("Stopping EasyNetQ auto-subscriber");
            await this.subscription.DisposeAsync();
            this.subscription = null;
        }

        await base.StopAsync(cancellationToken);
    }
}
