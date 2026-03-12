using back.Application.Common.Models;
using back.Application.Common.Interfaces;
using back.Application.Procedures.DTOs;
using back.Application.Procedures.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace back.Application.Procedures.Handlers;

public class GetProceduresListHandler(IApplicationDbContext db)
    : IRequestHandler<GetProceduresListQuery, PagedResult<ProcedureListItemDto>>
{
    public async Task<PagedResult<ProcedureListItemDto>> Handle(
        GetProceduresListQuery q, CancellationToken ct)
    {
        var query = db.Procedures
            .Include(p => p.Processus)
            .Include(p => p.Responsable)
            .Include(p => p.Instructions)
            .Where(p => p.OrganisationId == q.OrganisationId);

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.ToLower();
            query = query.Where(p =>
                p.Code.ToLower().Contains(s) ||
                p.Titre.ToLower().Contains(s) ||
                p.Objectif.ToLower().Contains(s));
        }

        if (q.ProcessusId.HasValue)
            query = query.Where(p => p.ProcessusId == q.ProcessusId);

        if (q.Statut.HasValue)
            query = query.Where(p => p.Statut == q.Statut);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(p => p.Code)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(p => new ProcedureListItemDto(
                p.Id,
                p.Code,
                p.Titre,
                p.Objectif,
                p.Processus.Code,
                p.Processus.Nom,
                p.Responsable.Prenom + " " + p.Responsable.Nom,
                p.Statut.ToString(),
                p.DateCreation,
                p.Instructions.Count
            ))
            .ToListAsync(ct);

        return new PagedResult<ProcedureListItemDto>(items, total, q.Page, q.PageSize);
    }
}

public class GetProcedureByIdHandler(IApplicationDbContext db)
    : IRequestHandler<GetProcedureByIdQuery, ProcedureDto>
{
    public async Task<ProcedureDto> Handle(
        GetProcedureByIdQuery q, CancellationToken ct)
    {
        var p = await db.Procedures
            .Include(x => x.Processus)
            .Include(x => x.Responsable)
            .Include(x => x.Instructions)
            .FirstOrDefaultAsync(x => x.Id == q.Id, ct)
            ?? throw new KeyNotFoundException($"Procédure {q.Id} introuvable.");

        return new ProcedureDto(
            p.Id,
            p.OrganisationId,
            p.ProcessusId,
            p.Processus.Code,
            p.Processus.Nom,
            p.Code,
            p.Titre,
            p.Objectif,
            p.DomaineApplication,
            p.Description,
            p.ResponsableId,
            p.Responsable.Prenom + " " + p.Responsable.Nom,
            p.Statut.ToString(),
            p.DateCreation,
            p.Instructions
                .OrderBy(i => i.Code)
                .Select(i => new InstructionDto(
                    i.Id, i.Code, i.Titre, i.Description, i.Statut.ToString(), i.DateCreation))
                .ToList()
        );
    }
}
