using CMS.Application.Behaviors;
using CMS.Domain.Exceptions;
using FluentValidation;
using MediatR;

namespace CMS.UnitTests.Application.Behaviors;

public class ValidationPipelineBehaviorTests
{
	private record TestRequest(string Value, string Other = "") : IRequest<string>;

	private class AlwaysValidValidator : AbstractValidator<TestRequest>
	{
		public AlwaysValidValidator() => RuleFor(r => r.Value).NotEmpty();
	}

	private class AlwaysInvalidValidator : AbstractValidator<TestRequest>
	{
		public AlwaysInvalidValidator()
		{
			RuleFor(r => r.Value)
				.Must(_ => false).WithMessage("Value is invalid.");
		}
	}

	[Fact]
	public async Task Handle_NoValidators_CallsNext()
	{
		var behavior = new ValidationPipelineBehavior<TestRequest, string>(
			Enumerable.Empty<IValidator<TestRequest>>());

		var called = false;
		var result = await behavior.Handle(
			new TestRequest("hello"),
			ct => { called = true; return Task.FromResult("ok"); },
			default);

		Assert.True(called);
		Assert.Equal("ok", result);
	}

	[Fact]
	public async Task Handle_AllValidatorsPass_CallsNext()
	{
		var behavior = new ValidationPipelineBehavior<TestRequest, string>(
			[new AlwaysValidValidator()]);

		var result = await behavior.Handle(
			new TestRequest("hello"),
			_ => Task.FromResult("ok"),
			default);

		Assert.Equal("ok", result);
	}

	[Fact]
	public async Task Handle_ValidationFails_ThrowsValidationException()
	{
		var behavior = new ValidationPipelineBehavior<TestRequest, string>(
			[new AlwaysInvalidValidator()]);

		var ex = await Assert.ThrowsAsync<CMS.Domain.Exceptions.ValidationException>(
			() => behavior.Handle(
				new TestRequest("hello"),
				_ => Task.FromResult("ok"),
				default));

		Assert.True(ex.Errors.ContainsKey("Value"));
	}

	[Fact]
	public async Task Handle_MultipleErrors_GroupsByPropertyName()
	{
		var failingValidator = new MultiErrorValidator();
		var behavior = new ValidationPipelineBehavior<TestRequest, string>([failingValidator]);

		var ex = await Assert.ThrowsAsync<CMS.Domain.Exceptions.ValidationException>(
			() => behavior.Handle(new TestRequest("x"), _ => Task.FromResult("ok"), default));

		Assert.Equal(2, ex.Errors["Value"].Length);
		Assert.Single(ex.Errors["Other"]);
	}

	private class MultiErrorValidator : AbstractValidator<TestRequest>
	{
		public MultiErrorValidator()
		{
			RuleFor(r => r.Value).Must(_ => false).WithMessage("Error 1");
			RuleFor(r => r.Value).Must(_ => false).WithMessage("Error 2");
			RuleFor(r => r.Other).Must(_ => false).WithMessage("Error 3");
		}
	}
}
