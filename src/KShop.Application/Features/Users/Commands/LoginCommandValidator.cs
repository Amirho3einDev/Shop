using FluentValidation;
using KShop.Application.Features.Users.Queries;
using MediatR; 

namespace KShop.Application.Features.Users.Commands;

public sealed class LoginCommandValidator : AbstractValidator<LoginQuery>
{
	public LoginCommandValidator()
	{
		RuleFor(x => x.Username).NotEmpty();
		RuleFor(x => x.Password).NotEmpty();
	}
}
