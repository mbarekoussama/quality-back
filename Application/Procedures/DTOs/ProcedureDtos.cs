namespace back.Application.Procedures.DTOs;

public record ProcedureListItemDto(
    Guid   Id,
    string Code,
    string Titre,
    string Objectif,
    string ProcessusCode,
    string ProcessusNom,
    string ResponsableNom,
    string Statut,
    DateTime DateCreation,
    int    NombreInstructions
);

public record ProcedureDto(
    Guid   Id,
    Guid   OrganisationId,
    Guid   ProcessusId,
    string ProcessusCode,
    string ProcessusNom,
    string Code,
    string Titre,
    string Objectif,
    string? DomaineApplication,
    string? Description,
    Guid   ResponsableId,
    string ResponsableNom,
    string Statut,
    DateTime DateCreation,
    List<InstructionDto> Instructions
);

public record InstructionDto(
    Guid   Id,
    string Code,
    string Titre,
    string? Description,
    string Statut,
    DateTime DateCreation
);
