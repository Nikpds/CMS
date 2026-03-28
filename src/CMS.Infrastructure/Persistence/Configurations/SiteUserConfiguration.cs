using CMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CMS.Infrastructure.Persistence.Configurations;

public class SiteUserConfiguration : IEntityTypeConfiguration<SiteUser>
{
	public void Configure(EntityTypeBuilder<SiteUser> builder)
	{
		// Composite primary key
		builder.HasKey(su => new { su.UserId, su.SiteId });

		builder.HasOne(su => su.User)
			.WithMany(u => u.SiteUsers)
			.HasForeignKey(su => su.UserId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasOne(su => su.Site)
			.WithMany(s => s.SiteUsers)
			.HasForeignKey(su => su.SiteId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}
