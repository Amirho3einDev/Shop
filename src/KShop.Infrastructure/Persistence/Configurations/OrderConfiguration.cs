using KShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KShop.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
	public void Configure(EntityTypeBuilder<Order> builder)
	{ 
		builder.HasKey(x => x.Id); 

		builder.HasOne(x => x.Customer)
			.WithMany()
			.HasForeignKey(x => x.CustomerId);

		builder.HasMany(x => x.Items)
			.WithOne(x => x.Order)
			.HasForeignKey(x => x.OrderId); 
	}
}
