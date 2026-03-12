using back.Domain.Enums;

namespace back.Domain.Entities;

public class HistoriqueNC : BaseEntity
{
    public Guid NonConformiteId { get; set; }
    public NonConformite NonConformite { get; set; } = null!;
    public StatutNC AncienStatut { get; set; }
    public StatutNC NouveauStatut { get; set; }
    public DateTime DateChangement { get; set; } = DateTime.UtcNow;
    public Guid ChangeParId { get; set; }
    public Utilisateur ChangePar { get; set; } = null!;
    public string? Commentaire { get; set; }
}
