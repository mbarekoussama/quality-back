using back.Application.Common.Interfaces;
using back.Application.Indicateurs.DTOs;
using back.Application.Indicateurs.Queries;
using back.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace back.Application.Indicateurs.Handlers;

public class GetIndicateurListHandler(IApplicationDbContext db)
    : IRequestHandler<GetIndicateurListQuery, List<IndicateurListItemDto>>
{
    public async Task<List<IndicateurListItemDto>> Handle(
        GetIndicateurListQuery q, CancellationToken ct)
    {
        var query = db.Indicateurs
            .Where(i => i.OrganisationId == q.OrganisationId)
            .Include(i => i.Processus)
            .Include(i => i.Responsable)
            .Include(i => i.Valeurs).ThenInclude(v => v.SaisiPar)
            .AsNoTracking();

        if (q.ProcessusId.HasValue)
            query = query.Where(i => i.ProcessusId == q.ProcessusId.Value);

        var items = await query
            .OrderBy(i => i.Code)
            .ToListAsync(ct);

        return items.Select(i =>
        {
            var valeurs = i.Valeurs
                .OrderByDescending(v => v.DateMesure)
                .Take(6)
                .OrderBy(v => v.DateMesure)
                .Select(v => new IndicateurValeurDto(
                    v.Id,
                    v.Periode,
                    v.Valeur,
                    v.Commentaire,
                    v.DateMesure,
                    v.SaisiParId,
                    v.SaisiPar.Prenom + " " + v.SaisiPar.Nom,
                    IndicateurMappingHelpers.Initiales(v.SaisiPar.Prenom, v.SaisiPar.Nom),
                    IndicateurMappingHelpers.Couleur(v.SaisiPar.RoleGlobal)
                ))
                .ToList();

            return new IndicateurListItemDto(
                i.Id,
                i.Code,
                i.Nom,
                i.Description,
                i.ProcessusId,
                i.Processus.Nom,
                i.MethodeCalcul,
                i.Unite,
                i.ValeurCible,
                i.SeuilAlerte,
                i.FrequenceMesure.ToString(),
                i.ResponsableId,
                i.Responsable.Prenom + " " + i.Responsable.Nom,
                IndicateurMappingHelpers.Initiales(i.Responsable.Prenom, i.Responsable.Nom),
                IndicateurMappingHelpers.Couleur(i.Responsable.RoleGlobal),
                i.Statut.ToString(),
                i.DateCreation,
                valeurs
            );
        }).ToList();
    }
}

public class GetIndicateurByIdHandler(IApplicationDbContext db)
    : IRequestHandler<GetIndicateurByIdQuery, IndicateurDetailDto>
{
    public async Task<IndicateurDetailDto> Handle(
        GetIndicateurByIdQuery q, CancellationToken ct)
    {
        var i = await db.Indicateurs
            .Include(x => x.Processus)
            .Include(x => x.Responsable)
            .Include(x => x.Valeurs).ThenInclude(v => v.SaisiPar)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == q.Id, ct)
            ?? throw new KeyNotFoundException($"Indicateur {q.Id} introuvable.");

        var valeurs = i.Valeurs
            .OrderBy(v => v.DateMesure)
            .Select(v => new IndicateurValeurDto(
                v.Id,
                v.Periode,
                v.Valeur,
                v.Commentaire,
                v.DateMesure,
                v.SaisiParId,
                v.SaisiPar.Prenom + " " + v.SaisiPar.Nom,
                IndicateurMappingHelpers.Initiales(v.SaisiPar.Prenom, v.SaisiPar.Nom),
                IndicateurMappingHelpers.Couleur(v.SaisiPar.RoleGlobal)
            ))
            .ToList();

        return new IndicateurDetailDto(
            i.Id,
            i.Code,
            i.Nom,
            i.Description,
            i.OrganisationId,
            i.ProcessusId,
            i.Processus.Nom,
            i.MethodeCalcul,
            i.Unite,
            i.ValeurCible,
            i.SeuilAlerte,
            i.FrequenceMesure.ToString(),
            i.ResponsableId,
            i.Responsable.Prenom + " " + i.Responsable.Nom,
            IndicateurMappingHelpers.Initiales(i.Responsable.Prenom, i.Responsable.Nom),
            IndicateurMappingHelpers.Couleur(i.Responsable.RoleGlobal),
            i.Statut.ToString(),
            i.DateCreation,
            valeurs
        );
    }
}

internal static class IndicateurMappingHelpers
{
    public static string Initiales(string prenom, string nom) =>
        (prenom.Length > 0 ? prenom[0].ToString().ToUpper() : "") +
        (nom.Length > 0 ? nom[0].ToString().ToUpper() : "");

    public static string Couleur(RoleGlobal role) =>
        role == RoleGlobal.ADMIN_ORG       ? "#1a5c38" :
        role == RoleGlobal.RESPONSABLE_SMQ ? "#1a5c38" :
        role == RoleGlobal.AUDITEUR        ? "#0f766e" :
        "#2d7a4f";
}
