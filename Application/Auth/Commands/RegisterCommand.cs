using MediatR;
using back.Application.Auth.DTOs;
using back.Domain.Enums;

namespace back.Application.Auth.Commands;

public record RegisterCommand(
    string    Nom,
    string    Prenom,
    string    Email,
    string    Password,
    string    OrganisationName,
    string    OrganisationCode,
    RoleGlobal Role = RoleGlobal.UTILISATEUR
) : IRequest<LoginResponseDto>;
