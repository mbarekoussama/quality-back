using back.Application.Common.Models;
using back.Application.Documents.DTOs;
using MediatR;

namespace back.Application.Documents.Queries;

public record GetDocumentsListQuery(
    Guid OrganisationId,
    string? Search      = null,
    string? Type        = null,
    string? Statut      = null,
    Guid?   ProcessusId = null,
    int     Page        = 1,
    int     PageSize    = 20
) : IRequest<PagedResult<DocumentListItemDto>>;

public record GetDocumentByIdQuery(Guid Id)
    : IRequest<DocumentDto>;
