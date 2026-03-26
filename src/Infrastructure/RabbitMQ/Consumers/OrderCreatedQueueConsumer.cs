namespace EasyJet.Infrastructure.RabbitMQ.Consumers;

using EasyJet.Infrastructure.RabbitMQ.Models;
using Microsoft.Extensions.Logging;

internal sealed class OrderCreatedQueueConsumer(ILogger<OrderCreatedQueueConsumer> logger)
{
    public Task ConsumeAsync(OrderCreatedQueueRequest message, CancellationToken cancellationToken)
    {
        logger.LogInformation("[QUEUE orders.queue] Received order for {Name}", message.Name);
        return Task.CompletedTask;
    }
}
