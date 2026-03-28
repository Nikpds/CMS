using CMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CMS.Infrastructure.Persistence.Configurations;

public class MediaAssetConfiguration : IEntityTypeConfiguration<MediaAsset>
{
	public void Configure(EntityTypeBuilder<MediaAsset> builder)
	{
		builder.HasKey(m => m.Id);

		builder.Property(m => m.FileName).HasMaxLength(500).IsRequired();
		builder.Property(m => m.MimeType).HasMaxLength(100).IsRequired();
		builder.Property(m => m.AltText).HasMaxLength(500);
		builder.Property(m => m.Data); // varbinary(max) — no length cap

		// Uploader FK — no cascade to avoid cycle through User
		builder.HasOne(m => m.UploadedBy)
			.WithMany()
			.HasForeignKey(m => m.UploadedByUserId)
			.OnDelete(DeleteBehavior.NoAction);
	}
}
