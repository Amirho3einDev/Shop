using KShop.Domain.Entities;
using KShop.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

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
			db.Users.Add(new User() { UserName = "Admin", Role = "Administartor", PasswordHash = EncodeSHA256("1234") });
			db.Users.Add(new User() { UserName = "CustomerUser", Role = "Customer", PasswordHash = EncodeSHA256("4321"), CustomerId = 1 });
		}

		await db.SaveChangesAsync(cancellationToken);
	}

	public static string EncodeSHA256(string input)
	{
		var inputBytes = Encoding.UTF8.GetBytes(input);
		var inputHash = SHA256.HashData(inputBytes);
		return Convert.ToHexString(inputHash);
	}
}
