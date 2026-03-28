using CMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CMS.Infrastructure.Persistence.Configurations;

public class SectionConfiguration : IEntityTypeConfiguration<Section>
{
	public void Configure(EntityTypeBuilder<Section> builder)
	{
		builder.HasKey(s => s.Id);

		builder.Property(s => s.Key).HasMaxLength(100).IsRequired();
		builder.Property(s => s.Label).HasMaxLength(200).IsRequired();

		builder.HasIndex(s => new { s.PageId, s.Key }).IsUnique();

		builder.HasOne(s => s.LastModifiedBy)
			.WithMany()
			.HasForeignKey(s => s.LastModifiedByUserId)
			.OnDelete(DeleteBehavior.NoAction);

		builder.HasMany(s => s.ContentBlocks)
			.WithOne(cb => cb.Section)
			.HasForeignKey(cb => cb.SectionId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}
