using KShop.Application.Features.Orders.Commands.BulkInsertOrders;
using KShop.Application.Features.Orders.Commands.ChangeOrderStatus;
using KShop.Application.Features.Orders.Commands.CreateOrder;
using KShop.Application.Features.Orders.Commands.DeleteOrder;
using KShop.Application.Features.Orders.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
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
		return Ok(new { id });
	}

	[HttpGet("{id:long}")]
	public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
	{
		var order = await _sender.Send(new GetOrderByIdQuery() { OrderId = id }, cancellationToken);
		return Ok(order);
	}

	//[HttpGet]
	//public async Task<IActionResult> Search(
	//	[FromQuery] Guid? customerId,
	//	[FromQuery] OrderStatus? status,
	//	[FromQuery] DateTime? fromUtc,
	//	[FromQuery] DateTime? toUtc,
	//	[FromQuery] int page = 1,
	//	[FromQuery] int pageSize = 20,
	//	CancellationToken cancellationToken = default)
	//{
	//	var result = await _sender.Send(
	//		new SearchOrdersQuery(customerId, status, fromUtc, toUtc, page, pageSize),
	//		cancellationToken);
	//	return Ok(result);
	//}

	[HttpPatch("changestatus/{id:long}")]
	public async Task<IActionResult> ChangeStatus(long id, [FromBody] ChangeOrderStatusCommand request, CancellationToken cancellationToken)
	{
		await _sender.Send(request, cancellationToken);
		return NoContent();
	}


	[Authorize(Roles = "Admin")]
	[HttpDelete("{id:long}")]
	public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
	{
		await _sender.Send(new DeleteOrderCommand(id), cancellationToken);
		return NoContent();
	}

	[Authorize(Roles = "Admin")]
	[HttpPost("bulk")]
	public async Task<IActionResult> BulkInsert([FromBody] List<BulkOrderRequest> orders)
	{
		var ids = await _sender.Send(new BulkInsertOrdersCommand() { Orders = orders });
		return Ok(new { ids });
	}

}
