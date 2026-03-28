using CMS.Domain.Entities;
using CMS.Domain.Enums;

namespace CMS.UnitTests.Domain;

public class EntityDefaultValueTests
{
	[Fact]
	public void Site_IsActive_DefaultsToTrue()
	{
		var site = new Site { Name = "Test", Slug = "test", ApiKey = "key", DefaultLanguage = "en" };

		Assert.True(site.IsActive);
	}

	[Fact]
	public void Site_Collections_AreInitializedEmpty()
	{
		var site = new Site { Name = "Test", Slug = "test", ApiKey = "key", DefaultLanguage = "en" };

		Assert.Empty(site.Languages);
		Assert.Empty(site.Pages);
		Assert.Empty(site.MediaAssets);
		Assert.Empty(site.SiteUsers);
	}

	[Fact]
	public void User_IsActive_DefaultsToTrue()
	{
		var user = new User
		{
			Email = "a@b.com",
			PasswordHash = "hash",
			DisplayName = "Alice",
			Role = Role.SiteAdmin,
		};

		Assert.True(user.IsActive);
	}

	[Fact]
	public void Page_IsPublished_DefaultsToFalse()
	{
		var page = new Page { SiteId = Guid.NewGuid(), Slug = "home", Title = "Home" };

		Assert.False(page.IsPublished);
	}

	[Fact]
	public void Page_SortOrder_DefaultsToZero()
	{
		var page = new Page { SiteId = Guid.NewGuid(), Slug = "home", Title = "Home" };

		Assert.Equal(0, page.SortOrder);
	}

	[Fact]
	public void ContentBlock_SortOrder_DefaultsToZero()
	{
		var block = new ContentBlock
		{
			SectionId = Guid.NewGuid(),
			LanguageCode = "en",
			Key = "title",
			ContentType = ContentType.Text,
		};

		Assert.Equal(0, block.SortOrder);
	}

	[Fact]
	public void AuditableEntity_LastModifiedByUserId_IsNullByDefault()
	{
		var page = new Page { SiteId = Guid.NewGuid(), Slug = "home", Title = "Home" };

		Assert.Null(page.LastModifiedByUserId);
	}
}
