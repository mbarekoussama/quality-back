using back.Domain.Enums;

namespace back.Domain.Entities;

public class NonConformite : BaseEntity
{
    public Guid OrganisationId { get; set; }
    public Guid ProcessusId { get; set; }
    public Processus Processus { get; set; } = null!;
    public string Reference { get; set; } = string.Empty;
    public DateTime DateDetection { get; set; } = DateTime.UtcNow;
    public Guid DetecteParId { get; set; }
    public Utilisateur DetectePar { get; set; } = null!;
    public string Type { get; set; } = string.Empty;
    public SourceNC Source { get; set; }
    public GraviteNC Gravite { get; set; }
    public StatutNC Statut { get; set; } = StatutNC.OUVERTE;
    public string Nature { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid ResponsableTraitementId { get; set; }
    public Utilisateur ResponsableTraitement { get; set; } = null!;
    public DateTime DateEcheance { get; set; }

    public ICollection<AnalyseCauseNC> AnalysesCauses { get; set; } = [];
    public ICollection<ActionCorrective> ActionsCorrectives { get; set; } = [];
    public ICollection<HistoriqueNC> Historique { get; set; } = [];
}
