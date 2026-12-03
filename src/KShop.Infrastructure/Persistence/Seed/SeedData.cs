using KShop.Domain.Entities;
using KShop.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace KShop.Infrastructure.Persistence.Seed;

public static class SeedData
{  
	public static async Task EnsureSeededAsync(ShopDbContext db, CancellationToken cancellationToken = default)
	{
		if (!await db.Customers.AnyAsync(cancellationToken))
		{
			var customers = new List<Customer>();

			for (int i = 1; i <= 50; i++)
			{
				customers.Add(new Customer()
				{
					Email = $"user{i}@gmail.com",
					FullName = $"fullname{i}",
					Phone = $"phone{i}"
				});
			}
			await db.Customers.AddRangeAsync(customers, cancellationToken);
		}

		if (!await db.Products.AnyAsync(cancellationToken))
		{
			var products = new List<Product>();

			for (int i = 1; i <= 200; i++)
			{
				products.Add(new Product()
				{
					Name = $"Name{i}",
					Price = 10000 + i,
					StockQuantity = 50
				});
			}

			await db.Products.AddRangeAsync(products, cancellationToken);
		}

		if (!await db.Users.AnyAsync(cancellationToken))
		{ 
			db.Users.Add(new User() { UserName = "Admin", Role = "Administartor", PasswordHash = "" });
			db.Users.Add(new User() { UserName = "CustomerUser", Role = "Customer", PasswordHash = "", CustomerId = 1 });
		}

		await db.SaveChangesAsync(cancellationToken);
	}
}
