using KShop.Domain.Entities;
using KShop.Domain.Interfaces;
using KShop.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace KShop.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
	private readonly ShopDbContext _context;

	public UserRepository(ShopDbContext db)
	{
		_context = db;
	}

	Task<User?> IUserRepository.GetUserByUsernameAsync(string username)
	{
		return _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserName == username.Trim().ToLowerInvariant());
	}
}
