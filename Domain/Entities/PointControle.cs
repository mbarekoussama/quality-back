using back.Domain.Enums;

namespace back.Domain.Entities;

public class PointControle : BaseEntity
{
    public Guid OrganisationId { get; set; }
    public Guid ProcessusId { get; set; }
    public Processus Processus { get; set; } = null!;
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TypePointControle Type { get; set; }
    public FrequenceControle Frequence { get; set; }
    public Guid ResponsableId { get; set; }
    public Utilisateur Responsable { get; set; } = null!;
    public bool Actif { get; set; } = true;

    public ICollection<EvaluationPointControle> Evaluations { get; set; } = [];
}
