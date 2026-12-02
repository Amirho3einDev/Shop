using KShop.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KShop.Infrastructure.Extententions;

public static class InfrastructureExtensions
{
	public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddDbContext<ShopDbContext>(opt => opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
		 
		return services;
	}
}
