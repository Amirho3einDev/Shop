using KShop.Domain.Entities;
using MediatR;

namespace KShop.Application.Features.Orders.Commands.ChangeOrderStatus;

public class ChangeOrderStatusCommand : IRequest
{
	public long OrderId { get; set; }
	public OrderStatus Status { get; set; }
}