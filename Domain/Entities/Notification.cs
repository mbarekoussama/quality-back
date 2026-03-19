using back.Domain.Enums;

namespace back.Domain.Entities;

public class Notification : BaseEntity
{
    public Guid UserId { get; set; }
    public Utilisateur User { get; set; } = null!;
    public Guid OrganisationId { get; set; }
    public NotificationType Type { get; set; }
    public NotificationPriority Priority { get; set; } = NotificationPriority.INFO;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Route { get; set; }
    public string? MetadataJson { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
}
