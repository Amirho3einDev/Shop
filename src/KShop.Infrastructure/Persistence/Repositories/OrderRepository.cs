using EFCore.BulkExtensions;
using KShop.Application.Core.DTOs;
using KShop.Application.Features.Orders.DTOs;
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
			.Include(o => o.Items).ThenInclude(x => x.Product)
			.Include(x => x.Customer);
		return query.FirstOrDefaultAsync(o => o.Id == id);
	}

	public async Task<PagedResult<OrderSummaryDto>> SearchAsync(long? customerId, OrderStatus? status, DateTime? from, DateTime? to, int page, int pageSize)
	{
		var query = _context.Orders.AsNoTracking().AsQueryable();

		if (customerId.HasValue)
			query = query.Where(o => o.CustomerId == customerId.Value);

		if (status.HasValue)
		{
			query = query.Where(o => o.Status == status.Value);
		}

		if (from.HasValue)
		{
			query = query.Where(o => o.CreatedAt >= from.Value);
		}

		if (to.HasValue)
		{
			query = query.Where(o => o.CreatedAt <= to.Value);
		}

		var total = await query.CountAsync();
		var items = await query
			.OrderByDescending(o => o.CreatedAt)
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.Select(o => new OrderSummaryDto
			{
				Id = o.Id,
				CustomerId = o.CustomerId,
				Status = o.Status,
				CreatedDate = o.CreatedAt,
				TotalAmount = o.TotalAmount,
				ItemCount = o.Items.Count
			})
			.ToListAsync();

		return new PagedResult<OrderSummaryDto>
		{
			Items = items,
			Page = page,
			PageSize = pageSize,
			TotalCount = total
		};
	}


	public async Task AddAsync(Order order)
	{
		order.CreatedAt = DateTime.Now;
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
