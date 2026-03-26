namespace EasyJet.Infrastructure.RabbitMQ.Models;

internal sealed record class OrderCreatedRequest
{
    public required string Name { get; init; }
}
