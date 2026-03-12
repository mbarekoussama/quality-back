using back.Domain.Enums;

namespace back.Domain.Entities;

public class Procedure : BaseEntity
{
    public Guid OrganisationId { get; set; }
    public Guid ProcessusId { get; set; }
    public Processus Processus { get; set; } = null!;
    public string Code { get; set; } = string.Empty;
    public string Titre { get; set; } = string.Empty;
    public string Objectif { get; set; } = string.Empty;
    public string? DomaineApplication { get; set; }
    public string? Description { get; set; }
    public Guid ResponsableId { get; set; }
    public Utilisateur Responsable { get; set; } = null!;
    public StatutProcedure Statut { get; set; } = StatutProcedure.ACTIF;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public ICollection<Instruction> Instructions { get; set; } = [];
}
