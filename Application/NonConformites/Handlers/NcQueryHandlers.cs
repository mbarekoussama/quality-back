using back.Application.Common.Interfaces;
using back.Application.Common.Models;
using back.Application.NonConformites.DTOs;
using back.Application.NonConformites.Queries;
using back.Domain.Entities;
using back.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace back.Application.NonConformites.Handlers;

// ── Helpers ───────────────────────────────────────────────────────────────────────
file static class UtilisateurExtensions
{
    public static string Initiales(this Utilisateur u) =>
        $"{(u.Prenom.Length > 0 ? u.Prenom[0] : ' ')}{(u.Nom.Length > 0 ? u.Nom[0] : ' ')}".ToUpper().Trim();

    public static string Couleur(this Utilisateur u) => u.RoleGlobal switch
    {
        RoleGlobal.ADMIN_ORG       => "#1a5c38",
        RoleGlobal.RESPONSABLE_SMQ => "#1a5c38",
        RoleGlobal.AUDITEUR        => "#0f766e",
        _                          => "#2d7a4f"
    };
}

// ── Get List ──────────────────────────────────────────────────────────────────────
public class GetNcListHandler(IApplicationDbContext db)
    : IRequestHandler<GetNcListQuery, PagedResult<NcListItemDto>>
{
    public async Task<PagedResult<NcListItemDto>> Handle(
        GetNcListQuery query, CancellationToken ct)
    {
        var q = db.NonConformites
            .Include(n => n.Processus)
            .Include(n => n.ResponsableTraitement)
            .Include(n => n.ActionsCorrectives)
            .Where(n => n.OrganisationId == query.OrganisationId)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.ProcessusId)
            && Guid.TryParse(query.ProcessusId, out var pid))
            q = q.Where(n => n.ProcessusId == pid);

        if (query.Gravite.HasValue)
            q = q.Where(n => n.Gravite == query.Gravite.Value);

        if (query.Statut.HasValue)
            q = q.Where(n => n.Statut == query.Statut.Value);

        var total  = await q.CountAsync(ct);
        var items  = await q
            .OrderByDescending(n => n.DateDetection)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        var dtos = items.Select(n => new NcListItemDto(
            Id:                   n.Id,
            Reference:            n.Reference,
            Description:          n.Description,
            Nature:               n.Nature,
            Type:                 n.Type,
            ProcessusId:          n.ProcessusId,
            ProcessusNom:         n.Processus.Nom,
            Source:               n.Source.ToString(),
            Gravite:              n.Gravite.ToString(),
            Statut:               n.Statut.ToString(),
            Avancement:           ComputeAvancement(n.Statut, n.ActionsCorrectives.ToList()),
            ResponsableId:        n.ResponsableTraitementId,
            ResponsableNom:       $"{n.ResponsableTraitement.Prenom} {n.ResponsableTraitement.Nom}",
            ResponsableInitiales: n.ResponsableTraitement.Initiales(),
            ResponsableCouleur:   n.ResponsableTraitement.Couleur(),
            DateDetection:        n.DateDetection,
            DateEcheance:         n.DateEcheance,
            NbActionsCorrectives: n.ActionsCorrectives.Count
        )).ToList();

        return new PagedResult<NcListItemDto>(dtos, total, query.Page, query.PageSize);
    }

    private static int ComputeAvancement(StatutNC statut,
        List<back.Domain.Entities.ActionCorrective> actions) => statut switch
    {
        StatutNC.OUVERTE        => 0,
        StatutNC.ANALYSE        => 25,
        StatutNC.ACTION_EN_COURS when actions.Count == 0 => 50,
        StatutNC.ACTION_EN_COURS => (int)(
            actions.Count(a => a.Statut is StatutAction.REALISEE or StatutAction.VERIFIEE)
            * 100.0 / actions.Count),
        StatutNC.CLOTUREE       => 100,
        _                       => 0
    };
}

