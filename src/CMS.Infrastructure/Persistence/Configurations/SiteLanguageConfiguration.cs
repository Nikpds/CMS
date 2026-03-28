using CMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CMS.Infrastructure.Persistence.Configurations;

public class SiteLanguageConfiguration : IEntityTypeConfiguration<SiteLanguage>
{
	public void Configure(EntityTypeBuilder<SiteLanguage> builder)
	{
		builder.HasKey(l => l.Id);

		builder.Property(l => l.LanguageCode).HasMaxLength(10).IsRequired();
		builder.Property(l => l.Label).HasMaxLength(50).IsRequired();

		builder.HasIndex(l => new { l.SiteId, l.LanguageCode }).IsUnique();
	}
}
