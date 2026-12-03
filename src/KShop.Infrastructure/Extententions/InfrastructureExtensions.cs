using KShop.Application.Services;
using KShop.Domain.Interfaces;
using KShop.Infrastructure.Persistence.Context;
using KShop.Infrastructure.Persistence.Repositories;
using KShop.Infrastructure.Persistence.Seed;
using KShop.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Sinks.MSSqlServer;
using System.Text;

namespace KShop.Infrastructure.Extententions;

public static class InfrastructureExtensions
{
	public static WebApplicationBuilder AddInfrastructure(this WebApplicationBuilder builder, IConfiguration configuration)
	{
		var connectionString = configuration.GetConnectionString("DefaultConnection");

		
		 
		var sinkOptions = new MSSqlServerSinkOptions
		{
			TableName = "Logs",
			SchemaName = "dbo",
			AutoCreateSqlTable = true,
			BatchPostingLimit = 1,
			BatchPeriod = TimeSpan.FromSeconds(5)
		};

		var columnOptions = new ColumnOptions();

		Log.Logger = new LoggerConfiguration()
			.MinimumLevel.Information() 
			.WriteTo.MSSqlServer(
				connectionString: connectionString,
				sinkOptions: sinkOptions,
				columnOptions: columnOptions)
			.WriteTo.Console()
			.CreateLogger();
	 
		builder.Host.UseSerilog();

		builder.Services.AddDbContext<ShopDbContext>(opt => opt.UseSqlServer(connectionString));
		  
		builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ShopDbContext>());
		builder.Services.AddScoped<IOrderRepository, OrderRepository>(); 
		builder.Services.AddScoped<IProductRepository, ProductRepository>();
		builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
		builder.Services.AddScoped<IUserRepository, UserRepository>(); 
		builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();
		builder.Services.AddHttpContextAccessor();
		builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();



		builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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

		builder.Services.AddAuthorization();
		return builder;
	}

	public static async Task<WebApplication> AddInfrastructure(this WebApplication app, IConfiguration configuration)
	{
		using (var scope = app.Services.CreateScope())
		{
			var context = scope.ServiceProvider.GetRequiredService<ShopDbContext>();
			var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
			for (var attempt = 1; attempt <= 3; attempt++)
			{
				try
				{
					await context.Database.MigrateAsync();
					await SeedData.EnsureSeededAsync(context);
					break;
				}
				catch (Exception ex)  
				{
					logger.LogError(ex, "Database Error. Retrying...", attempt);
					await Task.Delay(TimeSpan.FromSeconds(3));
				}
			}
		}
		return app;
	}

}
