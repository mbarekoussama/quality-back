using back.Application.Common.Models;
using back.Application.NonConformites.Commands;
using back.Application.NonConformites.DTOs;
using back.Application.NonConformites.Queries;
using back.Domain.Enums;
using MediatR;

namespace back.Api.Endpoints;

public static class NcEndpoints
{
    public static IEndpointRouteBuilder MapNonConformites(
        this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/non-conformites")
            .WithTags("NonConformites");

        // GET /api/non-conformites?organisationId=&processusId=&gravite=&statut=&page=&pageSize=
        g.MapGet("/", async (
            ISender sender,
            Guid    organisationId,
            string? processusId,
            string? gravite,
            string? statut,
            int     page     = 1,
            int     pageSize = 20) =>
        {
            GraviteNC? g = Enum.TryParse<GraviteNC>(gravite, out var gv) ? gv : null;
            StatutNC?  s = Enum.TryParse<StatutNC>(statut,   out var sv) ? sv : null;

            var result = await sender.Send(new GetNcListQuery(
                organisationId, processusId, g, s, page, pageSize));
            return Results.Ok(result);
        })
        .Produces<PagedResult<NcListItemDto>>(200)
        .WithSummary("Liste paginée des non-conformités");

        // GET /api/non-conformites/{id}
        g.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            try
            {
                var dto = await sender.Send(new GetNcByIdQuery(id));
                return Results.Ok(dto);
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        })
        .Produces<NcDetailDto>(200)
        .Produces(404)
        .WithSummary("Détail d'une non-conformité");

        // POST /api/non-conformites
        g.MapPost("/", async (CreateNcCommand cmd, ISender sender) =>
        {
            var id = await sender.Send(cmd);
            return Results.Created($"/api/non-conformites/{id}", new { id });
        })
        .Produces(201).Produces(400)
        .WithSummary("Déclarer une non-conformité");

        // PUT /api/non-conformites/{id}
        g.MapPut("/{id:guid}", async (Guid id, UpdateNcCommand cmd, ISender sender) =>
        {
            if (id != cmd.Id) return Results.BadRequest("Id mismatch.");
            try
            {
                await sender.Send(cmd);
                return Results.NoContent();
            }
            catch (KeyNotFoundException) { return Results.NotFound(); }
        })
        .Produces(204).Produces(400).Produces(404)
        .WithSummary("Modifier une non-conformité");

        // DELETE /api/non-conformites/{id}
        g.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            try
            {
                await sender.Send(new DeleteNcCommand(id));
                return Results.NoContent();
            }
            catch (KeyNotFoundException) { return Results.NotFound(); }
        })
        .Produces(204).Produces(404)
        .WithSummary("Supprimer une non-conformité");

        // PATCH /api/non-conformites/{id}/statut
        g.MapPatch("/{id:guid}/statut", async (
            Guid id,
            UpdateNcStatutCommand cmd,
            ISender sender) =>
        {
            if (id != cmd.Id) return Results.BadRequest("Id mismatch.");
            try
            {
                await sender.Send(cmd);
                return Results.NoContent();
            }
            catch (KeyNotFoundException) { return Results.NotFound(); }
        })
        .Produces(204).Produces(400).Produces(404)
        .WithSummary("Changer le statut d'une NC");

        // POST /api/non-conformites/{id}/analyses
        g.MapPost("/{id:guid}/analyses", async (
            Guid id,
            AddAnalyseCauseCommand cmd,
            ISender sender) =>
        {
            if (id != cmd.NcId) return Results.BadRequest("Id mismatch.");
            try
            {
                var analyseId = await sender.Send(cmd);
                return Results.Created(
                    $"/api/non-conformites/{id}/analyses/{analyseId}",
                    new { id = analyseId });
            }
            catch (KeyNotFoundException) { return Results.NotFound(); }
        })
        .Produces(201).Produces(400).Produces(404)
        .WithSummary("Ajouter une analyse de cause");

        // POST /api/non-conformites/{id}/actions
        g.MapPost("/{id:guid}/actions", async (
            Guid id,
            AddActionCorrectiveCommand cmd,
            ISender sender) =>
        {
            if (id != cmd.NcId) return Results.BadRequest("Id mismatch.");
            try
            {
                var actionId = await sender.Send(cmd);
                return Results.Created(
                    $"/api/non-conformites/{id}/actions/{actionId}",
                    new { id = actionId });
            }
            catch (KeyNotFoundException) { return Results.NotFound(); }
        })
        .Produces(201).Produces(400).Produces(404)
        .WithSummary("Ajouter une action corrective");

        // PATCH /api/non-conformites/actions/{actionId}/statut
        g.MapPatch("/actions/{actionId:guid}/statut", async (
            Guid actionId,
            UpdateActionCorrectiveStatutCommand cmd,
            ISender sender) =>
        {
            if (actionId != cmd.ActionId) return Results.BadRequest("Id mismatch.");
            try
            {
                await sender.Send(cmd);
                return Results.NoContent();
            }
            catch (KeyNotFoundException) { return Results.NotFound(); }
        })
        .Produces(204).Produces(400).Produces(404)
        .WithSummary("Mettre à jour statut d'une action corrective");

        return app;
    }
}
