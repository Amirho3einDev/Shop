using KShop.Application.Features.Users.DTOs;
using KShop.Application.Features.Users.Queries;
using KShop.Application.Helpers;
using KShop.Domain.Common;
using KShop.Domain.Interfaces;
using MediatR;

namespace KShop.Application.Features.Users.Commands;


public class LoginHandler : IRequestHandler<LoginQuery, Result<LoginResponse>>
{
	#region fields
	private readonly IUserRepository _userRepository;
	private readonly IJwtTokenService _jwtTokenService;

	#endregion

	#region constructor
	public LoginHandler(IUserRepository userRepository, IJwtTokenService jwtTokenService)
	{
		_userRepository = userRepository;
		_jwtTokenService = jwtTokenService;
	}
	#endregion

	#region handler
	public async Task<Result<LoginResponse>> Handle(LoginQuery request, CancellationToken cancellationToken)
	{

		var user = await _userRepository.GetUserByUsernameAsync(request.Username.Trim());

		var hashPassword = HashHelper.EncodeSHA256(request.Password);

		if (user is null || user.PasswordHash != hashPassword)
			return Result<LoginResponse>.Failure("نام کاربری و یا کلمه عبور صحیح نمی باشد!", 400);


		var result = new LoginResponse
		{
			AccessToken = _jwtTokenService.CreateToken(user),
			Username = user.UserName,
			Role = user.Role,
			CustomerId = user.CustomerId
		};

		return Result<LoginResponse>.Success(result);
	}
	#endregion

}
