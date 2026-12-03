namespace KShop.Application.Features.Orders.DTOs;

public class BulkOrderRequest
{ 
	public List<CreateOrderItemRequest> Items { get; init; } = [];
}
