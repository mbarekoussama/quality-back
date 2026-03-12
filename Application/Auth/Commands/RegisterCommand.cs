using MediatR;
using back.Application.Auth.DTOs;
using back.Domain.Enums;

namespace back.Application.Auth.Commands;

public record RegisterCommand(
    string    Nom,
    string    Prenom,
    string    Email,
    string    Password,
    string    OrganisationCode,
    string?   Fonction,
    RoleGlobal Role = RoleGlobal.UTILISATEUR
) : IRequest<LoginResponseDto>;
