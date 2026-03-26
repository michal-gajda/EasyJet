namespace EasyJet.Application.Orders.Commands;

public sealed record class CreateOrder : IRequest
{
    public required string Name { get; init; }
}
