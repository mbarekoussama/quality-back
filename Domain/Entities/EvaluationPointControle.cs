namespace back.Domain.Entities;

public class EvaluationPointControle : BaseEntity
{
    public Guid PointControleId { get; set; }
    public PointControle PointControle { get; set; } = null!;
    public DateTime DateEvaluation { get; set; } = DateTime.UtcNow;
    public bool Conforme { get; set; }
    public string? Commentaire { get; set; }
    public Guid EvalueParId { get; set; }
    public Utilisateur EvaluePar { get; set; } = null!;
}
