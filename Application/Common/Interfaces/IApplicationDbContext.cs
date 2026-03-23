using back.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using ProcessusEntity = back.Domain.Entities.Processus;

namespace back.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Organisation>               Organisations               { get; }
    DbSet<Utilisateur>                Utilisateurs                { get; }
    DbSet<ProcessusEntity>            Processus                   { get; }
    DbSet<ProcessusActeur>            ProcessusActeurs            { get; }
    DbSet<Procedure>                  Procedures                  { get; }
    DbSet<Instruction>                Instructions                { get; }
    DbSet<Indicateur>                 Indicateurs                 { get; }
    DbSet<IndicateurValeur>           IndicateursValeurs          { get; }
    DbSet<PointControle>              PointsControle              { get; }
    DbSet<EvaluationPointControle>    EvaluationsPointControle    { get; }
    DbSet<Document>                   Documents                   { get; }
    DbSet<VersionDocument>            VersionsDocument            { get; }
    DbSet<Enregistrement>             Enregistrements             { get; }
    DbSet<NonConformite>              NonConformites              { get; }
    DbSet<AnalyseCauseNC>             AnalysesCausesNC            { get; }
    DbSet<ActionCorrective>           ActionsCorrectives          { get; }
    DbSet<HistoriqueNC>               HistoriquesNC               { get; }
    DbSet<Notification>               Notifications               { get; }
    DbSet<NotificationPreference>     NotificationPreferences     { get; }
    DbSet<PlatformSettings>           PlatformSettings            { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
