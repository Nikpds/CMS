namespace CMS.Domain.Exceptions;

public class ForbiddenException : DomainException
{
	public ForbiddenException(string? message = null)
		: base(message ?? "You do not have permission to perform this action.") { }
}
