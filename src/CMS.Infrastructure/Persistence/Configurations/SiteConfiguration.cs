using CMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CMS.Infrastructure.Persistence.Configurations;

public class SiteConfiguration : IEntityTypeConfiguration<Site>
{
	public void Configure(EntityTypeBuilder<Site> builder)
	{
		builder.HasKey(s => s.Id);

		builder.Property(s => s.Name).HasMaxLength(200).IsRequired();
		builder.Property(s => s.Slug).HasMaxLength(100).IsRequired();
		builder.Property(s => s.ApiKey).HasMaxLength(64).IsRequired();
		builder.Property(s => s.DefaultLanguage).HasMaxLength(10).IsRequired();

		builder.HasIndex(s => s.Slug).IsUnique();
		builder.HasIndex(s => s.ApiKey).IsUnique();

		builder.HasMany(s => s.Languages)
			.WithOne(l => l.Site)
			.HasForeignKey(l => l.SiteId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasMany(s => s.Pages)
			.WithOne(p => p.Site)
			.HasForeignKey(p => p.SiteId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasMany(s => s.MediaAssets)
			.WithOne(m => m.Site)
			.HasForeignKey(m => m.SiteId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}
