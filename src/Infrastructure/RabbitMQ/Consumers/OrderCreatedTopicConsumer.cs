namespace EasyJet.Infrastructure.RabbitMQ.Consumers;

using EasyJet.Infrastructure.RabbitMQ.Models;
using Microsoft.Extensions.Logging;

internal sealed class OrderCreatedTopicConsumer(ILogger<OrderCreatedTopicConsumer> logger)
{
    public Task ConsumeAsync(OrderCreatedTopicRequest message, CancellationToken cancellationToken)
    {
        logger.LogInformation("[TOPIC order.created] Received order for {Name}", message.Name);
        return Task.CompletedTask;
    }
}
