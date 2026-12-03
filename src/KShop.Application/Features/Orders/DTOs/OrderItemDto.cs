namespace KShop.Application.Features.Orders.DTOs;

public sealed class OrderItemDto
{
	public long ProductId { get; init; }
	public string ProductName { get; init; }
	public int Quantity { get; init; }
	public decimal UnitPrice { get; init; }
	public decimal LineTotal { get; init; }
}