// ── Get By Id ─────────────────────────────────────────────────────────────────────
public class GetNcByIdHandler(IApplicationDbContext db)
    : IRequestHandler<GetNcByIdQuery, NcDetailDto>
{
    public async Task<NcDetailDto> Handle(GetNcByIdQuery query, CancellationToken ct)
    {
        var n = await db.NonConformites
            .Include(n => n.Processus)
            .Include(n => n.DetectePar)
            .Include(n => n.ResponsableTraitement)
            .Include(n => n.AnalysesCauses).ThenInclude(a => a.AnalysePar)
            .Include(n => n.ActionsCorrectives).ThenInclude(a => a.Responsable)
            .Include(n => n.Historique).ThenInclude(h => h.ChangePar)
            .FirstOrDefaultAsync(n => n.Id == query.Id, ct)
            ?? throw new KeyNotFoundException($"NonConformite {query.Id} introuvable.");

        var actions = n.ActionsCorrectives.ToList();

        return new NcDetailDto(
            Id:                   n.Id,
            Reference:            n.Reference,
            Description:          n.Description,
            Nature:               n.Nature,
            Type:                 n.Type,
            ProcessusId:          n.ProcessusId,
            ProcessusNom:         n.Processus.Nom,
            Source:               n.Source.ToString(),
            Gravite:              n.Gravite.ToString(),
            Statut:               n.Statut.ToString(),
            Avancement:           ComputeAvancement(n.Statut, actions),
            DetecteParId:         n.DetecteParId,
            DetecteParNom:        $"{n.DetectePar.Prenom} {n.DetectePar.Nom}",
            DetecteParInitiales:  n.DetectePar.Initiales(),
            DetecteParCouleur:    n.DetectePar.Couleur(),
            ResponsableId:        n.ResponsableTraitementId,
            ResponsableNom:       $"{n.ResponsableTraitement.Prenom} {n.ResponsableTraitement.Nom}",
            ResponsableInitiales: n.ResponsableTraitement.Initiales(),
            ResponsableCouleur:   n.ResponsableTraitement.Couleur(),
            DateDetection:        n.DateDetection,
            DateEcheance:         n.DateEcheance,
            AnalysesCauses:       n.AnalysesCauses.Select(a => new AnalyseCauseDto(
                a.Id,
                a.MethodeAnalyse.ToString(),
                a.Description,
                a.DateAnalyse,
                a.AnalyseParId,
                $"{a.AnalysePar.Prenom} {a.AnalysePar.Nom}",
                a.AnalysePar.Initiales()
            )).ToList(),
            ActionsCorrectives:   actions.Select(a => new ActionCorrectiveDto(
                a.Id,
                a.Type,
                a.Description,
                a.ResponsableId,
                $"{a.Responsable.Prenom} {a.Responsable.Nom}",
                a.Responsable.Initiales(),
                a.Responsable.Couleur(),
                a.DateEcheance,
                a.Statut.ToString(),
                a.DateRealisation
            )).ToList(),
            Historique:           n.Historique
                .OrderBy(h => h.DateChangement)
                .Select(h => new HistoriqueNcDto(
                    h.Id,
                    h.AncienStatut.ToString(),
                    h.NouveauStatut.ToString(),
                    h.DateChangement,
                    $"{h.ChangePar.Prenom} {h.ChangePar.Nom}",
                    h.Commentaire
                )).ToList()
        );
    }

    private static int ComputeAvancement(StatutNC statut,
        List<back.Domain.Entities.ActionCorrective> actions) => statut switch
    {
        StatutNC.OUVERTE        => 0,
        StatutNC.ANALYSE        => 25,
        StatutNC.ACTION_EN_COURS when actions.Count == 0 => 50,
        StatutNC.ACTION_EN_COURS => (int)(
            actions.Count(a => a.Statut is StatutAction.REALISEE or StatutAction.VERIFIEE)
            * 100.0 / actions.Count),
        StatutNC.CLOTUREE       => 100,
        _                       => 0
    };
}

// ── Get All Actions Correctives ────────────────────────────────────────────────────
public class GetAllActionsCorrectivesHandler(IApplicationDbContext db)
    : IRequestHandler<GetAllActionsCorrectivesQuery, PagedResult<ActionCorrectiveListItemDto>>
{
    public async Task<PagedResult<ActionCorrectiveListItemDto>> Handle(
        GetAllActionsCorrectivesQuery query, CancellationToken ct)
    {
        var q = db.ActionsCorrectives
            .Include(a => a.NonConformite)
            .Include(a => a.Responsable)
            .Where(a => a.NonConformite.OrganisationId == query.OrganisationId)
            .AsQueryable();

        if (query.NcId.HasValue)
            q = q.Where(a => a.NonConformiteId == query.NcId.Value);

        if (!string.IsNullOrWhiteSpace(query.StatutFilter)
            && Enum.TryParse<StatutAction>(query.StatutFilter, out var sv))
            q = q.Where(a => a.Statut == sv);

        var total = await q.CountAsync(ct);
        var items  = await q
            .OrderByDescending(a => a.DateEcheance)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        var dtos = items.Select(a => new ActionCorrectiveListItemDto(
            Id:                   a.Id,
            NonConformiteId:      a.NonConformiteId,
            NcReference:          a.NonConformite.Reference,
            NcDescription:        a.NonConformite.Description,
            Type:                 a.Type,
            Description:          a.Description,
            ResponsableId:        a.ResponsableId,
            ResponsableNom:       $"{a.Responsable.Prenom} {a.Responsable.Nom}",
            ResponsableInitiales: a.Responsable.Initiales(),
            ResponsableCouleur:   a.Responsable.Couleur(),
            DateEcheance:         a.DateEcheance,
            Statut:               a.Statut.ToString(),
            DateRealisation:      a.DateRealisation
        )).ToList();

        return new PagedResult<ActionCorrectiveListItemDto>(dtos, total, query.Page, query.PageSize);
    }
}

// ── Get Action Corrective By Id ────────────────────────────────────────────────────
public class GetActionCorrectiveByIdHandler(IApplicationDbContext db)
    : IRequestHandler<GetActionCorrectiveByIdQuery, ActionCorrectiveDetailDto>
{
    public async Task<ActionCorrectiveDetailDto> Handle(
        GetActionCorrectiveByIdQuery query, CancellationToken ct)
    {
        var a = await db.ActionsCorrectives
            .Include(x => x.NonConformite)
            .Include(x => x.Responsable)
            .FirstOrDefaultAsync(x => x.Id == query.Id, ct)
            ?? throw new KeyNotFoundException($"ActionCorrective {query.Id} introuvable.");

        return new ActionCorrectiveDetailDto(
            Id:                   a.Id,
            NonConformiteId:      a.NonConformiteId,
            NcReference:          a.NonConformite.Reference,
            NcDescription:        a.NonConformite.Description,
            Type:                 a.Type,
            Description:          a.Description,
            ResponsableId:        a.ResponsableId,
            ResponsableNom:       $"{a.Responsable.Prenom} {a.Responsable.Nom}",
            ResponsableInitiales: a.Responsable.Initiales(),
            ResponsableCouleur:   a.Responsable.Couleur(),
            DateEcheance:         a.DateEcheance,
            Statut:               a.Statut.ToString(),
            DateRealisation:      a.DateRealisation,
            PreuveEnregistrementId: a.PreuveEnregistrementId
        );
    }
}
