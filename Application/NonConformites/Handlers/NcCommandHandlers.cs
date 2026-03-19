using back.Application.Common.Interfaces;
using back.Application.NonConformites.Commands;
using back.Domain.Entities;
using back.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace back.Application.NonConformites.Handlers;

// ── Create ──────────────────────────────────────────────────────────────────────
public class CreateNcHandler(IApplicationDbContext db, INotificationService notifications)
    : IRequestHandler<CreateNcCommand, Guid>
{
    public async Task<Guid> Handle(CreateNcCommand cmd, CancellationToken ct)
    {
        // Generate reference: NC-XXX based on count
        var count = await db.NonConformites
            .Where(n => n.OrganisationId == cmd.OrganisationId)
            .CountAsync(ct);
        var reference = $"NC-{(count + 1):D3}";

        var nc = new NonConformite
        {
            OrganisationId             = cmd.OrganisationId,
            ProcessusId                = cmd.ProcessusId,
            Reference                  = reference,
            Description                = cmd.Description,
            Nature                     = cmd.Nature,
            Type                       = cmd.Type,
            Source                     = cmd.Source,
            Gravite                    = cmd.Gravite,
            ResponsableTraitementId    = cmd.ResponsableTraitementId,
            DetecteParId               = cmd.DetecteParId,
            DateDetection              = DateTime.UtcNow,
            DateEcheance               = DateTimeHelpers.NormalizeUtc(cmd.DateEcheance),
            Statut                     = StatutNC.OUVERTE
        };

        db.NonConformites.Add(nc);

        // Auto-add history entry
        db.HistoriquesNC.Add(new HistoriqueNC
        {
            NonConformiteId = nc.Id,
            AncienStatut    = StatutNC.OUVERTE,
            NouveauStatut   = StatutNC.OUVERTE,
            ChangeParId     = cmd.DetecteParId,
            Commentaire     = "Création de la non-conformité"
        });

        await db.SaveChangesAsync(ct);

        var responsableQualiteIds = await db.Utilisateurs
            .Where(u =>
                u.Actif &&
                u.OrganisationId == cmd.OrganisationId &&
                u.RoleGlobal == RoleGlobal.RESPONSABLE_SMQ)
            .Select(u => u.Id)
            .ToListAsync(ct);

        var piloteProcessusId = await db.Processus
            .Where(p => p.Id == cmd.ProcessusId)
            .Select(p => p.PiloteId)
            .FirstOrDefaultAsync(ct);

        var recipients = responsableQualiteIds
            .Append(piloteProcessusId)
            .Distinct()
            .ToArray();

        await notifications.NotifyUsersAsync(
            cmd.OrganisationId,
            recipients,
            NotificationType.NON_CONFORMITE,
            cmd.Gravite == GraviteNC.CRITIQUE ? NotificationPriority.CRITICAL : NotificationPriority.WARNING,
            $"Nouvelle NC {reference}",
            "Une non-conformité a été enregistrée et nécessite un suivi.",
            "/non-conformites",
            ct);

        return nc.Id;
    }
}

// ── Update ───────────────────────────────────────────────────────────────────────
public class UpdateNcHandler(IApplicationDbContext db)
    : IRequestHandler<UpdateNcCommand>
{
    public async Task Handle(UpdateNcCommand cmd, CancellationToken ct)
    {
        var nc = await db.NonConformites.FindAsync([cmd.Id], ct)
            ?? throw new KeyNotFoundException($"NC {cmd.Id} introuvable.");

        nc.Description              = cmd.Description;
        nc.Nature                   = cmd.Nature;
        nc.Type                     = cmd.Type;
        nc.Source                   = cmd.Source;
        nc.Gravite                  = cmd.Gravite;
        nc.ResponsableTraitementId  = cmd.ResponsableTraitementId;
        nc.DateEcheance             = DateTimeHelpers.NormalizeUtc(cmd.DateEcheance);

        await db.SaveChangesAsync(ct);
    }
}

