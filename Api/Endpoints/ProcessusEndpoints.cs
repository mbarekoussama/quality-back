using back.Application.Processus.Commands;
using back.Application.Processus.DTOs;
using back.Application.Processus.Queries;
using back.Application.Common.Interfaces;
using back.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace back.Api.Endpoints;

public static class ProcessusEndpoints
{
    public static IEndpointRouteBuilder MapProcessus(
        this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/processus")
            .WithTags("Processus");

        // GET /api/processus?organisationId=&search=&type=&statut=&page=&pageSize=
        g.MapGet("/", async (
            ISender sender,
            Guid organisationId,
            string? search,
            string? type,
            string? statut,
            int page = 1,
            int pageSize = 20) =>
        {
            var result = await sender.Send(new GetProcessusListQuery(
                organisationId, search, type, statut, page, pageSize));
            return Results.Ok(result);
        })
        .WithSummary("Liste paginée des processus");

        // GET /api/processus/{id}
        g.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            try
            {
                var dto = await sender.Send(new GetProcessusByIdQuery(id));
                return Results.Ok(dto);
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        })
        .Produces<ProcessusDto>(200)
        .Produces(404)
        .WithSummary("Détail d'un processus");

        // GET /api/processus/{id}/acteurs
        g.MapGet("/{id:guid}/acteurs", async (Guid id, ISender sender) =>
        {
            var acteurs = await sender.Send(new GetProcessusActeursQuery(id));
            return Results.Ok(acteurs);
        })
        .WithSummary("Acteurs d'un processus");

        // POST /api/processus
        g.MapPost("/", async (CreateProcessusCommand cmd, ISender sender) =>
        {
            var id = await sender.Send(cmd);
            return Results.Created($"/api/processus/{id}", new { id });
        })
        .Produces(201)
        .Produces(400)
        .WithSummary("Créer un processus");

        // PUT /api/processus/{id}
        g.MapPut("/{id:guid}", async (
            Guid id,
            UpdateProcessusCommand cmd,
            ISender sender,
            IApplicationDbContext db,
            INotificationService notifications,
            CancellationToken ct) =>
        {
            if (id != cmd.Id) return Results.BadRequest("Id mismatch.");
            try
            {
                await sender.Send(cmd);

                var processus = await db.Processus
                    .Where(p => p.Id == id)
                    .Select(p => new { p.OrganisationId, p.PiloteId, p.Code, p.Nom })
                    .FirstOrDefaultAsync(ct);

                if (processus is not null)
                {
                    await notifications.NotifyUsersAsync(
                        processus.OrganisationId,
                        [processus.PiloteId],
                        NotificationType.PROCESSUS,
                        NotificationPriority.INFO,
                        $"Processus mis à jour: {processus.Code}",
                        $"Le processus \"{processus.Nom}\" a été modifié.",
                        $"/processus/{id}",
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
        .WithSummary("Modifier un processus");

        // DELETE /api/processus/{id}
        g.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            try
            {
                await sender.Send(new DeleteProcessusCommand(id));
                return Results.NoContent();
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        })
        .Produces(204)
        .Produces(404)
        .WithSummary("Supprimer un processus");

        // POST /api/processus/{id}/acteurs
        g.MapPost("/{id:guid}/acteurs", async (
            Guid id, AjouterActeurCommand cmd, ISender sender) =>
        {
            var acteurId = await sender.Send(cmd with { ProcessusId = id });
            return Results.Created(
                $"/api/processus/{id}/acteurs/{acteurId}",
                new { acteurId });
        })
        .WithSummary("Ajouter un acteur");

        // DELETE /api/processus/{id}/acteurs/{utilisateurId}
        g.MapDelete("/{id:guid}/acteurs/{utilisateurId:guid}", async (
            Guid id, Guid utilisateurId, ISender sender) =>
        {
            try
            {
                await sender.Send(new RetirerActeurCommand(id, utilisateurId));
                return Results.NoContent();
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        })
        .WithSummary("Retirer un acteur");

        return app;
    }
}
