using KShop.Domain.Entities;

namespace KShop.Domain.Interfaces;

public interface ICurrentUserService
{
	Task<User?> GetCurrentUserAsync();
}
