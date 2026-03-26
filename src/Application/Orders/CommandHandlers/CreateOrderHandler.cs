namespace EasyJet.Application.Orders.CommandHandlers;

using EasyJet.Application.Orders.Commands;
using EasyJet.Application.Orders.Events;

internal sealed class CreateOrderHandler(IMediator mediator) : IRequestHandler<CreateOrder>
{
    public async Task Handle(CreateOrder request, CancellationToken cancellationToken)
    {
        var @event = new OrderCreated
        {
            Name = request.Name,
        };

        await mediator.Publish(@event, cancellationToken);
    }
}
