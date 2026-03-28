using FluentValidation;

namespace CMS.Application.Features.Users.Commands.UpdateUser;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
	public UpdateUserCommandValidator()
	{
		RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(200);
		RuleFor(x => x.Role).IsInEnum();
	}
}
