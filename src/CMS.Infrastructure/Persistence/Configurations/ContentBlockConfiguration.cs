using CMS.Domain.Entities;
using CMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CMS.Infrastructure.Persistence.Configurations;

public class ContentBlockConfiguration : IEntityTypeConfiguration<ContentBlock>
{
	public void Configure(EntityTypeBuilder<ContentBlock> builder)
	{
		builder.HasKey(cb => cb.Id);

		builder.Property(cb => cb.LanguageCode).HasMaxLength(10).IsRequired();
		builder.Property(cb => cb.Key).HasMaxLength(100).IsRequired();
		builder.Property(cb => cb.Value); // nvarchar(max) — no length cap
		builder.Property(cb => cb.ContentType)
			.HasConversion<string>()
			.HasMaxLength(50)
			.IsRequired();

		// Composite unique: one value per key per language per section
		builder.HasIndex(cb => new { cb.SectionId, cb.LanguageCode, cb.Key }).IsUnique();

		builder.HasOne(cb => cb.LastModifiedBy)
			.WithMany()
			.HasForeignKey(cb => cb.LastModifiedByUserId)
			.OnDelete(DeleteBehavior.NoAction);
	}
}
