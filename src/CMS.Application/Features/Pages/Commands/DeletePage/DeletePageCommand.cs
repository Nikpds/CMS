using MediatR;

namespace CMS.Application.Features.Pages.Commands.DeletePage;

public record DeletePageCommand(Guid Id) : IRequest;
