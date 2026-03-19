using back.Application.Common.Interfaces;
using back.Application.Indicateurs.Commands;
using back.Domain.Entities;
using back.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace back.Application.Indicateurs.Handlers;

public class CreateIndicateurHandler(IApplicationDbContext db)
    : IRequestHandler<CreateIndicateurCommand, Guid>
{
    public async Task<Guid> Handle(CreateIndicateurCommand cmd, CancellationToken ct)
    {
        var indicateur = new Indicateur
        {
            OrganisationId = cmd.OrganisationId,
            ProcessusId    = cmd.ProcessusId,
            Code           = cmd.Code.ToUpper(),
            Nom            = cmd.Nom,
            Description    = cmd.Description,
            MethodeCalcul  = cmd.MethodeCalcul,
            Unite          = cmd.Unite,
            ValeurCible    = cmd.ValeurCible,
            SeuilAlerte    = cmd.SeuilAlerte,
            FrequenceMesure = cmd.FrequenceMesure,
            ResponsableId  = cmd.ResponsableId,
            Statut         = StatutIndicateur.ACTIF,
            DateCreation   = DateTime.UtcNow
        };

        db.Indicateurs.Add(indicateur);
        await db.SaveChangesAsync(ct);
        return indicateur.Id;
    }
}

public class UpdateIndicateurHandler(IApplicationDbContext db)
    : IRequestHandler<UpdateIndicateurCommand>
{
    public async Task Handle(UpdateIndicateurCommand cmd, CancellationToken ct)
    {
        var indicateur = await db.Indicateurs.FindAsync([cmd.Id], ct)
            ?? throw new KeyNotFoundException($"Indicateur {cmd.Id} introuvable.");

        indicateur.ProcessusId     = cmd.ProcessusId;
        indicateur.Code            = cmd.Code.ToUpper();
        indicateur.Nom             = cmd.Nom;
        indicateur.Description     = cmd.Description;
        indicateur.MethodeCalcul   = cmd.MethodeCalcul;
        indicateur.Unite           = cmd.Unite;
        indicateur.ValeurCible     = cmd.ValeurCible;
        indicateur.SeuilAlerte     = cmd.SeuilAlerte;
        indicateur.FrequenceMesure = cmd.FrequenceMesure;
        indicateur.ResponsableId   = cmd.ResponsableId;
        indicateur.Statut          = cmd.Statut;

        await db.SaveChangesAsync(ct);
    }
}

public class DeleteIndicateurHandler(IApplicationDbContext db)
    : IRequestHandler<DeleteIndicateurCommand>
{
    public async Task Handle(DeleteIndicateurCommand cmd, CancellationToken ct)
    {
        var indicateur = await db.Indicateurs.FindAsync([cmd.Id], ct)
            ?? throw new KeyNotFoundException($"Indicateur {cmd.Id} introuvable.");

        db.Indicateurs.Remove(indicateur);
        await db.SaveChangesAsync(ct);
    }
}

public class AddIndicateurValeurHandler(IApplicationDbContext db, INotificationService notifications)
    : IRequestHandler<AddIndicateurValeurCommand, Guid>
{
    public async Task<Guid> Handle(AddIndicateurValeurCommand cmd, CancellationToken ct)
    {
        var indicateur = await db.Indicateurs
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == cmd.IndicateurId, ct)
            ?? throw new KeyNotFoundException($"Indicateur {cmd.IndicateurId} introuvable.");

        var valeur = new IndicateurValeur
        {
            OrganisationId = indicateur.OrganisationId,
            IndicateurId   = indicateur.Id,
            Periode        = cmd.Periode,
            Valeur         = cmd.Valeur,
            Commentaire    = cmd.Commentaire,
            DateMesure     = DateTimeHelpers.NormalizeUtc(cmd.DateMesure ?? DateTime.UtcNow),
            SaisiParId     = cmd.SaisiParId
        };

        db.IndicateursValeurs.Add(valeur);
        await db.SaveChangesAsync(ct);

        if (cmd.Valeur < indicateur.ValeurCible)
        {
            var isCritical = cmd.Valeur <= indicateur.SeuilAlerte;
            var priority = isCritical ? NotificationPriority.CRITICAL : NotificationPriority.WARNING;

            var title = isCritical
                ? $"Alerte critique indicateur {indicateur.Code}"
                : $"Alerte indicateur {indicateur.Code}";

            var message =
                $"Valeur mesurée: {cmd.Valeur} {indicateur.Unite}. Cible: {indicateur.ValeurCible}. " +
                $"Fréquence: {indicateur.FrequenceMesure}.";

            await notifications.NotifyRoleAsync(
                indicateur.OrganisationId,
                RoleGlobal.RESPONSABLE_SMQ,
                NotificationType.INDICATEUR,
                priority,
                title,
                message,
                "/indicateurs",
                ct);
        }

        return valeur.Id;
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
