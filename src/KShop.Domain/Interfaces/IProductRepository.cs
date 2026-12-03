using KShop.Domain.Entities;

namespace KShop.Domain.Interfaces;

public interface IProductRepository
{
	Task<List<Product>> GetByIdsAsync(List<long> ids);
}
