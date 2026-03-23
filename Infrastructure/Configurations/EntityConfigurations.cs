using back.Domain.Entities;
using back.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Linq;
using System.Text.Json;

namespace back.Infrastructure.Configurations;

public class OrganisationConfiguration : IEntityTypeConfiguration<Organisation>
{
    public void Configure(EntityTypeBuilder<Organisation> b)
    {
        b.HasKey(o => o.Id);
        b.Property(o => o.Nom).IsRequired().HasMaxLength(200);
        b.Property(o => o.Code).IsRequired().HasMaxLength(20);
        b.HasIndex(o => o.Code).IsUnique();
        b.Property(o => o.Type).HasConversion<string>().HasMaxLength(20);
        b.Property(o => o.Statut).HasConversion<string>().HasMaxLength(20);
        b.ToTable("Organisations");
    }
}

public class UtilisateurConfiguration : IEntityTypeConfiguration<Utilisateur>
{
    public void Configure(EntityTypeBuilder<Utilisateur> b)
    {
        b.HasKey(u => u.Id);
        b.Property(u => u.Nom).IsRequired().HasMaxLength(100);
        b.Property(u => u.Prenom).IsRequired().HasMaxLength(100);
        b.Property(u => u.Email).IsRequired().HasMaxLength(200);
        b.HasIndex(u => u.Email).IsUnique();
        b.Property(u => u.RoleGlobal).HasConversion<string>().HasMaxLength(30);
        b.HasOne(u => u.Organisation)
            .WithMany(o => o.Utilisateurs)
            .HasForeignKey(u => u.OrganisationId)
            .OnDelete(DeleteBehavior.Cascade);
        b.ToTable("Utilisateurs");
    }
}

public class ProcessusConfiguration : IEntityTypeConfiguration<Domain.Entities.Processus>
{
    private static readonly JsonSerializerOptions _jsonOpts = new();
    private static readonly ValueComparer<List<string>> _listComparer =
        new(
            (a, b) => a != null && b != null ? a.SequenceEqual(b) : a == b,
            list => list == null
                ? 0
                : list.Aggregate(0, (hash, item) => HashCode.Combine(hash, item == null ? 0 : item.GetHashCode())),
            list => list == null ? new List<string>() : list.ToList());

