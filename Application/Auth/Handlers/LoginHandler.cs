using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using back.Application.Auth.Commands;
using back.Application.Auth.DTOs;
using back.Application.Common.Interfaces;
using back.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace back.Application.Auth.Handlers;

public class LoginHandler(IApplicationDbContext db, IConfiguration config)
    : IRequestHandler<LoginCommand, LoginResponseDto>
{
    public async Task<LoginResponseDto> Handle(LoginCommand request, CancellationToken ct)
    {
        var user = await db.Utilisateurs
            .Include(u => u.Organisation)
            .FirstOrDefaultAsync(u => u.Email == request.Email && u.Actif, ct)
            ?? throw new KeyNotFoundException("Email ou mot de passe incorrect");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.MotDePasseHash))
            throw new KeyNotFoundException("Email ou mot de passe incorrect");

        var expiryHours = config.GetValue<int>("Jwt:ExpiryHours", 24);

        var token = GenerateJwt(user, expiryHours);

        var roleLabel = user.RoleGlobal switch
        {
            RoleGlobal.ADMIN_ORG       => "Admin",
            RoleGlobal.RESPONSABLE_SMQ => "Responsable Qualité",
            RoleGlobal.AUDITEUR        => "Auditeur",
            _                          => "Utilisateur"
        };

        var couleur = user.RoleGlobal switch
        {
            RoleGlobal.ADMIN_ORG       => "#1a5c38",
            RoleGlobal.RESPONSABLE_SMQ => "#1a5c38",
            RoleGlobal.AUDITEUR        => "#0f766e",
            _                          => "#2d7a4f"
        };

        var initiales = $"{user.Prenom[0]}{user.Nom[0]}".ToUpper();

        var dto = new AuthUserDto(
            Id:             user.Id.ToString(),
            Nom:            user.Nom,
            Prenom:         user.Prenom,
            Initiales:      initiales,
            Email:          user.Email,
            Role:           roleLabel,
            Couleur:        couleur,
            OrganisationId: user.OrganisationId.ToString()
        );

        return new LoginResponseDto(token, expiryHours * 3600, dto);
    }

    private string GenerateJwt(back.Domain.Entities.Utilisateur user, int expiryHours)
    {
        var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,   user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("orgId",                       user.OrganisationId.ToString()),
            new Claim(ClaimTypes.Role,               user.RoleGlobal.ToString())
        };

        var token = new JwtSecurityToken(
            issuer:             config["Jwt:Issuer"],
            audience:           config["Jwt:Audience"],
            claims:             claims,
            expires:            DateTime.UtcNow.AddHours(expiryHours),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
