using back.Application.Common.Interfaces;
using back.Application.Processus.Commands;
using back.Domain.Entities;
using back.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace back.Application.Processus.Handlers;

public class CreateProcessusHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser)
    : IRequestHandler<CreateProcessusCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateProcessusCommand cmd, CancellationToken ct)
    {
        var processus = new Domain.Entities.Processus
        {
            OrganisationId = cmd.OrganisationId,
            Code           = cmd.Code.ToUpper(),
            Nom            = cmd.Nom,
            Description    = cmd.Description,
            Type           = cmd.Type,
            Finalites      = cmd.Finalites,
            Perimetres     = cmd.Perimetres,
            Fournisseurs   = cmd.Fournisseurs,
            Clients        = cmd.Clients,
            DonneesEntree  = cmd.DonneesEntree,
            DonneesSortie  = cmd.DonneesSortie,
            Objectifs      = cmd.Objectifs,
            PiloteId       = cmd.PiloteId,
            Statut         = StatutProcessus.ACTIF
        };

        db.Processus.Add(processus);

        // Auto-ajouter le pilote comme acteur PILOTE
        var acteur = new ProcessusActeur
        {
            OrganisationId  = cmd.OrganisationId,
            ProcessusId     = processus.Id,
            UtilisateurId   = cmd.PiloteId,
            TypeActeur      = TypeActeur.PILOTE,
            DateAffectation = DateTime.UtcNow
        };
        db.ProcessusActeurs.Add(acteur);

        await db.SaveChangesAsync(ct);
        return processus.Id;
    }
}

public class UpdateProcessusHandler(IApplicationDbContext db)
    : IRequestHandler<UpdateProcessusCommand>
{
    public async Task Handle(
        UpdateProcessusCommand cmd, CancellationToken ct)
    {
        var processus = await db.Processus
            .FindAsync([cmd.Id], ct)
            ?? throw new KeyNotFoundException($"Processus {cmd.Id} introuvable.");

        processus.Code          = cmd.Code.ToUpper();
        processus.Nom           = cmd.Nom;
        processus.Description   = cmd.Description;
        processus.Type          = cmd.Type;
        processus.Statut        = cmd.Statut;
        processus.Finalites     = cmd.Finalites;
        processus.Perimetres    = cmd.Perimetres;
        processus.Fournisseurs  = cmd.Fournisseurs;
        processus.Clients       = cmd.Clients;
        processus.DonneesEntree = cmd.DonneesEntree;
        processus.DonneesSortie = cmd.DonneesSortie;
        processus.Objectifs     = cmd.Objectifs;
        processus.PiloteId      = cmd.PiloteId;

        await db.SaveChangesAsync(ct);
    }
}

public class DeleteProcessusHandler(IApplicationDbContext db)
    : IRequestHandler<DeleteProcessusCommand>
{
    public async Task Handle(
        DeleteProcessusCommand cmd, CancellationToken ct)
    {
        var processus = await db.Processus
            .FindAsync([cmd.Id], ct)
            ?? throw new KeyNotFoundException($"Processus {cmd.Id} introuvable.");

        db.Processus.Remove(processus);
        await db.SaveChangesAsync(ct);
    }
}

public class AjouterActeurHandler(IApplicationDbContext db)
    : IRequestHandler<AjouterActeurCommand, Guid>
{
    public async Task<Guid> Handle(
        AjouterActeurCommand cmd, CancellationToken ct)
    {
        var acteur = new ProcessusActeur
        {
            OrganisationId  = cmd.OrganisationId,
            ProcessusId     = cmd.ProcessusId,
            UtilisateurId   = cmd.UtilisateurId,
            TypeActeur      = cmd.TypeActeur,
            DateAffectation = DateTime.UtcNow
        };
        db.ProcessusActeurs.Add(acteur);
        await db.SaveChangesAsync(ct);
        return acteur.Id;
    }
}

public class RetirerActeurHandler(IApplicationDbContext db)
    : IRequestHandler<RetirerActeurCommand>
{
    public async Task Handle(
        RetirerActeurCommand cmd, CancellationToken ct)
    {
        var acteur = await db.ProcessusActeurs
            .FirstOrDefaultAsync(
                a => a.ProcessusId   == cmd.ProcessusId &&
                     a.UtilisateurId == cmd.UtilisateurId, ct)
            ?? throw new KeyNotFoundException("Acteur introuvable.");

        db.ProcessusActeurs.Remove(acteur);
        await db.SaveChangesAsync(ct);
    }
}
