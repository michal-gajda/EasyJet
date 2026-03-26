namespace EasyJet.Infrastructure.RabbitMQ.Models;

internal sealed record class OrderCreatedQueueRequest
{
    public required string Name { get; init; }
}
