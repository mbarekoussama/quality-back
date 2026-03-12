using back.Application.Common.Interfaces;
using back.Application.Common.Models;
using back.Application.Documents.DTOs;
using back.Application.Documents.Queries;
using back.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace back.Application.Documents.Handlers;

public class GetDocumentsListHandler(IApplicationDbContext db)
    : IRequestHandler<GetDocumentsListQuery, PagedResult<DocumentListItemDto>>
{
    public async Task<PagedResult<DocumentListItemDto>> Handle(
        GetDocumentsListQuery q, CancellationToken ct)
    {
        var query = db.Documents
            .Where(d => d.OrganisationId == q.OrganisationId)
            .Include(d => d.Versions).ThenInclude(v => v.EtabliPar)
            .Include(d => d.Processus)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q.Search))
            query = query.Where(d =>
                d.Titre.Contains(q.Search) || d.Code.Contains(q.Search));

        if (!string.IsNullOrWhiteSpace(q.Type) &&
            Enum.TryParse<TypeDocument>(q.Type, true, out var t))
            query = query.Where(d => d.TypeDocument == t);

        if (q.ProcessusId.HasValue)
            query = query.Where(d => d.ProcessusId == q.ProcessusId.Value);

        // Filtre statut sur la dernière version
        if (!string.IsNullOrWhiteSpace(q.Statut) &&
            Enum.TryParse<StatutVersion>(q.Statut, true, out var s))
            query = query.Where(d =>
                d.Versions.OrderByDescending(v => v.DateEtablissement)
                    .Select(v => v.Statut).FirstOrDefault() == s);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(d => d.Code)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(d => new DocumentListItemDto(
                d.Id,
                d.Code,
                d.Titre,
                d.TypeDocument.ToString(),
                d.Processus != null ? d.Processus.Code : null,
                d.Actif,
                d.DateCreation,
                d.Versions
                    .OrderByDescending(v => v.DateEtablissement)
                    .Select(v => v.NumeroVersion)
                    .FirstOrDefault() ?? "-",
                d.Versions
                    .OrderByDescending(v => v.DateEtablissement)
                    .Select(v => v.Statut.ToString())
                    .FirstOrDefault() ?? "-",
                d.Versions
                    .OrderByDescending(v => v.DateEtablissement)
                    .Select(v => v.EtabliPar.Prenom + " " + v.EtabliPar.Nom)
                    .FirstOrDefault() ?? "-"
            ))
            .ToListAsync(ct);

        return new PagedResult<DocumentListItemDto>(items, total, q.Page, q.PageSize);
    }
}

public class GetDocumentByIdHandler(IApplicationDbContext db)
    : IRequestHandler<GetDocumentByIdQuery, DocumentDto>
{
    public async Task<DocumentDto> Handle(GetDocumentByIdQuery q, CancellationToken ct)
    {
        var d = await db.Documents
            .Include(x => x.Processus)
            .Include(x => x.Versions).ThenInclude(v => v.EtabliPar)
            .Include(x => x.Versions).ThenInclude(v => v.VerifiePar)
            .Include(x => x.Versions).ThenInclude(v => v.ValidePar)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == q.Id, ct)
            ?? throw new KeyNotFoundException($"Document {q.Id} introuvable.");

        return new DocumentDto(
            d.Id,
            d.OrganisationId,
            d.ProcessusId,
            d.Processus?.Code,
            d.Code,
            d.Titre,
            d.TypeDocument.ToString(),
            d.Description,
            d.Actif,
            d.DateCreation,
            d.Versions
                .OrderByDescending(v => v.DateEtablissement)
                .Select(v => new VersionDocumentDto(
                    v.Id,
                    v.NumeroVersion,
                    v.Statut.ToString(),
                    v.FichierPath,
                    v.CommentaireRevision,
                    v.EtabliParId,
                    v.EtabliPar.Prenom + " " + v.EtabliPar.Nom,
                    v.DateEtablissement,
                    v.VerifieParId,
                    v.VerifiePar != null ? v.VerifiePar.Prenom + " " + v.VerifiePar.Nom : null,
                    v.DateVerification,
                    v.ValideParId,
                    v.ValidePar != null ? v.ValidePar.Prenom + " " + v.ValidePar.Nom : null,
                    v.DateValidation,
                    v.DateMiseEnVigueur
                )).ToList()
        );
    }
}
