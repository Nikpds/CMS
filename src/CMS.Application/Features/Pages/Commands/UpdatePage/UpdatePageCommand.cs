using CMS.Application.Features.Pages.DTOs;
using MediatR;

namespace CMS.Application.Features.Pages.Commands.UpdatePage;

public record UpdatePageCommand(Guid Id, string Title, string Slug, int SortOrder, bool IsPublished) : IRequest<PageDto>;
