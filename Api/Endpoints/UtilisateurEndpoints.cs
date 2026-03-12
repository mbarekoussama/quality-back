using back.Application.Common.Interfaces;
using back.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace back.Api.Endpoints;

public static class UtilisateurEndpoints
{
    public static IEndpointRouteBuilder MapUtilisateurs(
        this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/utilisateurs").WithTags("Utilisateurs");

        // GET /api/utilisateurs?organisationId=
        g.MapGet("/", async (Guid organisationId, IApplicationDbContext db) =>
        {
            var users = await db.Utilisateurs
                .Where(u => u.OrganisationId == organisationId && u.Actif)
                .OrderBy(u => u.Nom)
                .Select(u => new
                {
                    id         = u.Id,
                    nom        = u.Nom,
                    prenom     = u.Prenom,
                    email      = u.Email,
                    fonction   = u.Fonction,
                    role       = u.RoleGlobal.ToString(),
                    initiales  = (u.Prenom.Length > 0 ? u.Prenom[0].ToString() : "")
                                + (u.Nom.Length > 0 ? u.Nom[0].ToString() : ""),
                    couleur    = u.RoleGlobal == RoleGlobal.ADMIN_ORG       ? "#1a5c38"
                               : u.RoleGlobal == RoleGlobal.RESPONSABLE_SMQ ? "#1a5c38"
                               : u.RoleGlobal == RoleGlobal.AUDITEUR        ? "#0f766e"
                               : "#2d7a4f"
                })
                .ToListAsync();

            return Results.Ok(users);
        })
        .WithSummary("Liste des utilisateurs actifs d'une organisation");

        return app;
    }
}
