namespace back.Application.Auth.DTOs;

public record AuthUserDto(
    string Id,
    string Nom,
    string Prenom,
    string Initiales,
    string Email,
    string Role,
    string Couleur,
    string OrganisationId
);

public record LoginResponseDto(
    string Token,
    int    ExpiresIn,
    AuthUserDto User
);
