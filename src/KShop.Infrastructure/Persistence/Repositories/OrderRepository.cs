using EFCore.BulkExtensions;
using KShop.Domain.Entities;
using KShop.Domain.Interfaces;
using KShop.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace KShop.Infrastructure.Persistence.Repositories;

public sealed class OrderRepository : IOrderRepository
{
	private readonly ShopDbContext _context;

	public OrderRepository(ShopDbContext context)
	{
		_context = context;
	}

	public Task<Order?> GetByIdAsync(long id, bool asNoTracking = false)
	{
		var query = _context.Orders.AsQueryable();
		if (asNoTracking)
			query = query.AsNoTracking();

		return query.FirstOrDefaultAsync(o => o.Id == id);
	}

	public Task<Order?> GetAggregateById(long id)
	{
		var query = _context.Orders
			.Include(o => o.Items).ThenInclude(x=>x.Product)
			.Include(x=>x.Customer); 
		return query.FirstOrDefaultAsync(o => o.Id == id);
	}

	public async Task AddAsync(Order order)
	{
		await _context.Orders.AddAsync(order);
	}

	public async Task BulkInsertAsync(List<Order> orders)
	{
		await _context.BulkInsertAsync(orders);
	}

	public void Remove(Order order)
	{
		_context.Orders.Remove(order); 
	}
}
