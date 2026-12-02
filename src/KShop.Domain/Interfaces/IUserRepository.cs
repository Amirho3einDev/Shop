using KShop.Domain.Entities;

namespace KShop.Domain.Interfaces; 
public interface IUserRepository
{
	Task<User?> GetUserByUsernameAsync(string username);
}
 