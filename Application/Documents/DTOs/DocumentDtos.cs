namespace back.Application.Documents.DTOs;

public record VersionDocumentDto(
    Guid     Id,
    string   NumeroVersion,
    string   Statut,
    string?  FichierPath,
    string?  CommentaireRevision,
    Guid     EtabliParId,
    string   EtabliParNom,
    DateTime DateEtablissement,
    Guid?    VerifieParId,
    string?  VerifieParNom,
    DateTime? DateVerification,
    Guid?    ValideParId,
    string?  ValideParNom,
    DateTime? DateValidation,
    DateTime? DateMiseEnVigueur
);

public record DocumentListItemDto(
    Guid    Id,
    string  Code,
    string  Titre,
    string  TypeDocument,
    string? ProcessusCode,
    bool    Actif,
    DateTime DateCreation,
    string  DerniereVersion,
    string  StatutDerniereVersion,
    string  EtabliParNom
);

public record DocumentDto(
    Guid    Id,
    Guid    OrganisationId,
    Guid?   ProcessusId,
    string? ProcessusCode,
    string  Code,
    string  Titre,
    string  TypeDocument,
    string? Description,
    bool    Actif,
    DateTime DateCreation,
    List<VersionDocumentDto> Versions
);
