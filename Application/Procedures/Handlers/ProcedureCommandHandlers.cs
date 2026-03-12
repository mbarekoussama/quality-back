using back.Application.Common.Interfaces;
using back.Application.Procedures.Commands;
using back.Domain.Entities;
using back.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace back.Application.Procedures.Handlers;

public class CreateProcedureHandler(IApplicationDbContext db)
    : IRequestHandler<CreateProcedureCommand, Guid>
{
    public async Task<Guid> Handle(CreateProcedureCommand cmd, CancellationToken ct)
    {
        var procedure = new Procedure
        {
            OrganisationId     = cmd.OrganisationId,
            ProcessusId        = cmd.ProcessusId,
            Code               = cmd.Code.ToUpper(),
            Titre              = cmd.Titre,
            Objectif           = cmd.Objectif,
            DomaineApplication = cmd.DomaineApplication,
            Description        = cmd.Description,
            ResponsableId      = cmd.ResponsableId,
            Statut             = StatutProcedure.ACTIF,
            DateCreation       = DateTime.UtcNow
        };

        db.Procedures.Add(procedure);
        await db.SaveChangesAsync(ct);
        return procedure.Id;
    }
}

public class UpdateProcedureHandler(IApplicationDbContext db)
    : IRequestHandler<UpdateProcedureCommand>
{
    public async Task Handle(UpdateProcedureCommand cmd, CancellationToken ct)
    {
        var procedure = await db.Procedures.FindAsync([cmd.Id], ct)
            ?? throw new KeyNotFoundException($"Procédure {cmd.Id} introuvable.");

        procedure.ProcessusId        = cmd.ProcessusId;
        procedure.Code               = cmd.Code.ToUpper();
        procedure.Titre              = cmd.Titre;
        procedure.Objectif           = cmd.Objectif;
        procedure.DomaineApplication = cmd.DomaineApplication;
        procedure.Description        = cmd.Description;
        procedure.ResponsableId      = cmd.ResponsableId;
        procedure.Statut             = cmd.Statut;

        await db.SaveChangesAsync(ct);
    }
}

public class DeleteProcedureHandler(IApplicationDbContext db)
    : IRequestHandler<DeleteProcedureCommand>
{
    public async Task Handle(DeleteProcedureCommand cmd, CancellationToken ct)
    {
        var procedure = await db.Procedures.FindAsync([cmd.Id], ct)
            ?? throw new KeyNotFoundException($"Procédure {cmd.Id} introuvable.");

        db.Procedures.Remove(procedure);
        await db.SaveChangesAsync(ct);
    }
}
