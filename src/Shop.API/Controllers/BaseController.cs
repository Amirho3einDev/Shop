using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KShop.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class BaseController : Controller
	{ 

	}
}
