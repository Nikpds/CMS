using FluentValidation;

namespace CMS.Application.Features.Pages.Commands.CreatePage;

public class CreatePageCommandValidator : AbstractValidator<CreatePageCommand>
{
	public CreatePageCommandValidator()
	{
		RuleFor(x => x.SiteId).NotEmpty();
		RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
		RuleFor(x => x.Slug).NotEmpty().MaximumLength(100);
	}
}
