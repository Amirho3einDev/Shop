using FluentValidation;

namespace KShop.API.Middlewares
{
	public class ExceptionHandlerMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<ExceptionHandlerMiddleware> _logger;

		public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
		{
			_next = next;
			_logger = logger;
		}

		public async Task Invoke(HttpContext context)
		{
			try
			{
				await _next(context);
			}
			catch (ValidationException ex)
			{ 

				context.Response.StatusCode = 400;
				context.Response.ContentType = "application/json";

				var response = new
				{
					Success = false,
					Error = ex.Message
				};

				await context.Response.WriteAsJsonAsync(response);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "An exception Accord");

				context.Response.StatusCode = 500;
				context.Response.ContentType = "application/json";

				var response = new
				{
					Success = false,
					Error = ex.Message
				};

				await context.Response.WriteAsJsonAsync(response);
			}
		}
	}

}
