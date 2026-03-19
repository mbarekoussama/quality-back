using back.Application.Common.Interfaces;
using back.Domain.Entities;
using back.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace back.Api.Endpoints;

public static class NotificationEndpoints
{
    public static IEndpointRouteBuilder MapNotifications(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/notifications")
            .WithTags("Notifications")
            .RequireAuthorization();

        g.MapGet("/", async (
            IApplicationDbContext db,
            ICurrentUserService currentUser,
            string? read,
            string? type,
            string? priority,
            int page = 1,
            int pageSize = 20) =>
        {
            var me = await RequireUserAsync(db, currentUser);
            if (me is null) return Results.Unauthorized();

            var query = db.Notifications
                .Where(n => n.UserId == me.Id)
                .AsQueryable();

            if (bool.TryParse(read, out var readValue))
            {
                query = query.Where(n => n.IsRead == readValue);
            }

            if (Enum.TryParse<NotificationType>(type, true, out var notificationType))
            {
                query = query.Where(n => n.Type == notificationType);
            }

            if (Enum.TryParse<NotificationPriority>(priority, true, out var notificationPriority))
            {
                query = query.Where(n => n.Priority == notificationPriority);
            }

            page = page < 1 ? 1 : page;
            pageSize = pageSize <= 0 ? 20 : Math.Min(pageSize, 100);

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(n => n.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(n => new
                {
                    id = n.Id,
                    type = n.Type,
                    priority = n.Priority,
                    title = n.Title,
                    message = n.Message,
                    route = n.Route,
                    isRead = n.IsRead,
                    createdAt = n.CreatedAt,
                    readAt = n.ReadAt
                })
                .ToListAsync();

            return Results.Ok(new { items, total, page, pageSize });
        })
        .WithSummary("Lister les notifications de l'utilisateur connecté");

        g.MapGet("/unread-count", async (IApplicationDbContext db, ICurrentUserService currentUser) =>
        {
            var me = await RequireUserAsync(db, currentUser);
            if (me is null) return Results.Unauthorized();

            var unreadCount = await db.Notifications
                .CountAsync(n => n.UserId == me.Id && !n.IsRead);

            return Results.Ok(new { unreadCount });
        })
        .WithSummary("Compter les notifications non lues");

        g.MapPatch("/{id:guid}/read", async (
            Guid id,
            IApplicationDbContext db,
            ICurrentUserService currentUser) =>
        {
            var me = await RequireUserAsync(db, currentUser);
            if (me is null) return Results.Unauthorized();

            var notification = await db.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == me.Id);

            if (notification is null)
            {
                return Results.NotFound(new { message = "Notification introuvable." });
            }

            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithSummary("Marquer une notification comme lue");

        g.MapPatch("/read-all", async (IApplicationDbContext db, ICurrentUserService currentUser) =>
        {
            var me = await RequireUserAsync(db, currentUser);
            if (me is null) return Results.Unauthorized();

            var unread = await db.Notifications
                .Where(n => n.UserId == me.Id && !n.IsRead)
                .ToListAsync();

            foreach (var item in unread)
            {
                item.IsRead = true;
                item.ReadAt = DateTime.UtcNow;
            }

            await db.SaveChangesAsync();
            return Results.NoContent();
        })
        .WithSummary("Marquer toutes les notifications comme lues");

        g.MapGet("/preferences", async (IApplicationDbContext db, ICurrentUserService currentUser) =>
        {
            var me = await RequireUserAsync(db, currentUser);
            if (me is null) return Results.Unauthorized();

            var preference = await GetOrCreatePreferenceAsync(db, me.Id);
            return Results.Ok(ToPreferenceDto(preference));
        })
        .WithSummary("Obtenir les préférences de notifications");

        g.MapPut("/preferences", async (
            UpdateNotificationPreferenceRequest body,
            IApplicationDbContext db,
            ICurrentUserService currentUser) =>
        {
            var me = await RequireUserAsync(db, currentUser);
            if (me is null) return Results.Unauthorized();

            var preference = await GetOrCreatePreferenceAsync(db, me.Id);

            preference.ReceiveSystem = body.ReceiveSystem;
            preference.ReceiveRoleChange = body.ReceiveRoleChange;
            preference.ReceiveNonConformite = body.ReceiveNonConformite;
            preference.ReceiveActionCorrective = body.ReceiveActionCorrective;
            preference.ReceiveIndicateur = body.ReceiveIndicateur;
            preference.ReceiveDocument = body.ReceiveDocument;
            preference.ReceiveProcedure = body.ReceiveProcedure;
            preference.ReceiveProcessus = body.ReceiveProcessus;
            preference.OnlyHighPriority = body.OnlyHighPriority;
            preference.Frequency = body.Frequency;
            preference.UpdatedAt = DateTime.UtcNow;

            await db.SaveChangesAsync();
            return Results.Ok(ToPreferenceDto(preference));
        })
        .WithSummary("Mettre à jour les préférences de notifications");

        g.MapPost("/system-update", async (
            CreateSystemUpdateNotificationRequest body,
            IApplicationDbContext db,
            ICurrentUserService currentUser,
            INotificationService notificationService,
            CancellationToken ct) =>
        {
            var me = await RequireUserAsync(db, currentUser);
            if (me is null) return Results.Unauthorized();
            if (me.RoleGlobal != RoleGlobal.ADMIN_ORG) return Results.Forbid();

            await notificationService.NotifyRoleAsync(
                me.OrganisationId,
                RoleGlobal.ADMIN_ORG,
                NotificationType.SYSTEM,
                body.Priority,
                body.Title.Trim(),
                body.Message.Trim(),
                body.Route,
                ct);

            return Results.Ok(new { message = "Notification système envoyée aux administrateurs." });
        })
        .WithSummary("Envoyer une alerte de mise à jour système (Admin)");

        return app;
    }

    private static async Task<Utilisateur?> RequireUserAsync(
        IApplicationDbContext db,
        ICurrentUserService currentUser)
    {
        if (string.IsNullOrWhiteSpace(currentUser.Email)) return null;

        return await db.Utilisateurs
            .FirstOrDefaultAsync(u => u.Email == currentUser.Email && u.Actif);
    }

    private static async Task<NotificationPreference> GetOrCreatePreferenceAsync(
        IApplicationDbContext db,
        Guid userId)
    {
        var preference = await db.NotificationPreferences
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (preference is not null) return preference;

        preference = new NotificationPreference
        {
            UserId = userId,
            UpdatedAt = DateTime.UtcNow
        };

        db.NotificationPreferences.Add(preference);
        await db.SaveChangesAsync();

        return preference;
    }

    private static object ToPreferenceDto(NotificationPreference preference) => new
    {
        receiveSystem = preference.ReceiveSystem,
        receiveRoleChange = preference.ReceiveRoleChange,
        receiveNonConformite = preference.ReceiveNonConformite,
        receiveActionCorrective = preference.ReceiveActionCorrective,
        receiveIndicateur = preference.ReceiveIndicateur,
        receiveDocument = preference.ReceiveDocument,
        receiveProcedure = preference.ReceiveProcedure,
        receiveProcessus = preference.ReceiveProcessus,
        onlyHighPriority = preference.OnlyHighPriority,
        frequency = preference.Frequency,
        updatedAt = preference.UpdatedAt
    };

    private sealed record UpdateNotificationPreferenceRequest(
        bool ReceiveSystem,
        bool ReceiveRoleChange,
        bool ReceiveNonConformite,
        bool ReceiveActionCorrective,
        bool ReceiveIndicateur,
        bool ReceiveDocument,
        bool ReceiveProcedure,
        bool ReceiveProcessus,
        bool OnlyHighPriority,
        NotificationFrequency Frequency);

    private sealed record CreateSystemUpdateNotificationRequest(
        string Title,
        string Message,
        NotificationPriority Priority,
        string? Route);
}
