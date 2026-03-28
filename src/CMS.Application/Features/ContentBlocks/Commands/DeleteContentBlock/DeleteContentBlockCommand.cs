using MediatR;

namespace CMS.Application.Features.ContentBlocks.Commands.DeleteContentBlock;

public record DeleteContentBlockCommand(Guid Id) : IRequest;
