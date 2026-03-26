namespace EasyJet.Infrastructure.RabbitMQ.EventHandlers;

using EasyJet.Application.Orders.Events;
using EasyJet.Infrastructure.RabbitMQ.Models;

internal sealed class OrderCreatedHandler(IBus bus, ILogger<OrderCreatedHandler> logger) : INotificationHandler<OrderCreated>
{
    public async Task Handle(OrderCreated request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Publishing order created for {Name}", request.Name);

        // QUEUE: nadanie bezpośrednio do konkretnej kolejki (point-to-point)
        await bus.SendReceive.SendAsync(
            queue: "orders.queue",
            message: new OrderCreatedQueueRequest { Name = request.Name },
            cancellationToken: cancellationToken);

        // TOPIC: nadanie na exchange z filtrem topic (publish/subscribe)
        await bus.PubSub.PublishAsync(
            message: new OrderCreatedTopicRequest { Name = request.Name },
            configure: cfg => cfg.WithTopic("order.created"),
            cancellationToken: cancellationToken);
    }
}
