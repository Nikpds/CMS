namespace CMS.Domain.Exceptions;

public class ValidationException : DomainException
{
	public IReadOnlyDictionary<string, string[]> Errors { get; }

	public ValidationException(IDictionary<string, string[]> errors)
		: base("One or more validation errors occurred.")
	{
		Errors = errors.AsReadOnly();
	}
}
