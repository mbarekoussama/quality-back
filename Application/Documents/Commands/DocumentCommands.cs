using back.Domain.Enums;
using MediatR;

namespace back.Application.Documents.Commands;

// ── Document ──────────────────────────────────────────────────────────────────

public record CreateDocumentCommand(
    Guid OrganisationId,
    Guid? ProcessusId,
    string Code,
    string Titre,
    TypeDocument TypeDocument,
    string? Description,
    // Première version
    string NumeroVersion,
    Guid EtabliParId,
    string? CommentaireRevision,
    string? FichierPath
) : IRequest<Guid>;

public record UpdateDocumentCommand(
    Guid Id,
    Guid? ProcessusId,
    string Code,
    string Titre,
    TypeDocument TypeDocument,
    string? Description,
    bool Actif
) : IRequest;

public record DeleteDocumentCommand(Guid Id) : IRequest;

// ── Version ───────────────────────────────────────────────────────────────────

public record AjouterVersionCommand(
    Guid DocumentId,
    Guid OrganisationId,
    string NumeroVersion,
    Guid EtabliParId,
    string? CommentaireRevision,
    string? FichierPath
) : IRequest<Guid>;

public record ChangerStatutVersionCommand(
    Guid VersionId,
    StatutVersion NouveauStatut,
    Guid UtilisateurId,
    DateTime? DateMiseEnVigueur = null
) : IRequest;
