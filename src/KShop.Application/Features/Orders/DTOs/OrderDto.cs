using KShop.Domain.Entities;

namespace KShop.Application.Features.Orders.DTOs;

public sealed class OrderDto
{
	public long Id { get; init; }
	public long CustomerId { get; init; }
	public string CustomerName { get; init; }
	public OrderStatus Status { get; init; } 
	public decimal TotalAmount { get; init; }
	public List<OrderItemDto> Items { get; init; }
}
