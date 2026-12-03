using KShop.Domain.Entities;
using KShop.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace KShop.Infrastructure.Persistence.Context;

public sealed class ShopDbContext : DbContext, IUnitOfWork
{
	#region constructors
	public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options)
	{
	}
	#endregion


	#region entities
	public DbSet<Customer> Customers { get; set; }
	public DbSet<Product> Products { get; set; }
	public DbSet<Order> Orders { get; set; }
	public DbSet<OrderItem> OrderItems { get; set; }
	public DbSet<User> Users { get; set; }

	#endregion

	#region methods
	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);

		foreach (var item in modelBuilder.Model.GetEntityTypes())
		{
			modelBuilder.Entity(item.ClrType).Property<DateTime?>("CreatedDate").IsRequired(false);
			modelBuilder.Entity(item.ClrType).Property<DateTime?>("ModifiedDate").IsRequired(false);
		}
	}

	public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
	{
		SetShadowProperties(ChangeTracker);
		return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
	}

	private static void SetShadowProperties(ChangeTracker changeTracker)
	{
		var addedEntities = changeTracker.Entries().Where(c => c.State == EntityState.Added);
		var modifiedEntities = changeTracker.Entries().Where(c => c.State == EntityState.Modified);
		DateTime now = DateTime.Now;
		foreach (var item in addedEntities)
		{
			item.Property("CreatedDate").CurrentValue = now;
		}


		foreach (var item in modifiedEntities)
		{
			item.Property("ModifiedDate").CurrentValue = now;
		}
	}
	#endregion

}


