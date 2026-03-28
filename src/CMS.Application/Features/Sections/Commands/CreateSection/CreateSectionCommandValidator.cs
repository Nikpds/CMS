using FluentValidation;

namespace CMS.Application.Features.Sections.Commands.CreateSection;

public class CreateSectionCommandValidator : AbstractValidator<CreateSectionCommand>
{
	public CreateSectionCommandValidator()
	{
		RuleFor(x => x.PageId).NotEmpty();
		RuleFor(x => x.Key).NotEmpty().MaximumLength(100);
		RuleFor(x => x.Label).NotEmpty().MaximumLength(200);
	}
}
