using KShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KShop.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
	public void Configure(EntityTypeBuilder<Customer> builder)
	{ 
		builder.HasKey(x => x.Id);
		builder.Property(x => x.FullName).HasMaxLength(200).IsRequired();
		builder.Property(x => x.Email).HasMaxLength(256).IsRequired();
		builder.Property(x => x.Phone).HasMaxLength(32).IsRequired(); 
	}
}
