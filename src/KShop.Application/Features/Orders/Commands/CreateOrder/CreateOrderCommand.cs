using KShop.Application.Features.Orders.DTOs;
using MediatR;

namespace KShop.Application.Features.Orders.Commands.CreateOrder; 
public class CreateOrderCommand : IRequest<long>
{
	public long CustomerId { get; set; }
	public List<CreateOrderItemRequest> Items { get; set; }
}

