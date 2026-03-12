using back.Domain.Enums;

namespace back.Domain.Entities;

public class ProcessusActeur : BaseEntity
{
    public Guid OrganisationId { get; set; }
    public Guid ProcessusId { get; set; }
    public Processus Processus { get; set; } = null!;
    public Guid UtilisateurId { get; set; }
    public Utilisateur Utilisateur { get; set; } = null!;
    public TypeActeur TypeActeur { get; set; }
    public DateTime DateAffectation { get; set; } = DateTime.UtcNow;
}
