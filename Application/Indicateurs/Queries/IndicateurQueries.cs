using back.Application.Indicateurs.DTOs;
using MediatR;

namespace back.Application.Indicateurs.Queries;

public record GetIndicateurListQuery(
    Guid OrganisationId,
    Guid? ProcessusId = null
) : IRequest<List<IndicateurListItemDto>>;

public record GetIndicateurByIdQuery(Guid Id) : IRequest<IndicateurDetailDto>;
