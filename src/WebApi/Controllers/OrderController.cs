namespace EasyJet.WebApi.Controllers;

using EasyJet.Application.Orders.Commands;
using EasyJet.WebApi.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public sealed class OrderController(IMediator mediator) : ControllerBase
{
    [HttpPost(Name = "CreateOrder")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateOrder
        {
            Name = request.Name
        };

        await mediator.Send(command, cancellationToken);

        return Created();
    }
}
