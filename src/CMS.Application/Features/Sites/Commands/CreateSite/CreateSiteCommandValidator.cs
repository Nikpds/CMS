using FluentValidation;

namespace CMS.Application.Features.Sites.Commands.CreateSite;

public class CreateSiteCommandValidator : AbstractValidator<CreateSiteCommand>
{
	public CreateSiteCommandValidator()
	{
		RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
		RuleFor(x => x.Slug)
			.NotEmpty()
			.MaximumLength(100)
			.Matches("^[a-z0-9-]+$").WithMessage("Slug may only contain lowercase letters, numbers and hyphens.");
		RuleFor(x => x.DefaultLanguage).NotEmpty().MaximumLength(10);
	}
}
