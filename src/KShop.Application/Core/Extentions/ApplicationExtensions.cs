using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using KShop.Application.Core.Behavoirs;

namespace KShop.Application.Core.Extentions;

public static class ApplicationExtensions
{
	public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddMediatR(c =>
		{
			c.RegisterServicesFromAssemblyContaining(typeof(ApplicationExtensions));
			c.AddOpenBehavior(typeof(LoggingBehavior<,>));
			c.AddOpenBehavior(typeof(ValidationBehavior<,>));
		});

		services.AddValidatorsFromAssembly(typeof(ApplicationExtensions).Assembly);
		   
		return services;
	}
}
