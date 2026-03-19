using back.Application.Procedures.Commands;
using back.Application.Procedures.DTOs;
using back.Application.Procedures.Queries;
using back.Application.Common.Interfaces;
using back.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace back.Api.Endpoints;

public static class ProcedureEndpoints
{
    public static IEndpointRouteBuilder MapProcedures(
        this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/procedures")
            .WithTags("Procedures");

        // GET /api/procedures?organisationId=&search=&processusId=&statut=&page=&pageSize=
        g.MapGet("/", async (
            ISender sender,
            Guid   organisationId,
            string? search,
            Guid?   processusId,
            string? statut,
            int page     = 1,
            int pageSize = 20) =>
        {
            StatutProcedure? statutEnum = statut is not null &&
                Enum.TryParse<StatutProcedure>(statut, true, out var s) ? s : null;

            var result = await sender.Send(new GetProceduresListQuery(
                organisationId, search, processusId, statutEnum, page, pageSize));
            return Results.Ok(result);
        })
        .WithSummary("Liste paginée des procédures");

        // GET /api/procedures/{id}
        g.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            try
            {
                var dto = await sender.Send(new GetProcedureByIdQuery(id));
                return Results.Ok(dto);
            }
            catch (KeyNotFoundException) { return Results.NotFound(); }
        })
        .Produces<ProcedureDto>(200)
        .Produces(404)
        .WithSummary("Détail d'une procédure");

        // POST /api/procedures
        g.MapPost("/", async (CreateProcedureCommand cmd, ISender sender) =>
        {
            var id = await sender.Send(cmd);
            return Results.Created($"/api/procedures/{id}", new { id });
        })
        .WithSummary("Créer une procédure");

        // PUT /api/procedures/{id}
        g.MapPut("/{id:guid}", async (
            Guid id,
            UpdateProcedureCommand cmd,
            ISender sender,
            IApplicationDbContext db,
            INotificationService notifications,
            CancellationToken ct) =>
        {
            if (id != cmd.Id) return Results.BadRequest("Id mismatch.");
            await sender.Send(cmd);

            var procedure = await db.Procedures
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    p.Code,
                    p.Titre,
                    ProcessusId = p.ProcessusId,
                    OrganisationId = p.Processus.OrganisationId,
                    PiloteId = p.Processus.PiloteId
                })
                .FirstOrDefaultAsync(ct);

            if (procedure is not null)
            {
                await notifications.NotifyUsersAsync(
                    procedure.OrganisationId,
                    [procedure.PiloteId],
                    NotificationType.PROCEDURE,
                    NotificationPriority.INFO,
                    $"Procédure mise à jour: {procedure.Code}",
                    $"La procédure \"{procedure.Titre}\" a été modifiée.",
                    $"/procedures/{id}",
                    ct);
            }

            return Results.NoContent();
        })
        .WithSummary("Modifier une procédure");

        // DELETE /api/procedures/{id}
        g.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            try
            {
                await sender.Send(new DeleteProcedureCommand(id));
                return Results.NoContent();
            }
            catch (KeyNotFoundException) { return Results.NotFound(); }
        })
        .WithSummary("Supprimer une procédure");

        return app;
    }
}
