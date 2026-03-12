using back.Domain.Enums;
using MediatR;

namespace back.Application.Procedures.Commands;

public record CreateProcedureCommand(
    Guid   OrganisationId,
    Guid   ProcessusId,
    string Code,
    string Titre,
    string Objectif,
    string? DomaineApplication,
    string? Description,
    Guid   ResponsableId
) : IRequest<Guid>;

public record UpdateProcedureCommand(
    Guid   Id,
    Guid   ProcessusId,
    string Code,
    string Titre,
    string Objectif,
    string? DomaineApplication,
    string? Description,
    Guid   ResponsableId,
    StatutProcedure Statut
) : IRequest;

public record DeleteProcedureCommand(Guid Id) : IRequest;
