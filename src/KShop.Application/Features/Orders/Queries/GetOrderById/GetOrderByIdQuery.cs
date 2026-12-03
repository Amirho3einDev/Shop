using KShop.Application.Features.Orders.DTOs;
using MediatR;

namespace KShop.Application.Features.Orders.Commands.GetOrderById;
 

public class GetOrderByIdQuery: IRequest<OrderDto>
{
	public long OrderId { get; set; }
}