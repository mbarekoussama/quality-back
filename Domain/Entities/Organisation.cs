using back.Domain.Enums;

namespace back.Domain.Entities;

public class Organisation : BaseEntity
{
    public string Nom { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TypeOrganisation Type { get; set; }
    public string? Adresse { get; set; }
    public string? Email { get; set; }
    public string? Telephone { get; set; }
    public StatutOrganisation Statut { get; set; } = StatutOrganisation.ACTIF;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public ICollection<Utilisateur> Utilisateurs { get; set; } = [];
    public ICollection<Processus> Processus { get; set; } = [];
    public ICollection<Document> Documents { get; set; } = [];
    public ICollection<Indicateur> Indicateurs { get; set; } = [];
}
