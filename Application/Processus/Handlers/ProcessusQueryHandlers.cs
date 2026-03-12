using back.Application.Common.Interfaces;
using back.Application.Common.Models;
using back.Application.Processus.DTOs;
using back.Application.Processus.Queries;
using back.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace back.Application.Processus.Handlers;

public class GetProcessusListHandler(IApplicationDbContext db)
    : IRequestHandler<GetProcessusListQuery, PagedResult<ProcessusListItemDto>>
{
    public async Task<PagedResult<ProcessusListItemDto>> Handle(
        GetProcessusListQuery q, CancellationToken ct)
    {
        var query = db.Processus
            .Where(p => p.OrganisationId == q.OrganisationId)
            .Include(p => p.Pilote)
            .Include(p => p.Procedures)
            .Include(p => p.Documents)
            .Include(p => p.Indicateurs)
            .Include(p => p.NonConformites)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q.Search))
            query = query.Where(p =>
                p.Nom.Contains(q.Search) ||
                p.Code.Contains(q.Search));

        if (!string.IsNullOrWhiteSpace(q.Type) &&
            Enum.TryParse<TypeProcessus>(q.Type, true, out var t))
            query = query.Where(p => p.Type == t);

        if (!string.IsNullOrWhiteSpace(q.Statut) &&
            Enum.TryParse<StatutProcessus>(q.Statut, true, out var s))
            query = query.Where(p => p.Statut == s);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(p => p.Code)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(p => new ProcessusListItemDto(
                p.Id,
                p.Code,
                p.Nom,
                p.Description,
                p.Type.ToString(),
                p.Statut.ToString(),
                (p.Pilote.Prenom.Length > 0 ? p.Pilote.Prenom.Substring(0, 1).ToUpper() : "") +
                (p.Pilote.Nom.Length > 0 ? p.Pilote.Nom.Substring(0, 1).ToUpper() : ""),
                p.Pilote.Prenom + " " + p.Pilote.Nom,
                p.Procedures.Count(pr => pr.Statut == StatutProcedure.ACTIF),
                p.Documents.Count(d => d.Actif),
                p.Indicateurs.Count(i => i.Statut == StatutIndicateur.ACTIF),
                p.NonConformites.Count(n => n.Statut != StatutNC.CLOTUREE)
            ))
            .ToListAsync(ct);

        return new PagedResult<ProcessusListItemDto>(items, total, q.Page, q.PageSize);
    }
}

public class GetProcessusByIdHandler(IApplicationDbContext db)
    : IRequestHandler<GetProcessusByIdQuery, ProcessusDto>
{
    public async Task<ProcessusDto> Handle(
        GetProcessusByIdQuery q, CancellationToken ct)
    {
        var p = await db.Processus
            .Include(x => x.Pilote)
            .Include(x => x.Acteurs).ThenInclude(a => a.Utilisateur)
            .Include(x => x.Procedures)
            .Include(x => x.Documents)
            .Include(x => x.Indicateurs)
            .Include(x => x.PointsControle)
            .Include(x => x.NonConformites)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == q.Id, ct)
            ?? throw new KeyNotFoundException($"Processus {q.Id} introuvable.");

        var piloteInitiales =
            (p.Pilote.Prenom.Length > 0 ? p.Pilote.Prenom[0].ToString().ToUpper() : "") +
            (p.Pilote.Nom.Length > 0 ? p.Pilote.Nom[0].ToString().ToUpper() : "");

        return new ProcessusDto(
            p.Id, p.OrganisationId,
            p.Code, p.Nom, p.Description,
            p.Type.ToString(), p.Statut.ToString(),
            p.Finalites, p.Perimetres, p.Fournisseurs,
            p.Clients, p.DonneesEntree, p.DonneesSortie, p.Objectifs,
            new PiloteDto(p.Pilote.Id, p.Pilote.Nom, p.Pilote.Prenom,
                p.Pilote.Fonction, piloteInitiales),
            p.Acteurs.Select(a => new ActeurDto(
                a.UtilisateurId,
                a.Utilisateur.Prenom + " " + a.Utilisateur.Nom,
                a.TypeActeur.ToString(),
                a.DateAffectation)).ToList(),
            p.Procedures.Count(pr => pr.Statut == StatutProcedure.ACTIF),
            p.Documents.Count(d => d.Actif),
            p.Indicateurs.Count(i => i.Statut == StatutIndicateur.ACTIF),
            p.NonConformites.Count(n => n.Statut != StatutNC.CLOTUREE),
            p.PointsControle.Count(pc => pc.Actif),
            p.DateCreation
        );
    }
}

public class GetProcessusActeursHandler(IApplicationDbContext db)
    : IRequestHandler<GetProcessusActeursQuery, List<ActeurDto>>
{
    public async Task<List<ActeurDto>> Handle(
        GetProcessusActeursQuery q, CancellationToken ct)
    {
        return await db.ProcessusActeurs
            .Include(a => a.Utilisateur)
            .Where(a => a.ProcessusId == q.ProcessusId)
            .AsNoTracking()
            .Select(a => new ActeurDto(
                a.UtilisateurId,
                a.Utilisateur.Prenom + " " + a.Utilisateur.Nom,
                a.TypeActeur.ToString(),
                a.DateAffectation))
            .ToListAsync(ct);
    }
}
