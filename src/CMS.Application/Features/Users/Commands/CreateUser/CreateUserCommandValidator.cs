using CMS.Domain.Enums;
using FluentValidation;

namespace CMS.Application.Features.Users.Commands.CreateUser;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
	public CreateUserCommandValidator()
	{
		RuleFor(x => x.Email)
			.NotEmpty().EmailAddress();

		RuleFor(x => x.Password)
			.NotEmpty().MinimumLength(8);

		RuleFor(x => x.DisplayName)
			.NotEmpty().MaximumLength(200);

		RuleFor(x => x.Role)
			.IsInEnum();
	}
}
