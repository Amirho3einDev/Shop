using KShop.Domain.Entities;

namespace KShop.Domain.Interfaces;

public interface IOrderRepository
{
	Task<Order?> GetByIdAsync(long id, bool asNoTracking = false);
	Task<Order?> GetAggregateById(long id);
	Task AddAsync(Order order);
	Task BulkInsertAsync(List<Order> orders);
	void Remove(Order order); 
}
