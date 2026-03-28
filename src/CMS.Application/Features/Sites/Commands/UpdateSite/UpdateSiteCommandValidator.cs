using FluentValidation;

namespace CMS.Application.Features.Sites.Commands.UpdateSite;

public class UpdateSiteCommandValidator : AbstractValidator<UpdateSiteCommand>
{
	public UpdateSiteCommandValidator()
	{
		RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
		RuleFor(x => x.DefaultLanguage).NotEmpty().MaximumLength(10);
	}
}
