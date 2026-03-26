namespace EasyJet.Application.Orders.Events;

public sealed record class OrderCreated : INotification
{
    public required string Name { get; init; }
}
