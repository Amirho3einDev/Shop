using KShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KShop.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
	public void Configure(EntityTypeBuilder<User> builder)
	{ 
		builder.HasKey(x => x.Id);
		builder.Property(x => x.UserName).HasMaxLength(256).IsRequired();
		builder.Property(x => x.PasswordHash).HasMaxLength(256).IsRequired();
		builder.Property(x => x.Role).HasMaxLength(32).IsRequired(); 

		builder.HasOne<Customer>()
			.WithMany()
			.HasForeignKey(x => x.CustomerId);
	}
}