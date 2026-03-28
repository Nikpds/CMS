using CMS.Domain.Exceptions;

namespace CMS.UnitTests.Domain;

public class ExceptionTests
{
	[Fact]
	public void NotFoundException_FormatsMessage_WithEntityNameAndKey()
	{
		var id = Guid.NewGuid();
		var ex = new NotFoundException("Site", id);

		Assert.Contains("Site", ex.Message);
		Assert.Contains(id.ToString(), ex.Message);
	}

	[Fact]
	public void ForbiddenException_UsesDefaultMessage_WhenNoneProvided()
	{
		var ex = new ForbiddenException();

		Assert.NotEmpty(ex.Message);
	}

	[Fact]
	public void ForbiddenException_UsesCustomMessage_WhenProvided()
	{
		var ex = new ForbiddenException("Custom message");

		Assert.Equal("Custom message", ex.Message);
	}

	[Fact]
	public void ValidationException_StoresErrors_AsReadOnly()
	{
		var errors = new Dictionary<string, string[]>
		{
			["Name"] = ["Required", "Too short"],
			["Email"] = ["Invalid format"],
		};

		var ex = new ValidationException(errors);

		Assert.Equal("One or more validation errors occurred.", ex.Message);
		Assert.Equal(2, ex.Errors.Count);
		Assert.Equal(["Required", "Too short"], ex.Errors["Name"]);
	}

	[Fact]
	public void ValidationException_Errors_AreReadOnly()
	{
		var ex = new ValidationException(new Dictionary<string, string[]>());

		Assert.IsAssignableFrom<IReadOnlyDictionary<string, string[]>>(ex.Errors);
	}
}
