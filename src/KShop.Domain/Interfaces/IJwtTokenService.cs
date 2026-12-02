using KShop.Domain.Entities;

namespace KShop.Domain.Interfaces; 
public interface IJwtTokenService
{
	string CreateToken(User user);
}
