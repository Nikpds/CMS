using CMS.Application.Features.Auth.DTOs;
using MediatR;

namespace CMS.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<LoginResponseDto>;
