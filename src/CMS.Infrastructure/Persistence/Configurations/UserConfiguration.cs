using CMS.Domain.Entities;
using CMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CMS.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
	public void Configure(EntityTypeBuilder<User> builder)
	{
		builder.HasKey(u => u.Id);

		builder.Property(u => u.Email).HasMaxLength(320).IsRequired();
		builder.Property(u => u.PasswordHash).HasMaxLength(500).IsRequired();
		builder.Property(u => u.DisplayName).HasMaxLength(200).IsRequired();
		builder.Property(u => u.Role)
			.HasConversion<string>()
			.HasMaxLength(50)
			.IsRequired();

		builder.Property(u => u.RefreshTokenHash).HasMaxLength(128);

		builder.HasIndex(u => u.Email).IsUnique();
		builder.HasIndex(u => u.RefreshTokenHash);
	}
}
