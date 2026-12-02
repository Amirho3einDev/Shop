namespace KShop.Application.Features.Users.DTOs;

public sealed class LoginResponse
{
	public string AccessToken { get; init; }
	public string Username { get; init; }
	public string Role { get; init; }
	public long? CustomerId { get; init; }
}
