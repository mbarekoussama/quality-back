using MediatR;
using back.Application.Auth.DTOs;

namespace back.Application.Auth.Commands;

public record LoginCommand(string Email, string Password)
    : IRequest<LoginResponseDto>;