// ── Delete ────────────────────────────────────────────────────────────────────────
public class DeleteNcHandler(IApplicationDbContext db)
    : IRequestHandler<DeleteNcCommand>
{
    public async Task Handle(DeleteNcCommand cmd, CancellationToken ct)
    {
        var nc = await db.NonConformites.FindAsync([cmd.Id], ct)
            ?? throw new KeyNotFoundException($"NC {cmd.Id} introuvable.");

        db.NonConformites.Remove(nc);
        await db.SaveChangesAsync(ct);
    }
}

// ── Update Statut ─────────────────────────────────────────────────────────────────
public class UpdateNcStatutHandler(IApplicationDbContext db)
    : IRequestHandler<UpdateNcStatutCommand>
{
    public async Task Handle(UpdateNcStatutCommand cmd, CancellationToken ct)
    {
        var nc = await db.NonConformites.FindAsync([cmd.Id], ct)
            ?? throw new KeyNotFoundException($"NC {cmd.Id} introuvable.");

        var ancien = nc.Statut;
        nc.Statut = cmd.NouveauStatut;

        db.HistoriquesNC.Add(new HistoriqueNC
        {
            NonConformiteId = nc.Id,
            AncienStatut    = ancien,
            NouveauStatut   = cmd.NouveauStatut,
            ChangeParId     = cmd.ChangeParId,
            Commentaire     = cmd.Commentaire
        });

        await db.SaveChangesAsync(ct);
    }
}

// ── Add Analyse de Cause ──────────────────────────────────────────────────────────
public class AddAnalyseCauseHandler(IApplicationDbContext db)
    : IRequestHandler<AddAnalyseCauseCommand, Guid>
{
    public async Task<Guid> Handle(AddAnalyseCauseCommand cmd, CancellationToken ct)
    {
        var nc = await db.NonConformites.FindAsync([cmd.NcId], ct)
            ?? throw new KeyNotFoundException($"NC {cmd.NcId} introuvable.");

        var analyse = new AnalyseCauseNC
        {
            NonConformiteId = cmd.NcId,
            MethodeAnalyse  = cmd.MethodeAnalyse,
            Description     = cmd.Description,
            AnalyseParId    = cmd.AnalyseParId
        };

        db.AnalysesCausesNC.Add(analyse);

        // Auto-advance statut to ANALYSE if still OUVERTE
        if (nc.Statut == StatutNC.OUVERTE)
        {
            db.HistoriquesNC.Add(new HistoriqueNC
            {
                NonConformiteId = nc.Id,
                AncienStatut    = nc.Statut,
                NouveauStatut   = StatutNC.ANALYSE,
                ChangeParId     = cmd.AnalyseParId,
                Commentaire     = "Analyse de cause ajoutée"
            });
            nc.Statut = StatutNC.ANALYSE;
        }

        await db.SaveChangesAsync(ct);
        return analyse.Id;
    }
}

// ── Add Action Corrective ─────────────────────────────────────────────────────────
public class AddActionCorrectiveHandler(IApplicationDbContext db, INotificationService notifications)
    : IRequestHandler<AddActionCorrectiveCommand, Guid>
{
    public async Task<Guid> Handle(AddActionCorrectiveCommand cmd, CancellationToken ct)
    {
        var nc = await db.NonConformites.FindAsync([cmd.NcId], ct)
            ?? throw new KeyNotFoundException($"NC {cmd.NcId} introuvable.");

        var action = new ActionCorrective
        {
            NonConformiteId = cmd.NcId,
            Type            = cmd.Type,
            Description     = cmd.Description,
            ResponsableId   = cmd.ResponsableId,
            DateEcheance    = DateTimeHelpers.NormalizeUtc(cmd.DateEcheance),
            Statut          = StatutAction.PLANIFIEE
        };

        db.ActionsCorrectives.Add(action);

        // Auto-advance statut to ACTION_EN_COURS if ANALYSE or OUVERTE
        if (nc.Statut is StatutNC.OUVERTE or StatutNC.ANALYSE)
        {
            db.HistoriquesNC.Add(new HistoriqueNC
            {
                NonConformiteId = nc.Id,
                AncienStatut    = nc.Statut,
                NouveauStatut   = StatutNC.ACTION_EN_COURS,
                ChangeParId     = cmd.ResponsableId,
                Commentaire     = "Action corrective planifiée"
            });
            nc.Statut = StatutNC.ACTION_EN_COURS;
        }

        await db.SaveChangesAsync(ct);

        var responsableQualiteIds = await db.Utilisateurs
            .Where(u =>
                u.Actif &&
                u.OrganisationId == nc.OrganisationId &&
                u.RoleGlobal == RoleGlobal.RESPONSABLE_SMQ)
            .Select(u => u.Id)
            .ToListAsync(ct);

        var recipients = responsableQualiteIds
            .Append(cmd.ResponsableId)
            .Distinct()
            .ToArray();

        await notifications.NotifyUsersAsync(
            nc.OrganisationId,
            recipients,
            NotificationType.ACTION_CORRECTIVE,
            NotificationPriority.WARNING,
            "Nouvelle action corrective",
            $"Une action corrective a été planifiée pour la NC {nc.Reference}.",
            "/actions-correctives",
            ct);

        return action.Id;
    }
}

