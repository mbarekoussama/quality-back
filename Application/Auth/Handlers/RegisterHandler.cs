using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using back.Application.Auth.Commands;
using back.Application.Auth.DTOs;
using back.Application.Common.Interfaces;
using back.Domain.Entities;
using back.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace back.Application.Auth.Handlers;

public class RegisterHandler(IApplicationDbContext db, IConfiguration config)
    : IRequestHandler<RegisterCommand, LoginResponseDto>
{
    public async Task<LoginResponseDto> Handle(RegisterCommand request, CancellationToken ct)
    {
        var organisationCode = request.OrganisationCode.Trim().ToUpper();
        var organisationName = request.OrganisationName.Trim();

        // Validate organisation by code and name
        var org = await db.Organisations.FirstOrDefaultAsync(
            o => o.Statut == StatutOrganisation.ACTIF && o.Code == organisationCode,
            ct)
            ?? throw new KeyNotFoundException($"Organisation avec le code \"{organisationCode}\" introuvable.");

        if (!string.Equals(org.Nom.Trim(), organisationName, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Le nom de l'organisation ne correspond pas au code fourni.");
        }

        // Duplicate email check
        if (await db.Utilisateurs.AnyAsync(u => u.Email == request.Email, ct))
            throw new InvalidOperationException("Cette adresse email est déjà utilisée.");

        var user = new Utilisateur
        {
            Id             = Guid.NewGuid(),
            OrganisationId = org.Id,
            Nom            = request.Nom,
            Prenom         = request.Prenom,
            Email          = request.Email,
            MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Fonction       = null,
            RoleGlobal     = request.Role,
            Actif          = true,
            DateCreation   = DateTime.UtcNow
        };

        db.Utilisateurs.Add(user);
        await db.SaveChangesAsync(ct);

        var expiryHours = config.GetValue<int>("Jwt:ExpiryHours", 24);
        var token       = GenerateJwt(user, expiryHours);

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

    private string GenerateJwt(Utilisateur user, int expiryHours)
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

        var tkn = new JwtSecurityToken(
            issuer:             config["Jwt:Issuer"],
            audience:           config["Jwt:Audience"],
            claims:             claims,
            expires:            DateTime.UtcNow.AddHours(expiryHours),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(tkn);
    }
}
