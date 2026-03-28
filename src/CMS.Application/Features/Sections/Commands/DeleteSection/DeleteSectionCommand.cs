using MediatR;

namespace CMS.Application.Features.Sections.Commands.DeleteSection;

public record DeleteSectionCommand(Guid Id) : IRequest;
