using back.Application.NonConformites.DTOs;
using back.Domain.Enums;
using MediatR;

namespace back.Application.NonConformites.Commands;

public record CreateNcCommand(
    Guid     OrganisationId,
    Guid     ProcessusId,
    string   Description,
    string   Nature,
    string   Type,
    SourceNC Source,
    GraviteNC Gravite,
    Guid     ResponsableTraitementId,
    DateTime DateEcheance,
    Guid     DetecteParId
) : IRequest<Guid>;

public record UpdateNcCommand(
    Guid     Id,
    string   Description,
    string   Nature,
    string   Type,
    SourceNC Source,
    GraviteNC Gravite,
    Guid     ResponsableTraitementId,
    DateTime DateEcheance
) : IRequest;

public record DeleteNcCommand(Guid Id) : IRequest;

public record UpdateNcStatutCommand(
    Guid      Id,
    StatutNC  NouveauStatut,
    Guid      ChangeParId,
    string?   Commentaire = null
) : IRequest;

public record AddAnalyseCauseCommand(
    Guid           NcId,
    MethodeAnalyse MethodeAnalyse,
    string         Description,
    Guid           AnalyseParId
) : IRequest<Guid>;

public record AddActionCorrectiveCommand(
    Guid     NcId,
    string   Type,
    string   Description,
    Guid     ResponsableId,
    DateTime DateEcheance
) : IRequest<Guid>;

public record UpdateActionCorrectiveStatutCommand(
    Guid         ActionId,
    StatutAction NouveauStatut
) : IRequest;

public record UpdateActionCorrectiveCommand(
    Guid     Id,
    string   Type,
    string   Description,
    Guid     ResponsableId,
    DateTime DateEcheance
) : IRequest;

public record DeleteActionCorrectiveCommand(Guid Id) : IRequest;
