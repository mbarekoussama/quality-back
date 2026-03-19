using back.Application.Documents.Commands;
using back.Application.Common.Interfaces;
using back.Application.Documents.DTOs;
using back.Application.Documents.Queries;
using back.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace back.Api.Endpoints;

public static class DocumentEndpoints
{
    public static IEndpointRouteBuilder MapDocuments(
        this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/documents")
            .WithTags("Documents");

        // GET /api/documents?organisationId=&search=&type=&statut=&processusId=&page=&pageSize=
        g.MapGet("/", async (
            ISender sender,
            Guid organisationId,
            string? search,
            string? type,
            string? statut,
            Guid?   processusId,
            int page = 1,
            int pageSize = 20) =>
        {
            var result = await sender.Send(new GetDocumentsListQuery(
                organisationId, search, type, statut, processusId, page, pageSize));
            return Results.Ok(result);
        })
        .WithSummary("Liste paginée des documents");

        // GET /api/documents/{id}
        g.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            try
            {
                var dto = await sender.Send(new GetDocumentByIdQuery(id));
                return Results.Ok(dto);
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        })
        .Produces<DocumentDto>(200)
        .Produces(404)
        .WithSummary("Détail d'un document");

        // POST /api/documents
        g.MapPost("/", async (
            CreateDocumentCommand cmd,
            ISender sender,
            IApplicationDbContext db,
            INotificationService notifications,
            CancellationToken ct) =>
        {
            var id = await sender.Send(cmd);

            var document = await db.Documents
                .Where(d => d.Id == id)
                .Select(d => new
                {
                    d.Code,
                    d.Titre,
                    OrganisationId = d.OrganisationId,
                    PiloteId = d.Processus != null ? d.Processus.PiloteId : (Guid?)null
                })
                .FirstOrDefaultAsync(ct);

            if (document is not null)
            {
                if (document.PiloteId is Guid piloteId)
                {
                    await notifications.NotifyUsersAsync(
                        document.OrganisationId,
                        [piloteId],
                        NotificationType.DOCUMENT,
                        NotificationPriority.INFO,
                        $"Nouveau document: {document.Code}",
                        $"Le document \"{document.Titre}\" est disponible dans votre périmètre.",
                        $"/documents/{id}",
                        ct);
                }

                await notifications.NotifyRoleAsync(
                    document.OrganisationId,
                    RoleGlobal.UTILISATEUR,
                    NotificationType.DOCUMENT,
                    NotificationPriority.INFO,
                    "Rappel documentaire",
                    "Un nouveau document nécessite vérification ou mise à jour des informations associées.",
                    "/documents",
                    ct);
            }

            return Results.Created($"/api/documents/{id}", new { id });
        })
        .Produces(201)
        .Produces(400)
        .WithSummary("Créer un document avec sa première version");

        // PUT /api/documents/{id}
        g.MapPut("/{id:guid}", async (
            Guid id,
            UpdateDocumentCommand cmd,
            ISender sender,
            IApplicationDbContext db,
            INotificationService notifications,
            CancellationToken ct) =>
        {
            if (id != cmd.Id) return Results.BadRequest("Id mismatch.");
            try
            {
                await sender.Send(cmd);

                var document = await db.Documents
                    .Where(d => d.Id == id)
                    .Select(d => new
                    {
                        d.Code,
                        d.Titre,
                        ProcessusId = d.ProcessusId,
                        OrganisationId = d.Processus != null ? d.Processus.OrganisationId : (Guid?)null,
                        PiloteId = d.Processus != null ? d.Processus.PiloteId : (Guid?)null
                    })
                    .FirstOrDefaultAsync(ct);

                if (document?.OrganisationId is Guid organisationId && document.PiloteId is Guid piloteId)
                {
                    await notifications.NotifyUsersAsync(
                        organisationId,
                        [piloteId],
                        NotificationType.DOCUMENT,
                        NotificationPriority.INFO,
                        $"Document mis à jour: {document.Code}",
                        $"Le document \"{document.Titre}\" a été modifié.",
                        $"/documents/{id}",
                        ct);
                }

                return Results.NoContent();
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        })
        .Produces(204)
        .Produces(404)
        .WithSummary("Modifier un document");

        // DELETE /api/documents/{id}
        g.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            try
            {
                await sender.Send(new DeleteDocumentCommand(id));
                return Results.NoContent();
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        })
        .Produces(204)
        .Produces(404)
        .WithSummary("Supprimer un document");

        // POST /api/documents/{id}/versions
        g.MapPost("/{id:guid}/versions", async (
            Guid id, AjouterVersionCommand cmd, ISender sender) =>
        {
            if (id != cmd.DocumentId) return Results.BadRequest("Id mismatch.");
            try
            {
                var versionId = await sender.Send(cmd);
                return Results.Created(
                    $"/api/documents/{id}/versions/{versionId}",
                    new { id = versionId });
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { message = ex.Message });
            }
        })
        .Produces(201)
        .Produces(400)
        .Produces(404)
        .WithSummary("Ajouter une nouvelle version à un document");

        // PUT /api/documents/versions/{versionId}/statut
        g.MapPut("/versions/{versionId:guid}/statut", async (
            Guid versionId, ChangerStatutVersionCommand cmd, ISender sender) =>
        {
            if (versionId != cmd.VersionId) return Results.BadRequest("Id mismatch.");
            try
            {
                await sender.Send(cmd);
                return Results.NoContent();
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        })
        .Produces(204)
        .Produces(404)
        .WithSummary("Changer le statut d'une version (BROUILLON → EN_REVISION → VALIDE → OBSOLETE)");

        return app;
    }
}
