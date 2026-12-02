using KShop.Domain.Common;

namespace KShop.Domain.Entities;

public class Order : BaseEntity
{
	public Guid CustomerId { get; set; }
	public OrderStatus Status { get; set; }
	public decimal TotalAmount { get; set; }

	public Customer? Customer { get; set; }
	public List<OrderItem> Items { get; set; } = [];

}

public enum OrderStatus
{
	Pending = 0,
	Confirmed = 1,
	Shipped = 2,
	Delivered = 3
}
