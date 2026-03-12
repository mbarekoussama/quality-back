using back.Domain.Enums;

namespace back.Domain.Entities;

public class Document : BaseEntity
{
    public Guid OrganisationId { get; set; }
    public Guid? ProcessusId { get; set; }
    public Processus? Processus { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Titre { get; set; } = string.Empty;
    public TypeDocument TypeDocument { get; set; }
    public string? Description { get; set; }
    public bool Actif { get; set; } = true;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public ICollection<VersionDocument> Versions { get; set; } = [];
}
