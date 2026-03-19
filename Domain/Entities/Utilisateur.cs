using back.Domain.Enums;

namespace back.Domain.Entities;

public class Utilisateur : BaseEntity
{
    public Guid OrganisationId { get; set; }
    public Organisation Organisation { get; set; } = null!;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string MotDePasseHash { get; set; } = string.Empty;
    public string? Fonction { get; set; }
    public RoleGlobal RoleGlobal { get; set; } = RoleGlobal.UTILISATEUR;
    public bool Actif { get; set; } = true;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public ICollection<Notification> Notifications { get; set; } = [];
    public NotificationPreference? NotificationPreference { get; set; }
}
