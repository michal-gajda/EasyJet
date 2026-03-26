namespace EasyJet.Infrastructure.RabbitMQ.Consumers;

using EasyJet.Infrastructure.RabbitMQ.Models;

internal sealed class OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger)
{
    public Task ConsumeAsync(OrderCreatedRequest message, CancellationToken cancellationToken)
    {
        logger.LogInformation("Consumed order created message for {Name}", message.Name);

        return Task.CompletedTask;
    }
}