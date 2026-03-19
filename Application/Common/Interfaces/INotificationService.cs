using back.Domain.Enums;

namespace back.Application.Common.Interfaces;

public interface INotificationService
{
    Task NotifyUsersAsync(
        Guid organisationId,
        IEnumerable<Guid> userIds,
        NotificationType type,
        NotificationPriority priority,
        string title,
        string message,
        string? route,
        CancellationToken ct);

    Task NotifyRoleAsync(
        Guid organisationId,
        RoleGlobal role,
        NotificationType type,
        NotificationPriority priority,
        string title,
        string message,
        string? route,
        CancellationToken ct);
}
