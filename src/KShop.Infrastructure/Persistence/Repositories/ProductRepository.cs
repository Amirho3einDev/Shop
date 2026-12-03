using KShop.Domain.Entities;
using KShop.Domain.Interfaces;
using KShop.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace KShop.Infrastructure.Persistence.Repositories;

public sealed class ProductRepository : IProductRepository
{
	private readonly ShopDbContext _context;

	public ProductRepository(ShopDbContext context)
	{
		_context = context;
	}

	public async Task<List<Product>> GetByIdsAsync(List<long> ids)
	{
		var idList = ids.Distinct().ToList();
		return await _context.Products.Where(p => idList.Contains(p.Id)).ToListAsync();
	}
}
