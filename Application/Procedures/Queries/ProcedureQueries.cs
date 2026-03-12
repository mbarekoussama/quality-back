using back.Application.Common.Models;
using back.Application.Procedures.DTOs;
using back.Domain.Enums;
using MediatR;

namespace back.Application.Procedures.Queries;

public record GetProceduresListQuery(
    Guid    OrganisationId,
    string? Search      = null,
    Guid?   ProcessusId = null,
    StatutProcedure? Statut = null,
    int     Page        = 1,
    int     PageSize    = 20
) : IRequest<PagedResult<ProcedureListItemDto>>;

public record GetProcedureByIdQuery(Guid Id) : IRequest<ProcedureDto>;
