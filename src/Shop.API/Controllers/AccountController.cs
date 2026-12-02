using KShop.Application.Features.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;

namespace KShop.API.Controllers
{
  
	public sealed class AccountController : BaseController
	{
		private readonly ISender _sender;

		public AccountController(ISender sender)
		{
			_sender = sender;
		}

		[AllowAnonymous]
		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginQuery request, CancellationToken cancellationToken)
		{
			var result = await _sender.Send(request, cancellationToken);
			return Ok(result);
		}
	}
}
