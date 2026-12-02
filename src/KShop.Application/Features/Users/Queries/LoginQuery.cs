using KShop.Application.Features.Users.DTOs;
using KShop.Domain.Common;
using MediatR;

namespace KShop.Application.Features.Users.Queries;

public class LoginQuery : IRequest<Result<LoginResponse>>
{
	public string Username { get; set; }
	public string Password { get; set; }
}
  
