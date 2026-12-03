using KShop.Domain.Entities;

namespace KShop.Application.Features.Orders.DTOs;

public class OrderSummaryDto
{
	public long Id { get; init; }
	public long CustomerId { get; init; }
	public OrderStatus Status { get; init; }
	public DateTime? CreatedDate { get; init; }
	public decimal TotalAmount { get; init; }
	public int ItemCount { get; init; }
}