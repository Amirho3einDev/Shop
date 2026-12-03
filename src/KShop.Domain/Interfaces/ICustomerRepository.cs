namespace KShop.Domain.Interfaces;

public interface ICustomerRepository
{
	Task<bool> ExistsAsync(long id); 
}
