using back.Domain.Entities;
using back.Domain.Enums;
using back.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace back.Infrastructure.Persistence;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var orgId   = Guid.Parse("00000000-0000-0000-0000-000000000001");
        var amiraId = Guid.Parse("00000000-0000-0000-0000-000000000010");
        var kaisId  = Guid.Parse("00000000-0000-0000-0000-000000000011");
        var ramiId  = Guid.Parse("00000000-0000-0000-0000-000000000012");

        // ── Organisation ──────────────────────────────
        if (!await db.Organisations.AnyAsync(o => o.Id == orgId))
        {
            db.Organisations.Add(new Organisation
            {
                Id          = orgId,
                Nom         = "Institut QualiFlow",
                Code        = "IQF",
                Description = "Institut de démonstration QualiFlow ISO 21001",
                Type        = TypeOrganisation.INSTITUT,
                Statut      = StatutOrganisation.ACTIF,
                Email       = "contact@qualiflow.app"
            });
            await db.SaveChangesAsync();
        }

        // ── Utilisateurs ──────────────────────────────
        var hash = BCrypt.Net.BCrypt.HashPassword("qualiflow2026");

        if (!await db.Utilisateurs.AnyAsync(u => u.Id == amiraId))
        {
            db.Utilisateurs.AddRange(
                new Utilisateur { Id = amiraId, OrganisationId = orgId, Nom = "Mansouri", Prenom = "Amira", Email = "a.mansouri@qualiflow.app", MotDePasseHash = hash, Fonction = "Responsable SMQ",          RoleGlobal = RoleGlobal.RESPONSABLE_SMQ, Actif = true },
                new Utilisateur { Id = kaisId,  OrganisationId = orgId, Nom = "Mrad",     Prenom = "Kais",  Email = "k.mrad@qualiflow.app",      MotDePasseHash = hash, Fonction = "Responsable Documentation", RoleGlobal = RoleGlobal.UTILISATEUR,    Actif = true },
                new Utilisateur { Id = ramiId,  OrganisationId = orgId, Nom = "Haddad",   Prenom = "Rami",  Email = "r.haddad@qualiflow.app",    MotDePasseHash = hash, Fonction = "Responsable Pédagogie",     RoleGlobal = RoleGlobal.UTILISATEUR,    Actif = true }
            );
            await db.SaveChangesAsync();
        }

        // ── Processus ─────────────────────────────────
        if (!await db.Processus.AnyAsync(p => p.OrganisationId == orgId))
        {
            var processusList = new List<Domain.Entities.Processus>
            {
                new()
                {
                    Id             = Guid.NewGuid(),
                    OrganisationId = orgId,
                    Code           = "P-01",
                    Nom            = "Pilotage stratégique",
                    Description    = "Gouvernance et alignement de la politique qualité ISO 21001",
                    Type           = TypeProcessus.PILOTAGE,
                    Statut         = StatutProcessus.ACTIF,
                    PiloteId       = amiraId,
                    Finalites      = ["Aligner la vision qualité", "Définir la politique ISO 21001"],
                    Objectifs      = ["Atteindre 90% de conformité globale"],
                    Perimetres     = ["Gouvernance", "Direction"],
                    Fournisseurs   = ["Direction générale"],
                    Clients        = ["Tous les processus"],
                    DonneesEntree  = ["Politique qualité", "Objectifs stratégiques"],
                    DonneesSortie  = ["Plan d'action qualité", "Revue de direction"]
                },
                new()
                {
                    Id             = Guid.NewGuid(),
                    OrganisationId = orgId,
                    Code           = "P-02",
                    Nom            = "Gestion documentaire",
                    Description    = "Maîtrise des documents et enregistrements du SMS",
                    Type           = TypeProcessus.SUPPORT,
                    Statut         = StatutProcessus.ACTIF,
                    PiloteId       = kaisId,
                    Finalites      = ["Maîtriser les documents du SMS"],
                    Objectifs      = ["100% des documents validés dans les délais"],
                    Perimetres     = ["Qualité", "Documentation"],
                    Fournisseurs   = ["Tous les pilotes de processus"],
                    Clients        = ["Tous les processus"],
                    DonneesEntree  = ["Demande de création/révision de document"],
                    DonneesSortie  = ["Document validé et diffusé"]
                },
                new()
                {
                    Id             = Guid.NewGuid(),
                    OrganisationId = orgId,
                    Code           = "P-03",
                    Nom            = "Satisfaction apprenants",
                    Description    = "Mesure et amélioration de la satisfaction des bénéficiaires",
                    Type           = TypeProcessus.REALISATION,
                    Statut         = StatutProcessus.ACTIF,
                    PiloteId       = ramiId,
                    Finalites      = ["Mesurer la satisfaction des bénéficiaires"],
                    Objectifs      = ["Score satisfaction ≥ 4/5"],
                    Perimetres     = ["Pédagogie", "Relations apprenants"],
                    Fournisseurs   = ["Équipes pédagogiques"],
                    Clients        = ["Apprenants", "Partenaires"],
                    DonneesEntree  = ["Enquêtes de satisfaction", "Réclamations"],
                    DonneesSortie  = ["Rapport de satisfaction", "Plans d'amélioration"]
                },
                new()
                {
                    Id             = Guid.NewGuid(),
                    OrganisationId = orgId,
                    Code           = "P-04",
                    Nom            = "Audit interne",
                    Description    = "Évaluation de la conformité et de l'efficacité du SMS",
                    Type           = TypeProcessus.REALISATION,
                    Statut         = StatutProcessus.ACTIF,
                    PiloteId       = amiraId,
                    Finalites      = ["Évaluer la conformité du SMS"],
                    Objectifs      = ["Réaliser 2 audits internes par an"],
                    Perimetres     = ["Audit", "Conformité"],
                    Fournisseurs   = ["Direction", "Pilotes de processus"],
                    Clients        = ["Direction", "Processus audités"],
                    DonneesEntree  = ["Programme d'audit", "Référentiel ISO 21001"],
                    DonneesSortie  = ["Rapport d'audit", "Non-conformités détectées"]
                },
                new()
                {
                    Id             = Guid.NewGuid(),
                    OrganisationId = orgId,
                    Code           = "P-05",
                    Nom            = "Traitement des non-conformités",
                    Description    = "Gestion des écarts et actions correctives",
                    Type           = TypeProcessus.REALISATION,
                    Statut         = StatutProcessus.ACTIF,
                    PiloteId       = ramiId,
                    Finalites      = ["Gérer les écarts et actions correctives"],
                    Objectifs      = ["Clôturer 100% des NC critiques en < 30 jours"],
                    Perimetres     = ["Amélioration continue", "Qualité"],
                    Fournisseurs   = ["Tous les processus"],
                    Clients        = ["Direction", "Processus concernés"],
                    DonneesEntree  = ["Non-conformités détectées", "Réclamations"],
                    DonneesSortie  = ["Actions correctives", "Rapport de clôture NC"]
                },
                new()
                {
                    Id             = Guid.NewGuid(),
                    OrganisationId = orgId,
                    Code           = "P-06",
                    Nom            = "Gestion des risques",
                    Description    = "Identification, évaluation et traitement des risques",
                    Type           = TypeProcessus.SUPPORT,
                    Statut         = StatutProcessus.ACTIF,
                    PiloteId       = amiraId,
                    Finalites      = ["Maîtriser les risques de l'organisation"],
                    Objectifs      = ["Réduire les risques majeurs"],
                    Perimetres     = ["Qualité", "Opérations"],
                    Fournisseurs   = ["Direction générale", "Pilotes de processus"],
                    Clients        = ["Tous les processus"],
                    DonneesEntree  = ["Registre des risques", "Réclamations", "Audits"],
                    DonneesSortie  = ["Plan d'actions risques", "Mise à jour du registre"]
                }
            };

            db.Processus.AddRange(processusList);
            await db.SaveChangesAsync();

            // Auto-ajouter les pilotes comme acteurs PILOTE
            var acteurs = processusList.Select(p => new ProcessusActeur
            {
                OrganisationId  = orgId,
                ProcessusId     = p.Id,
                UtilisateurId   = p.PiloteId,
                TypeActeur      = TypeActeur.PILOTE,
                DateAffectation = DateTime.UtcNow
            }).ToList();

            db.ProcessusActeurs.AddRange(acteurs);
            await db.SaveChangesAsync();
        }
    }
}


