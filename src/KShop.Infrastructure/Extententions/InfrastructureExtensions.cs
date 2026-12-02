using KShop.Application.Services;
using KShop.Domain.Interfaces;
using KShop.Infrastructure.Persistence.Context;
using KShop.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace KShop.Infrastructure.Extententions;

public static class InfrastructureExtensions
{
	public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddDbContext<ShopDbContext>(opt => opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

		services.AddScoped<IUserRepository, UserRepository>();
		services.AddSingleton<IJwtTokenService, JwtTokenService>();

		services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = false,
			ValidateAudience = false,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Auth:JwtKey"]))
		};
	});

		services.AddAuthorization();
		return services;
	}
}
