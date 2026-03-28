using MediatR;

namespace CMS.Application.Features.Media.Queries.GetMedia;

public record GetMediaQuery(Guid MediaId) : IRequest<(byte[] Data, string MimeType, string FileName)>;
