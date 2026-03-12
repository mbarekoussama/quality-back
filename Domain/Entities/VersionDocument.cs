using back.Domain.Enums;

namespace back.Domain.Entities;

public class VersionDocument : BaseEntity
{
    public Guid DocumentId { get; set; }
    public Document Document { get; set; } = null!;
    public Guid OrganisationId { get; set; }
    public string NumeroVersion { get; set; } = string.Empty;
    public StatutVersion Statut { get; set; } = StatutVersion.BROUILLON;
    public string? FichierPath { get; set; }
    public string? CommentaireRevision { get; set; }

    public Guid EtabliParId { get; set; }
    public Utilisateur EtabliPar { get; set; } = null!;
    public DateTime DateEtablissement { get; set; }

    public Guid? VerifieParId { get; set; }
    public Utilisateur? VerifiePar { get; set; }
    public DateTime? DateVerification { get; set; }

    public Guid? ValideParId { get; set; }
    public Utilisateur? ValidePar { get; set; }
    public DateTime? DateValidation { get; set; }

    public DateTime? DateMiseEnVigueur { get; set; }
}
