using KShop.Domain.Entities;
using KShop.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace KShop.Infrastructure.Services;

public sealed class CurrentUserService : ICurrentUserService
{
	private readonly IHttpContextAccessor _httpContextAccessor;
	private readonly IUserRepository _userRepository;

	public CurrentUserService(IHttpContextAccessor httpContextAccessor,IUserRepository userRepository)
	{
		_httpContextAccessor = httpContextAccessor;
		_userRepository = userRepository;
	}
	 

	public async Task<User?> GetCurrentUserAsync()
	{
		var principal = _httpContextAccessor.HttpContext?.User;
		if (principal?.Identity?.IsAuthenticated != true) 
			return null; 

		var userName = principal.FindFirstValue(ClaimTypes.NameIdentifier);
		 
		var user = await _userRepository.GetUserByUsernameAsync(userName);
		return user;
	}
	 
}