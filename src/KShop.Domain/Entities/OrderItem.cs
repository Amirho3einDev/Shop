using KShop.Domain.Common;

namespace KShop.Domain.Entities;

public class OrderItem : BaseEntity
{
	public long OrderId { get;  set; }
	public long ProductId { get; set; }
	public int Quantity { get; set; }
	public decimal UnitPrice { get; set; }
	public decimal LineTotal { get; set; }

	public Order? Order { get; set; }
	public Product? Product { get; set; }
}