using back.Domain.Enums;

namespace back.Domain.Entities;

public class ActionCorrective : BaseEntity
{
    public Guid NonConformiteId { get; set; }
    public NonConformite NonConformite { get; set; } = null!;
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid ResponsableId { get; set; }
    public Utilisateur Responsable { get; set; } = null!;
    public DateTime DateEcheance { get; set; }
    public StatutAction Statut { get; set; } = StatutAction.PLANIFIEE;
    public DateTime? DateRealisation { get; set; }
    public Guid? PreuveEnregistrementId { get; set; }
    public Enregistrement? PreuveEnregistrement { get; set; }
}
