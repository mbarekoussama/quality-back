using back.Application.Common.Interfaces;
using back.Domain.Entities;
using back.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace back.Infrastructure.Services;

public class NotificationService(IApplicationDbContext db) : INotificationService
{
    public async Task NotifyUsersAsync(
        Guid organisationId,
        IEnumerable<Guid> userIds,
        NotificationType type,
        NotificationPriority priority,
        string title,
        string message,
        string? route,
        CancellationToken ct)
    {
        var distinctUserIds = userIds
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToArray();

        if (distinctUserIds.Length == 0) return;

        var recipients = await db.Utilisateurs
            .Where(u =>
                u.Actif &&
                u.OrganisationId == organisationId &&
                distinctUserIds.Contains(u.Id))
            .Select(u => new { u.Id })
            .ToListAsync(ct);

        if (recipients.Count == 0) return;

        var recipientIds = recipients.Select(r => r.Id).ToArray();
        var preferences = await db.NotificationPreferences
            .Where(p => recipientIds.Contains(p.UserId))
            .ToDictionaryAsync(p => p.UserId, ct);

        var notifications = new List<Notification>(recipients.Count);

        foreach (var recipient in recipients)
        {
            if (!IsEnabled(type, priority, preferences.GetValueOrDefault(recipient.Id)))
            {
                continue;
            }

            notifications.Add(new Notification
            {
                UserId = recipient.Id,
                OrganisationId = organisationId,
                Type = type,
                Priority = priority,
                Title = title,
                Message = message,
                Route = route,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
        }

        if (notifications.Count == 0) return;

        db.Notifications.AddRange(notifications);
        await db.SaveChangesAsync(ct);
    }

    public async Task NotifyRoleAsync(
        Guid organisationId,
        RoleGlobal role,
        NotificationType type,
        NotificationPriority priority,
        string title,
        string message,
        string? route,
        CancellationToken ct)
    {
        var userIds = await db.Utilisateurs
            .Where(u => u.Actif && u.OrganisationId == organisationId && u.RoleGlobal == role)
            .Select(u => u.Id)
            .ToListAsync(ct);

        await NotifyUsersAsync(organisationId, userIds, type, priority, title, message, route, ct);
    }

    private static bool IsEnabled(
        NotificationType type,
        NotificationPriority priority,
        NotificationPreference? preference)
    {
        if (preference is null) return true;
        if (preference.OnlyHighPriority && priority == NotificationPriority.INFO) return false;

        return type switch
        {
            NotificationType.SYSTEM => preference.ReceiveSystem,
            NotificationType.ROLE_CHANGE => preference.ReceiveRoleChange,
            NotificationType.NON_CONFORMITE => preference.ReceiveNonConformite,
            NotificationType.ACTION_CORRECTIVE => preference.ReceiveActionCorrective,
            NotificationType.INDICATEUR => preference.ReceiveIndicateur,
            NotificationType.DOCUMENT => preference.ReceiveDocument,
            NotificationType.PROCEDURE => preference.ReceiveProcedure,
            NotificationType.PROCESSUS => preference.ReceiveProcessus,
            _ => true
        };
    }
}
