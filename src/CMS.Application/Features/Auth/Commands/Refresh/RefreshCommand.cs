using CMS.Application.Features.Auth.DTOs;
using MediatR;

namespace CMS.Application.Features.Auth.Commands.Refresh;

public record RefreshCommand(string RawToken) : IRequest<LoginResponseDto>;
