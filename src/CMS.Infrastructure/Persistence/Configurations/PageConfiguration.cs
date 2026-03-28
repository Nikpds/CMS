using CMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CMS.Infrastructure.Persistence.Configurations;

public class PageConfiguration : IEntityTypeConfiguration<Page>
{
	public void Configure(EntityTypeBuilder<Page> builder)
	{
		builder.HasKey(p => p.Id);

		builder.Property(p => p.Slug).HasMaxLength(200).IsRequired();
		builder.Property(p => p.Title).HasMaxLength(300).IsRequired();

		builder.HasIndex(p => new { p.SiteId, p.Slug }).IsUnique();

		// Audit FK — no cascade to avoid multiple cascade paths
		builder.HasOne(p => p.LastModifiedBy)
			.WithMany()
			.HasForeignKey(p => p.LastModifiedByUserId)
			.OnDelete(DeleteBehavior.NoAction);

		builder.HasMany(p => p.Sections)
			.WithOne(s => s.Page)
			.HasForeignKey(s => s.PageId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}
