using KShop.Domain.Entities;
using KShop.Domain.Interfaces;
using KShop.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace KShop.Infrastructure.Persistence.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
	private readonly ShopDbContext _context;

	public CustomerRepository(ShopDbContext context)
	{
		_context = context;
	}

	public async Task<bool> ExistsAsync(long id)
	{
		return await _context.Customers.AsNoTracking().AnyAsync(c => c.Id == id);
	}
		

	public async Task<IReadOnlyList<Customer>> GetByIdsAsync(List<long> ids)
	{
		var idList = ids.Distinct().ToList();
		return await _context.Customers.AsNoTracking().Where(c => idList.Contains(c.Id)).ToListAsync();
	}
}