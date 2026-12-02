using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MySampleProj.Application.Core.Behavoirs;

namespace MySampleProj.Application.Core.Extentions;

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
