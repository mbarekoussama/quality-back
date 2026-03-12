using back.Domain.Enums;

namespace back.Domain.Entities;

public class Indicateur : BaseEntity
{
    public Guid OrganisationId { get; set; }
    public Guid ProcessusId { get; set; }
    public Processus Processus { get; set; } = null!;
    public string Code { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? MethodeCalcul { get; set; }
    public string? Unite { get; set; }
    public float ValeurCible { get; set; }
    public float SeuilAlerte { get; set; }
    public FrequenceMesure FrequenceMesure { get; set; }
    public Guid ResponsableId { get; set; }
    public Utilisateur Responsable { get; set; } = null!;
    public StatutIndicateur Statut { get; set; } = StatutIndicateur.ACTIF;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public ICollection<IndicateurValeur> Valeurs { get; set; } = [];
}
