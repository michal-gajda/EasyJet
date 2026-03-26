namespace EasyJet.WebApi.Models;

public sealed record class CreateOrderRequest
{
    public required string Name { get; init; }
}
