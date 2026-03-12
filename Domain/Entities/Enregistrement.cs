namespace back.Domain.Entities;

public class Enregistrement : BaseEntity
{
    public Guid OrganisationId { get; set; }
    public Guid ProcessusId { get; set; }
    public Processus Processus { get; set; } = null!;
    public string TypeEnregistrement { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? FichierPath { get; set; }
    public DateTime DateEnregistrement { get; set; } = DateTime.UtcNow;
    public Guid CreeParId { get; set; }
    public Utilisateur CreePar { get; set; } = null!;
}
