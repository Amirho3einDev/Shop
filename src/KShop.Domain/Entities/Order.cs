using KShop.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace KShop.Domain.Entities;

public class Order : BaseEntity
{
	public long CustomerId { get; set; }
	public OrderStatus Status { get; set; }
	public decimal TotalAmount { get; set; }

	public Customer? Customer { get; set; }
	public List<OrderItem> Items { get; set; } = [];

	public void ChangeStatus(OrderStatus targetStatus, IReadOnlyDictionary<Guid, Product> productsById)
	{
		if (Status == targetStatus) 
			throw new ValidationException($"وضعیت جاری سفارش با وضعیت ارسالی یکسان است!"); 

		if (!IsAllowedTransition(Status, targetStatus)) 
			throw new ValidationException($"وضعیت مورد نظر مجاز نمی باشد!"); 
		 
		Status = targetStatus; 
	}

	 
	public static bool IsAllowedTransition(OrderStatus current, OrderStatus target) {

		var isValid = false; 
		switch (current, target)
		{
			case (OrderStatus.Pending, OrderStatus.Confirmed):
				isValid = true;
				break;

			case (OrderStatus.Confirmed, OrderStatus.Shipped):
				isValid = true;
				break;

			case (OrderStatus.Shipped, OrderStatus.Delivered):
				isValid = true;
				break;

			default:
				isValid = false;
				break;
		}
		return isValid; 
	}

public enum OrderStatus
{
	Pending = 0,
	Confirmed = 1,
	Shipped = 2,
	Delivered = 3
}
