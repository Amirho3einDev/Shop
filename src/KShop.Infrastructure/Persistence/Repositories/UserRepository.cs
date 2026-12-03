using KShop.Domain.Entities;
using KShop.Domain.Interfaces;
using KShop.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace KShop.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
	private readonly ShopDbContext _context;

	public UserRepository(ShopDbContext context)
	{
		_context = context;
	}

	public async Task<User?> GetUserByUsernameAsync(string username)
	{
		return await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserName == username.Trim().ToLowerInvariant());
	}
}
