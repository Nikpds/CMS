using CMS.Application.Features.Pages.DTOs;
using MediatR;

namespace CMS.Application.Features.Pages.Commands.CreatePage;

public record CreatePageCommand(Guid SiteId, string Slug, string Title, int SortOrder) : IRequest<PageDto>;
