using back.Application.Common.Models;
using back.Application.NonConformites.DTOs;
using back.Domain.Enums;
using MediatR;

namespace back.Application.NonConformites.Queries;

public record GetNcListQuery(
    Guid      OrganisationId,
    string?   ProcessusId   = null,
    GraviteNC? Gravite       = null,
    StatutNC?  Statut        = null,
    int        Page          = 1,
    int        PageSize      = 20
) : IRequest<PagedResult<NcListItemDto>>;

public record GetNcByIdQuery(Guid Id) : IRequest<NcDetailDto>;

public record GetAllActionsCorrectivesQuery(
    Guid        OrganisationId,
    string?     StatutFilter  = null,   // PLANIFIEE | EN_COURS | REALISEE | VERIFIEE
    Guid?       NcId          = null,
    int         Page          = 1,
    int         PageSize      = 20
) : IRequest<PagedResult<ActionCorrectiveListItemDto>>;

public record GetActionCorrectiveByIdQuery(Guid Id) : IRequest<ActionCorrectiveDetailDto>;
