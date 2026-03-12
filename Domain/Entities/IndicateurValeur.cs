namespace back.Domain.Entities;

public class IndicateurValeur : BaseEntity
{
    public Guid OrganisationId { get; set; }
    public Guid IndicateurId { get; set; }
    public Indicateur Indicateur { get; set; } = null!;
    public string Periode { get; set; } = string.Empty;
    public float Valeur { get; set; }
    public string? Commentaire { get; set; }
    public DateTime DateMesure { get; set; } = DateTime.UtcNow;
    public Guid SaisiParId { get; set; }
    public Utilisateur SaisiPar { get; set; } = null!;
}
