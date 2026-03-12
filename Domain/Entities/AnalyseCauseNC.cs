using back.Domain.Enums;

namespace back.Domain.Entities;

public class AnalyseCauseNC : BaseEntity
{
    public Guid NonConformiteId { get; set; }
    public NonConformite NonConformite { get; set; } = null!;
    public MethodeAnalyse MethodeAnalyse { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime DateAnalyse { get; set; } = DateTime.UtcNow;
    public Guid AnalyseParId { get; set; }
    public Utilisateur AnalysePar { get; set; } = null!;
}
