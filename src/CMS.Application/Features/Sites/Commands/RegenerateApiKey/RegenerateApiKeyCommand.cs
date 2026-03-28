using CMS.Application.Features.Sites.DTOs;
using MediatR;

namespace CMS.Application.Features.Sites.Commands.RegenerateApiKey;

public record RegenerateApiKeyCommand(Guid SiteId) : IRequest<SiteDto>;