    public void Configure(EntityTypeBuilder<Domain.Entities.Processus> b)
    {
        b.HasKey(p => p.Id);
        b.Property(p => p.Code).IsRequired().HasMaxLength(10);
        b.HasIndex(p => new { p.OrganisationId, p.Code }).IsUnique();
        b.Property(p => p.Nom).IsRequired().HasMaxLength(200);

        b.Property(p => p.Type).HasConversion<string>().HasMaxLength(20);
        b.Property(p => p.Statut).HasConversion<string>().HasMaxLength(20);

        ConfigJsonList(b, p => p.Finalites);
        ConfigJsonList(b, p => p.Perimetres);
        ConfigJsonList(b, p => p.Fournisseurs);
        ConfigJsonList(b, p => p.Clients);
        ConfigJsonList(b, p => p.DonneesEntree);
        ConfigJsonList(b, p => p.DonneesSortie);
        ConfigJsonList(b, p => p.Objectifs);

        b.HasOne(p => p.Organisation)
            .WithMany(o => o.Processus)
            .HasForeignKey(p => p.OrganisationId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(p => p.Pilote)
            .WithMany()
            .HasForeignKey(p => p.PiloteId)
            .OnDelete(DeleteBehavior.Restrict);

        b.ToTable("Processus");
    }

    private static void ConfigJsonList(
        EntityTypeBuilder<Domain.Entities.Processus> b,
        System.Linq.Expressions.Expression<System.Func<Domain.Entities.Processus, List<string>>> prop)
    {
        var property = b.Property(prop)
            .HasConversion(
                v => JsonSerializer.Serialize(v, _jsonOpts),
                v => JsonSerializer.Deserialize<List<string>>(v, _jsonOpts) ?? new List<string>())
            .HasColumnType("text");

        property.Metadata.SetValueComparer(_listComparer);
    }
}

public class ProcessusActeurConfiguration : IEntityTypeConfiguration<ProcessusActeur>
{
    public void Configure(EntityTypeBuilder<ProcessusActeur> b)
    {
        b.HasKey(pa => pa.Id);
        b.HasIndex(pa => new { pa.ProcessusId, pa.UtilisateurId }).IsUnique();
        b.Property(pa => pa.TypeActeur).HasConversion<string>().HasMaxLength(20);

        b.HasOne(pa => pa.Processus)
            .WithMany(p => p.Acteurs)
            .HasForeignKey(pa => pa.ProcessusId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(pa => pa.Utilisateur)
            .WithMany()
            .HasForeignKey(pa => pa.UtilisateurId)
            .OnDelete(DeleteBehavior.Restrict);

        b.ToTable("ProcessusActeurs");
    }
}

public class ProcedureConfiguration : IEntityTypeConfiguration<Procedure>
{
    public void Configure(EntityTypeBuilder<Procedure> b)
    {
        b.HasKey(p => p.Id);
        b.Property(p => p.Code).IsRequired().HasMaxLength(20);
        b.Property(p => p.Titre).IsRequired().HasMaxLength(200);
        b.Property(p => p.Statut).HasConversion<string>().HasMaxLength(20);

        b.HasOne(p => p.Processus)
            .WithMany(pr => pr.Procedures)
            .HasForeignKey(p => p.ProcessusId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(p => p.Responsable)
            .WithMany()
            .HasForeignKey(p => p.ResponsableId)
            .OnDelete(DeleteBehavior.Restrict);

        b.ToTable("Procedures");
    }
}

public class InstructionConfiguration : IEntityTypeConfiguration<Instruction>
{
    public void Configure(EntityTypeBuilder<Instruction> b)
    {
        b.HasKey(i => i.Id);
        b.Property(i => i.Code).IsRequired().HasMaxLength(20);
        b.Property(i => i.Titre).IsRequired().HasMaxLength(200);
        b.Property(i => i.Statut).HasConversion<string>().HasMaxLength(20);

        b.HasOne(i => i.Procedure)
            .WithMany(p => p.Instructions)
            .HasForeignKey(i => i.ProcedureId)
            .OnDelete(DeleteBehavior.Cascade);

        b.ToTable("Instructions");
    }
}

public class IndicateurConfiguration : IEntityTypeConfiguration<Indicateur>
{
    public void Configure(EntityTypeBuilder<Indicateur> b)
    {
        b.HasKey(i => i.Id);
        b.Property(i => i.Code).IsRequired().HasMaxLength(20);
        b.Property(i => i.Nom).IsRequired().HasMaxLength(200);
        b.Property(i => i.FrequenceMesure).HasConversion<string>().HasMaxLength(20);
        b.Property(i => i.Statut).HasConversion<string>().HasMaxLength(20);

        b.HasOne(i => i.Processus)
            .WithMany(p => p.Indicateurs)
            .HasForeignKey(i => i.ProcessusId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(i => i.Responsable)
            .WithMany()
            .HasForeignKey(i => i.ResponsableId)
            .OnDelete(DeleteBehavior.Restrict);

        b.ToTable("Indicateurs");
    }
}

public class IndicateurValeurConfiguration : IEntityTypeConfiguration<IndicateurValeur>
{
    public void Configure(EntityTypeBuilder<IndicateurValeur> b)
    {
        b.HasKey(v => v.Id);
        b.HasOne(v => v.Indicateur)
            .WithMany(i => i.Valeurs)
            .HasForeignKey(v => v.IndicateurId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasOne(v => v.SaisiPar)
            .WithMany()
            .HasForeignKey(v => v.SaisiParId)
            .OnDelete(DeleteBehavior.Restrict);
        b.ToTable("IndicateursValeurs");
    }
}

public class PointControleConfiguration : IEntityTypeConfiguration<PointControle>
{
    public void Configure(EntityTypeBuilder<PointControle> b)
    {
        b.HasKey(pc => pc.Id);
        b.Property(pc => pc.Nom).IsRequired().HasMaxLength(200);
        b.Property(pc => pc.Type).HasConversion<string>().HasMaxLength(30);
        b.Property(pc => pc.Frequence).HasConversion<string>().HasMaxLength(20);

        b.HasOne(pc => pc.Processus)
            .WithMany(p => p.PointsControle)
            .HasForeignKey(pc => pc.ProcessusId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(pc => pc.Responsable)
            .WithMany()
            .HasForeignKey(pc => pc.ResponsableId)
            .OnDelete(DeleteBehavior.Restrict);

        b.ToTable("PointsControle");
    }
}

public class EvaluationPointControleConfiguration : IEntityTypeConfiguration<EvaluationPointControle>
{
    public void Configure(EntityTypeBuilder<EvaluationPointControle> b)
    {
        b.HasKey(e => e.Id);
        b.HasOne(e => e.PointControle)
            .WithMany(pc => pc.Evaluations)
            .HasForeignKey(e => e.PointControleId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasOne(e => e.EvaluePar)
            .WithMany()
            .HasForeignKey(e => e.EvalueParId)
            .OnDelete(DeleteBehavior.Restrict);
        b.ToTable("EvaluationsPointControle");
    }
}

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> b)
    {
        b.HasKey(d => d.Id);
        b.Property(d => d.Code).IsRequired().HasMaxLength(20);
        b.Property(d => d.Titre).IsRequired().HasMaxLength(200);
        b.Property(d => d.TypeDocument).HasConversion<string>().HasMaxLength(20);

        b.HasOne(d => d.Processus)
            .WithMany(p => p.Documents)
            .HasForeignKey(d => d.ProcessusId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        b.ToTable("Documents");
    }
}

public class VersionDocumentConfiguration : IEntityTypeConfiguration<VersionDocument>
{
    public void Configure(EntityTypeBuilder<VersionDocument> b)
    {
        b.HasKey(v => v.Id);
        b.Property(v => v.NumeroVersion).IsRequired().HasMaxLength(10);
        b.Property(v => v.Statut).HasConversion<string>().HasMaxLength(20);

        b.HasOne(v => v.Document)
            .WithMany(d => d.Versions)
            .HasForeignKey(v => v.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(v => v.EtabliPar).WithMany().HasForeignKey(v => v.EtabliParId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(v => v.VerifiePar).WithMany().HasForeignKey(v => v.VerifieParId)
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(v => v.ValidePar).WithMany().HasForeignKey(v => v.ValideParId)
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);

        b.ToTable("VersionsDocument");
    }
}

public class EnregistrementConfiguration : IEntityTypeConfiguration<Enregistrement>
{
    public void Configure(EntityTypeBuilder<Enregistrement> b)
    {
        b.HasKey(e => e.Id);
        b.Property(e => e.Reference).IsRequired().HasMaxLength(50);
        b.HasOne(e => e.Processus)
            .WithMany(p => p.Enregistrements)
            .HasForeignKey(e => e.ProcessusId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasOne(e => e.CreePar).WithMany().HasForeignKey(e => e.CreeParId)
            .OnDelete(DeleteBehavior.Restrict);
        b.ToTable("Enregistrements");
    }
}

public class NonConformiteConfiguration : IEntityTypeConfiguration<NonConformite>
{
    public void Configure(EntityTypeBuilder<NonConformite> b)
    {
        b.HasKey(n => n.Id);
        b.Property(n => n.Reference).IsRequired().HasMaxLength(30);
        b.Property(n => n.Source).HasConversion<string>().HasMaxLength(20);
        b.Property(n => n.Gravite).HasConversion<string>().HasMaxLength(20);
        b.Property(n => n.Statut).HasConversion<string>().HasMaxLength(20);

        b.HasOne(n => n.Processus)
            .WithMany(p => p.NonConformites)
            .HasForeignKey(n => n.ProcessusId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(n => n.DetectePar).WithMany().HasForeignKey(n => n.DetecteParId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(n => n.ResponsableTraitement).WithMany()
            .HasForeignKey(n => n.ResponsableTraitementId)
            .OnDelete(DeleteBehavior.Restrict);

        b.ToTable("NonConformites");
    }
}

public class AnalyseCauseNCConfiguration : IEntityTypeConfiguration<AnalyseCauseNC>
{
    public void Configure(EntityTypeBuilder<AnalyseCauseNC> b)
    {
        b.HasKey(a => a.Id);
        b.Property(a => a.MethodeAnalyse).HasConversion<string>().HasMaxLength(20);
        b.HasOne(a => a.NonConformite)
            .WithMany(n => n.AnalysesCauses)
            .HasForeignKey(a => a.NonConformiteId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasOne(a => a.AnalysePar).WithMany().HasForeignKey(a => a.AnalyseParId)
            .OnDelete(DeleteBehavior.Restrict);
        b.ToTable("AnalysesCausesNC");
    }
}

public class ActionCorrectiveConfiguration : IEntityTypeConfiguration<ActionCorrective>
{
    public void Configure(EntityTypeBuilder<ActionCorrective> b)
    {
        b.HasKey(a => a.Id);
        b.Property(a => a.Statut).HasConversion<string>().HasMaxLength(20);
        b.HasOne(a => a.NonConformite)
            .WithMany(n => n.ActionsCorrectives)
            .HasForeignKey(a => a.NonConformiteId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasOne(a => a.Responsable).WithMany().HasForeignKey(a => a.ResponsableId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(a => a.PreuveEnregistrement).WithMany()
            .HasForeignKey(a => a.PreuveEnregistrementId)
            .IsRequired(false).OnDelete(DeleteBehavior.SetNull);
        b.ToTable("ActionsCorrectives");
    }
}

public class HistoriqueNCConfiguration : IEntityTypeConfiguration<HistoriqueNC>
{
    public void Configure(EntityTypeBuilder<HistoriqueNC> b)
    {
        b.HasKey(h => h.Id);
        b.Property(h => h.AncienStatut).HasConversion<string>().HasMaxLength(20);
        b.Property(h => h.NouveauStatut).HasConversion<string>().HasMaxLength(20);
        b.HasOne(h => h.NonConformite)
            .WithMany(n => n.Historique)
            .HasForeignKey(h => h.NonConformiteId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasOne(h => h.ChangePar).WithMany().HasForeignKey(h => h.ChangeParId)
            .OnDelete(DeleteBehavior.Restrict);
        b.ToTable("HistoriquesNC");
    }
}

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> b)
    {
        b.HasKey(n => n.Id);
        b.Property(n => n.Type).HasConversion<string>().HasMaxLength(30);
        b.Property(n => n.Priority).HasConversion<string>().HasMaxLength(20);
        b.Property(n => n.Title).IsRequired().HasMaxLength(200);
        b.Property(n => n.Message).IsRequired().HasMaxLength(2000);
        b.Property(n => n.Route).HasMaxLength(300);
        b.Property(n => n.MetadataJson).HasColumnType("text");
        b.HasIndex(n => new { n.UserId, n.IsRead, n.CreatedAt });

        b.HasOne(n => n.User)
            .WithMany(u => u.Notifications)
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        b.ToTable("Notifications");
    }
}

public class NotificationPreferenceConfiguration : IEntityTypeConfiguration<NotificationPreference>
{
    public void Configure(EntityTypeBuilder<NotificationPreference> b)
    {
        b.HasKey(p => p.UserId);
        b.Property(p => p.Frequency).HasConversion<string>().HasMaxLength(20);

        b.HasOne(p => p.User)
            .WithOne(u => u.NotificationPreference)
            .HasForeignKey<NotificationPreference>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        b.ToTable("NotificationPreferences");
    }
}

public class PlatformSettingsConfiguration : IEntityTypeConfiguration<PlatformSettings>
{
    public void Configure(EntityTypeBuilder<PlatformSettings> b)
    {
        b.HasKey(p => p.Id);
        b.Property(p => p.PlatformName).IsRequired().HasMaxLength(200);
        b.Property(p => p.PlatformDescription).HasMaxLength(2000);
        b.Property(p => p.DefaultLanguage).IsRequired().HasMaxLength(10);
        b.Property(p => p.Timezone).IsRequired().HasMaxLength(100);
        b.Property(p => p.DashboardDefaultPeriod).IsRequired().HasMaxLength(20);
        b.Property(p => p.SupportEmail).HasMaxLength(200);
        b.Property(p => p.SupportPhone).HasMaxLength(50);
        b.Property(p => p.WebsiteUrl).HasMaxLength(300);
        b.Property(p => p.LogoUrl).HasMaxLength(300);

        b.ToTable("PlatformSettings");
    }
}
