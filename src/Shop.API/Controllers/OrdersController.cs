using KShop.Application.Features.Orders.Commands.CreateOrder;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KShop.API.Controllers;

public class OrdersController : BaseController
{
	private readonly ISender _sender;

	public OrdersController(ISender sender)
	{
		_sender = sender;
	}

	[HttpPost]
	public async Task<IActionResult> Create([FromBody] CreateOrderCommand command, CancellationToken cancellationToken)
	{
		var id = await _sender.Send(command, cancellationToken);
		return Ok( new { id });
	}

}
