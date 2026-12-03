using KShop.Application.Core.DTOs;
using KShop.Application.Features.Orders.DTOs;
using KShop.Domain.Entities;

namespace KShop.Domain.Interfaces;

public interface IOrderRepository
{
	Task<Order?> GetByIdAsync(long id, bool asNoTracking = false);
	Task<Order?> GetAggregateById(long id);
	Task<PagedResult<OrderSummaryDto>> SearchAsync(long? customerId, OrderStatus? status, DateTime? from, DateTime? to, int page, int pageSize);
	Task AddAsync(Order order);
	Task BulkInsertAsync(List<Order> orders);
	void Remove(Order order); 
}
