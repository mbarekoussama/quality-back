using back.Application.Common.Interfaces;
using back.Domain.Entities;
using back.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using BCrypt.Net;

namespace back.Api.Endpoints;

public static class UtilisateurEndpoints
{
    public static IEndpointRouteBuilder MapUtilisateurs(
        this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/utilisateurs")
            .WithTags("Utilisateurs")
            .RequireAuthorization();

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
                    roleLabel  = RoleLabel(u.RoleGlobal),
                    organisationId   = u.OrganisationId,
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

        // GET /api/utilisateurs/me
        g.MapGet("/me", async (IApplicationDbContext db, ICurrentUserService currentUser) =>
        {
            if (string.IsNullOrWhiteSpace(currentUser.Email))
            {
                return Results.Unauthorized();
            }

            var me = await db.Utilisateurs
                .Where(u => u.Email == currentUser.Email && u.Actif)
                .Select(u => new
                {
                    id = u.Id,
                    nom = u.Nom,
                    prenom = u.Prenom,
                    email = u.Email,
                    role = u.RoleGlobal.ToString(),
                    roleLabel = RoleLabel(u.RoleGlobal),
                    organisationId = u.OrganisationId,
                    initiales = (u.Prenom.Length > 0 ? u.Prenom[0].ToString() : "")
                               + (u.Nom.Length > 0 ? u.Nom[0].ToString() : ""),
                    couleur = u.RoleGlobal == RoleGlobal.ADMIN_ORG       ? "#1a5c38"
                            : u.RoleGlobal == RoleGlobal.RESPONSABLE_SMQ ? "#1a5c38"
                            : u.RoleGlobal == RoleGlobal.AUDITEUR        ? "#0f766e"
                            : "#2d7a4f"
                })
                .FirstOrDefaultAsync();

            return me is null
                ? Results.NotFound(new { message = "Utilisateur introuvable." })
                : Results.Ok(me);
        })
        .WithSummary("Récupérer le profil de l'utilisateur connecté");

        // PUT /api/utilisateurs/me
        g.MapPut("/me", async (
            UpdateMyProfileRequest body,
            IApplicationDbContext db,
            ICurrentUserService currentUser) =>
        {
            if (string.IsNullOrWhiteSpace(currentUser.Email))
            {
                return Results.Unauthorized();
            }

            var me = await db.Utilisateurs.FirstOrDefaultAsync(
                u => u.Email == currentUser.Email && u.Actif);

            if (me is null)
            {
                return Results.NotFound(new { message = "Utilisateur introuvable." });
            }

            var newEmail = body.Email.Trim();
            var emailUsed = await db.Utilisateurs.AnyAsync(u =>
                u.Id != me.Id && u.Actif && u.Email.ToLower() == newEmail.ToLower());

            if (emailUsed)
            {
                return Results.Conflict(new { message = "Cette adresse email est déjà utilisée." });
            }

            me.Nom = body.Nom.Trim();
            me.Prenom = body.Prenom.Trim();
            me.Email = newEmail;

            await db.SaveChangesAsync();

            return Results.Ok(new
            {
                message = "Profil mis à jour.",
                user = new
                {
                    id = me.Id,
                    nom = me.Nom,
                    prenom = me.Prenom,
                    email = me.Email,
                    role = RoleLabel(me.RoleGlobal),
                    organisationId = me.OrganisationId,
                    initiales = (me.Prenom.Length > 0 ? me.Prenom[0].ToString() : "")
                               + (me.Nom.Length > 0 ? me.Nom[0].ToString() : ""),
                    couleur = me.RoleGlobal == RoleGlobal.ADMIN_ORG       ? "#1a5c38"
                            : me.RoleGlobal == RoleGlobal.RESPONSABLE_SMQ ? "#1a5c38"
                            : me.RoleGlobal == RoleGlobal.AUDITEUR        ? "#0f766e"
                            : "#2d7a4f"
                }
            });
        })
        .WithSummary("Mettre à jour le profil de l'utilisateur connecté");

        // PUT /api/utilisateurs/me/password
        g.MapPut("/me/password", async (
            UpdateMyPasswordRequest body,
            IApplicationDbContext db,
            ICurrentUserService currentUser) =>
        {
            if (string.IsNullOrWhiteSpace(currentUser.Email))
            {
                return Results.Unauthorized();
            }

            var me = await db.Utilisateurs.FirstOrDefaultAsync(
                u => u.Email == currentUser.Email && u.Actif);

            if (me is null)
            {
                return Results.NotFound(new { message = "Utilisateur introuvable." });
            }

            if (!BCrypt.Net.BCrypt.Verify(body.CurrentPassword, me.MotDePasseHash))
            {
                return Results.BadRequest(new { message = "Mot de passe actuel incorrect." });
            }

            if (body.NewPassword.Length < 8)
            {
                return Results.BadRequest(new { message = "Le nouveau mot de passe doit contenir au moins 8 caractères." });
            }

            me.MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(body.NewPassword);
            await db.SaveChangesAsync();

            return Results.Ok(new { message = "Mot de passe mis à jour." });
        })
        .WithSummary("Modifier le mot de passe de l'utilisateur connecté");

        // GET /api/utilisateurs/platform
        g.MapGet("/platform", async (IApplicationDbContext db, ICurrentUserService currentUser) =>
        {
            var admin = await RequireAdminAsync(db, currentUser);
            if (admin is null)
            {
                return Results.Forbid();
            }

            var users = await db.Utilisateurs
                .Where(u => u.Actif)
                .OrderBy(u => u.Nom)
                .ThenBy(u => u.Prenom)
                .Select(u => new
                {
                    id = u.Id,
                    nom = u.Nom,
                    prenom = u.Prenom,
                    email = u.Email,
                    fonction = u.Fonction,
                    role = u.RoleGlobal.ToString(),
                    roleLabel = RoleLabel(u.RoleGlobal),
                    organisationId = u.OrganisationId,
                    organisationCode = u.Organisation.Code,
                    organisationNom = u.Organisation.Nom,
                    dateCreation = u.DateCreation,
                    initiales = (u.Prenom.Length > 0 ? u.Prenom[0].ToString() : "")
                               + (u.Nom.Length > 0 ? u.Nom[0].ToString() : ""),
                    couleur = u.RoleGlobal == RoleGlobal.ADMIN_ORG       ? "#1a5c38"
                            : u.RoleGlobal == RoleGlobal.RESPONSABLE_SMQ ? "#1a5c38"
                            : u.RoleGlobal == RoleGlobal.AUDITEUR        ? "#0f766e"
                            : "#2d7a4f"
                })
                .ToListAsync();

            return Results.Ok(users);
        })
        .WithSummary("Liste de tous les utilisateurs actifs de la plateforme (Admin)");

        // PUT /api/utilisateurs/{id}/role
        g.MapPut("/{id:guid}/role", async (
            Guid id,
            UpdateUserRoleRequest body,
            IApplicationDbContext db,
            ICurrentUserService currentUser,
            INotificationService notificationService,
            CancellationToken ct) =>
        {
            var admin = await RequireAdminAsync(db, currentUser);
            if (admin is null)
            {
                return Results.Forbid();
            }

            var user = await db.Utilisateurs.FirstOrDefaultAsync(u => u.Id == id && u.Actif);
            if (user is null)
            {
                return Results.NotFound(new { message = "Utilisateur introuvable." });
            }

            user.RoleGlobal = body.Role;
            user.Fonction = string.IsNullOrWhiteSpace(body.Fonction)
                ? user.Fonction
                : body.Fonction.Trim();

            await db.SaveChangesAsync();

            await notificationService.NotifyUsersAsync(
                user.OrganisationId,
                [user.Id],
                NotificationType.ROLE_CHANGE,
                NotificationPriority.WARNING,
                "Mise à jour de rôle",
                $"Votre rôle a été mis à jour vers {RoleLabel(user.RoleGlobal)}.",
                "/profil",
                ct);

            await notificationService.NotifyRoleAsync(
                user.OrganisationId,
                RoleGlobal.ADMIN_ORG,
                NotificationType.ROLE_CHANGE,
                NotificationPriority.INFO,
                "Modification de rôle utilisateur",
                $"{user.Prenom} {user.Nom} est désormais {RoleLabel(user.RoleGlobal)}.",
                "/admin/utilisateurs",
                ct);

            return Results.Ok(new
            {
                message = "Rôle utilisateur mis à jour.",
                userId = user.Id,
                role = user.RoleGlobal.ToString(),
                roleLabel = RoleLabel(user.RoleGlobal)
            });
        })
        .WithSummary("Attribuer un rôle à un utilisateur (Admin)");

        return app;
    }

    private static async Task<Utilisateur?> RequireAdminAsync(
        IApplicationDbContext db,
        ICurrentUserService currentUser)
    {
        if (string.IsNullOrWhiteSpace(currentUser.Email)) return null;

        var me = await db.Utilisateurs.FirstOrDefaultAsync(
            u => u.Email == currentUser.Email && u.Actif);

        return me is not null && me.RoleGlobal == RoleGlobal.ADMIN_ORG
            ? me
            : null;
    }

    private static string RoleLabel(RoleGlobal role) => role switch
    {
        RoleGlobal.ADMIN_ORG => "Admin",
        RoleGlobal.RESPONSABLE_SMQ => "Responsable Qualité",
        RoleGlobal.AUDITEUR => "Auditeur",
        _ => "Utilisateur"
    };

    private sealed record UpdateUserRoleRequest(RoleGlobal Role, string? Fonction);
    private sealed record UpdateMyProfileRequest(string Nom, string Prenom, string Email);
    private sealed record UpdateMyPasswordRequest(string CurrentPassword, string NewPassword);
}
