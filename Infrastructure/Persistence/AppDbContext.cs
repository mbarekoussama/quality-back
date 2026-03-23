using back.Application.Common.Interfaces;
using back.Domain.Entities;
using back.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;
using ProcessusEntity = back.Domain.Entities.Processus;

namespace back.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<Organisation> Organisations => Set<Organisation>();
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<ProcessusEntity> Processus => Set<ProcessusEntity>();
    public DbSet<ProcessusActeur> ProcessusActeurs => Set<ProcessusActeur>();
    public DbSet<Procedure> Procedures => Set<Procedure>();
    public DbSet<Instruction> Instructions => Set<Instruction>();
    public DbSet<Indicateur> Indicateurs => Set<Indicateur>();
    public DbSet<IndicateurValeur> IndicateursValeurs => Set<IndicateurValeur>();
    public DbSet<PointControle> PointsControle => Set<PointControle>();
    public DbSet<EvaluationPointControle> EvaluationsPointControle => Set<EvaluationPointControle>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<VersionDocument> VersionsDocument => Set<VersionDocument>();
    public DbSet<Enregistrement> Enregistrements => Set<Enregistrement>();
    public DbSet<NonConformite> NonConformites => Set<NonConformite>();
    public DbSet<AnalyseCauseNC> AnalysesCausesNC => Set<AnalyseCauseNC>();
    public DbSet<ActionCorrective> ActionsCorrectives => Set<ActionCorrective>();
    public DbSet<HistoriqueNC> HistoriquesNC => Set<HistoriqueNC>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationPreference> NotificationPreferences => Set<NotificationPreference>();
    public DbSet<PlatformSettings> PlatformSettings => Set<PlatformSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ProcessusConfiguration).Assembly);
    }
}
