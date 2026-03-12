using back.Domain.Enums;

namespace back.Domain.Entities;

public class Instruction : BaseEntity
{
    public Guid OrganisationId { get; set; }
    public Guid ProcedureId { get; set; }
    public Procedure Procedure { get; set; } = null!;
    public string Code { get; set; } = string.Empty;
    public string Titre { get; set; } = string.Empty;
    public string? Description { get; set; }
    public StatutInstruction Statut { get; set; } = StatutInstruction.ACTIF;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
}