// ── Update Action Statut ──────────────────────────────────────────────────────────
public class UpdateActionCorrectiveStatutHandler(IApplicationDbContext db, INotificationService notifications)
    : IRequestHandler<UpdateActionCorrectiveStatutCommand>
{
    public async Task Handle(UpdateActionCorrectiveStatutCommand cmd, CancellationToken ct)
    {
        var action = await db.ActionsCorrectives
            .Include(a => a.NonConformite)
            .FirstOrDefaultAsync(a => a.Id == cmd.ActionId, ct)
            ?? throw new KeyNotFoundException($"ActionCorrective {cmd.ActionId} introuvable.");

        action.Statut = cmd.NouveauStatut;
        if (cmd.NouveauStatut == StatutAction.REALISEE)
            action.DateRealisation = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);

        var organisationId = action.NonConformite.OrganisationId;
        var responsableQualiteIds = await db.Utilisateurs
            .Where(u =>
                u.Actif &&
                u.OrganisationId == organisationId &&
                u.RoleGlobal == RoleGlobal.RESPONSABLE_SMQ)
            .Select(u => u.Id)
            .ToListAsync(ct);

        var priority = cmd.NouveauStatut is StatutAction.REALISEE or StatutAction.VERIFIEE
            ? NotificationPriority.INFO
            : NotificationPriority.WARNING;

        await notifications.NotifyUsersAsync(
            organisationId,
            responsableQualiteIds.Append(action.ResponsableId),
            NotificationType.ACTION_CORRECTIVE,
            priority,
            "Mise à jour action corrective",
            $"L'action corrective liée à {action.NonConformite.Reference} est passée au statut {cmd.NouveauStatut}.",
            "/actions-correctives",
            ct);
    }
}

// ── Update Action Corrective (full) ───────────────────────────────────────────────
public class UpdateActionCorrectiveHandler(IApplicationDbContext db)
    : IRequestHandler<UpdateActionCorrectiveCommand>
{
    public async Task Handle(UpdateActionCorrectiveCommand cmd, CancellationToken ct)
    {
        var action = await db.ActionsCorrectives.FindAsync([cmd.Id], ct)
            ?? throw new KeyNotFoundException($"ActionCorrective {cmd.Id} introuvable.");

        action.Type           = cmd.Type;
        action.Description    = cmd.Description;
        action.ResponsableId  = cmd.ResponsableId;
        action.DateEcheance   = DateTimeHelpers.NormalizeUtc(cmd.DateEcheance);

        await db.SaveChangesAsync(ct);
    }
}

// ── Delete Action Corrective ──────────────────────────────────────────────────────
public class DeleteActionCorrectiveHandler(IApplicationDbContext db)
    : IRequestHandler<DeleteActionCorrectiveCommand>
{
    public async Task Handle(DeleteActionCorrectiveCommand cmd, CancellationToken ct)
    {
        var action = await db.ActionsCorrectives.FindAsync([cmd.Id], ct)
            ?? throw new KeyNotFoundException($"ActionCorrective {cmd.Id} introuvable.");

        db.ActionsCorrectives.Remove(action);
        await db.SaveChangesAsync(ct);
    }
}

internal static class DateTimeHelpers
{
    public static DateTime NormalizeUtc(DateTime value) =>
        value.Kind switch
        {
            DateTimeKind.Utc   => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _                  => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
}
