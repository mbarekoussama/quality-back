using back.Application.Common.Models;
using back.Application.Processus.DTOs;
using MediatR;

namespace back.Application.Processus.Queries;

public record GetProcessusListQuery(
    Guid OrganisationId,
    string? Search   = null,
    string? Type     = null,
    string? Statut   = null,
    int     Page     = 1,
    int     PageSize = 20
) : IRequest<PagedResult<ProcessusListItemDto>>;

public record GetProcessusByIdQuery(Guid Id)
    : IRequest<ProcessusDto>;

public record GetProcessusActeursQuery(Guid ProcessusId)
    : IRequest<List<ActeurDto>>;
