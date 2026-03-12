using back.Domain.Enums;

namespace back.Domain.Entities;

public class Processus : BaseEntity
{
    public Guid OrganisationId { get; set; }
    public Organisation Organisation { get; set; } = null!;
    public string Code { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TypeProcessus Type { get; set; }
    public List<string> Finalites { get; set; } = [];
    public List<string> Perimetres { get; set; } = [];
    public List<string> Fournisseurs { get; set; } = [];
    public List<string> Clients { get; set; } = [];
    public List<string> DonneesEntree { get; set; } = [];
    public List<string> DonneesSortie { get; set; } = [];
    public List<string> Objectifs { get; set; } = [];
    public Guid PiloteId { get; set; }
    public Utilisateur Pilote { get; set; } = null!;
    public StatutProcessus Statut { get; set; } = StatutProcessus.ACTIF;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public ICollection<ProcessusActeur> Acteurs { get; set; } = [];
    public ICollection<Procedure> Procedures { get; set; } = [];
    public ICollection<Indicateur> Indicateurs { get; set; } = [];
    public ICollection<PointControle> PointsControle { get; set; } = [];
    public ICollection<Document> Documents { get; set; } = [];
    public ICollection<Enregistrement> Enregistrements { get; set; } = [];
    public ICollection<NonConformite> NonConformites { get; set; } = [];
}
