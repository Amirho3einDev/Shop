namespace KShop.Application.Features.Orders.DTOs;

public class CreateOrderItemRequest
{
	public long ProductId { get; init; }
	public int Quantity { get; init; }
}
