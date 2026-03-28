using CMS.Application.Features.Pages.DTOs;
using MediatR;

namespace CMS.Application.Features.Pages.Queries.GetPage;

public record GetPageQuery(Guid Id) : IRequest<PageDto>;
