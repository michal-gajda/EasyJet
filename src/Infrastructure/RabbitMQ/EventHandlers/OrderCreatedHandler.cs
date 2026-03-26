namespace EasyJet.Infrastructure.RabbitMQ.EventHandlers;

using EasyJet.Application.Orders.Events;
using EasyJet.Infrastructure.RabbitMQ.Models;

internal sealed class OrderCreatedHandler(IBus bus, ILogger<OrderCreatedHandler> logger) : INotificationHandler<OrderCreated>
{
    public async Task Handle(OrderCreated request, CancellationToken cancellationToken)
    {
        var message = new OrderCreatedRequest
        {
            Name = request.Name,
        };

        logger.LogInformation("Publishing order created message for {Name}", message.Name);

        await bus.PubSub.PublishAsync(message, cancellationToken);
    }
}
