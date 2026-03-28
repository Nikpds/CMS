using MediatR;

namespace CMS.Application.Features.Media.Commands.DeleteMedia;

public record DeleteMediaCommand(Guid MediaId) : IRequest;
