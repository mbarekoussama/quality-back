using back.Domain.Enums;

namespace back.Domain.Entities;

public class NotificationPreference
{
    public Guid UserId { get; set; }
    public Utilisateur User { get; set; } = null!;
    public bool ReceiveSystem { get; set; } = true;
    public bool ReceiveRoleChange { get; set; } = true;
    public bool ReceiveNonConformite { get; set; } = true;
    public bool ReceiveActionCorrective { get; set; } = true;
    public bool ReceiveIndicateur { get; set; } = true;
    public bool ReceiveDocument { get; set; } = true;
    public bool ReceiveProcedure { get; set; } = true;
    public bool ReceiveProcessus { get; set; } = true;
    public bool OnlyHighPriority { get; set; }
    public NotificationFrequency Frequency { get; set; } = NotificationFrequency.IMMEDIATE;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
