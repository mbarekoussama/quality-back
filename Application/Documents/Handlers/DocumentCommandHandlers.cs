using back.Application.Common.Interfaces;
using back.Application.Documents.Commands;
using back.Domain.Entities;
using back.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace back.Application.Documents.Handlers;

public class CreateDocumentHandler(IApplicationDbContext db)
    : IRequestHandler<CreateDocumentCommand, Guid>
{
    public async Task<Guid> Handle(CreateDocumentCommand cmd, CancellationToken ct)
    {
        var document = new Document
        {
            OrganisationId = cmd.OrganisationId,
            ProcessusId    = cmd.ProcessusId,
            Code           = cmd.Code.ToUpper(),
            Titre          = cmd.Titre,
            TypeDocument   = cmd.TypeDocument,
            Description    = cmd.Description,
            Actif          = true,
            DateCreation   = DateTime.UtcNow
        };

        db.Documents.Add(document);

        var version = new VersionDocument
        {
            DocumentId           = document.Id,
            OrganisationId       = cmd.OrganisationId,
            NumeroVersion        = cmd.NumeroVersion,
            Statut               = StatutVersion.BROUILLON,
            EtabliParId          = cmd.EtabliParId,
            DateEtablissement    = DateTime.UtcNow,
            CommentaireRevision  = cmd.CommentaireRevision,
            FichierPath          = cmd.FichierPath
        };

        db.VersionsDocument.Add(version);
        await db.SaveChangesAsync(ct);
        return document.Id;
    }
}

public class UpdateDocumentHandler(IApplicationDbContext db)
    : IRequestHandler<UpdateDocumentCommand>
{
    public async Task Handle(UpdateDocumentCommand cmd, CancellationToken ct)
    {
        var doc = await db.Documents.FindAsync([cmd.Id], ct)
            ?? throw new KeyNotFoundException($"Document {cmd.Id} introuvable.");

        doc.ProcessusId  = cmd.ProcessusId;
        doc.Code         = cmd.Code.ToUpper();
        doc.Titre        = cmd.Titre;
        doc.TypeDocument = cmd.TypeDocument;
        doc.Description  = cmd.Description;
        doc.Actif        = cmd.Actif;

        await db.SaveChangesAsync(ct);
    }
}

public class DeleteDocumentHandler(IApplicationDbContext db)
    : IRequestHandler<DeleteDocumentCommand>
{
    public async Task Handle(DeleteDocumentCommand cmd, CancellationToken ct)
    {
        var doc = await db.Documents.FindAsync([cmd.Id], ct)
            ?? throw new KeyNotFoundException($"Document {cmd.Id} introuvable.");

        db.Documents.Remove(doc);
        await db.SaveChangesAsync(ct);
    }
}

public class AjouterVersionHandler(IApplicationDbContext db)
    : IRequestHandler<AjouterVersionCommand, Guid>
{
    public async Task<Guid> Handle(AjouterVersionCommand cmd, CancellationToken ct)
    {
        var docExists = await db.Documents.AnyAsync(d => d.Id == cmd.DocumentId, ct);
        if (!docExists)
            throw new KeyNotFoundException($"Document {cmd.DocumentId} introuvable.");

        var version = new VersionDocument
        {
            DocumentId          = cmd.DocumentId,
            OrganisationId      = cmd.OrganisationId,
            NumeroVersion       = cmd.NumeroVersion,
            Statut              = StatutVersion.BROUILLON,
            EtabliParId         = cmd.EtabliParId,
            DateEtablissement   = DateTime.UtcNow,
            CommentaireRevision = cmd.CommentaireRevision,
            FichierPath         = cmd.FichierPath
        };

        db.VersionsDocument.Add(version);
        await db.SaveChangesAsync(ct);
        return version.Id;
    }
}

public class ChangerStatutVersionHandler(IApplicationDbContext db)
    : IRequestHandler<ChangerStatutVersionCommand>
{
    public async Task Handle(ChangerStatutVersionCommand cmd, CancellationToken ct)
    {
        var version = await db.VersionsDocument.FindAsync([cmd.VersionId], ct)
            ?? throw new KeyNotFoundException($"Version {cmd.VersionId} introuvable.");

        version.Statut = cmd.NouveauStatut;

        switch (cmd.NouveauStatut)
        {
            case StatutVersion.EN_REVISION:
                version.VerifieParId      = cmd.UtilisateurId;
                version.DateVerification  = DateTime.UtcNow;
                break;
            case StatutVersion.VALIDE:
                version.ValideParId      = cmd.UtilisateurId;
                version.DateValidation   = DateTime.UtcNow;
                version.DateMiseEnVigueur = cmd.DateMiseEnVigueur ?? DateTime.UtcNow;
                break;
            case StatutVersion.OBSOLETE:
                break;
        }

        await db.SaveChangesAsync(ct);
    }
}
