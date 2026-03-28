using FluentValidation;

namespace CMS.Application.Features.ContentBlocks.Commands.BulkUpsertContentBlocks;

public class BulkUpsertContentBlocksCommandValidator : AbstractValidator<BulkUpsertContentBlocksCommand>
{
	public BulkUpsertContentBlocksCommandValidator()
	{
		RuleFor(x => x.SectionId).NotEmpty();
		RuleFor(x => x.LanguageCode).NotEmpty().MaximumLength(10);
		RuleFor(x => x.Blocks).NotNull();
	}
}
