namespace EasyJet.Infrastructure.RabbitMQ.Models;

internal sealed record class OrderCreatedTopicRequest
{
    public required string Name { get; init; }
}
