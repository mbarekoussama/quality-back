using back.Application.Common.Models;
using back.Application.NonConformites.Commands;
using back.Application.NonConformites.DTOs;
using back.Application.NonConformites.Queries;
using back.Domain.Enums;
using MediatR;

namespace back.Api.Endpoints;

public static class AcEndpoints
{
    public static IEndpointRouteBuilder MapActionsCorrectives(
        this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/actions-correctives")
            .WithTags("ActionsCorrectives");

        // GET /api/actions-correctives?organisationId=&statut=&ncId=&page=&pageSize=
        g.MapGet("/", async (
            ISender sender,
            Guid    organisationId,
            string? statut,
            Guid?   ncId,
            int     page     = 1,
            int     pageSize = 20) =>
        {
            var result = await sender.Send(
                new GetAllActionsCorrectivesQuery(organisationId, statut, ncId, page, pageSize));
            return Results.Ok(result);
        })
        .Produces<PagedResult<ActionCorrectiveListItemDto>>(200)
        .WithSummary("Liste paginée des actions correctives");

        // GET /api/actions-correctives/{id}
        g.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            try
            {
                var dto = await sender.Send(new GetActionCorrectiveByIdQuery(id));
                return Results.Ok(dto);
            }
            catch (KeyNotFoundException) { return Results.NotFound(); }
        })
        .Produces<ActionCorrectiveDetailDto>(200)
        .Produces(404)
        .WithSummary("Détail d'une action corrective");

        // PUT /api/actions-correctives/{id}
        g.MapPut("/{id:guid}", async (Guid id, UpdateActionCorrectiveCommand cmd, ISender sender) =>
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
        .WithSummary("Modifier une action corrective");

        // PATCH /api/actions-correctives/{id}/statut
        g.MapPatch("/{id:guid}/statut", async (
            Guid id,
            UpdateActionCorrectiveStatutCommand cmd,
            ISender sender) =>
        {
            if (id != cmd.ActionId) return Results.BadRequest("Id mismatch.");
            try
            {
                await sender.Send(cmd);
                return Results.NoContent();
            }
            catch (KeyNotFoundException) { return Results.NotFound(); }
        })
        .Produces(204).Produces(400).Produces(404)
        .WithSummary("Mettre à jour le statut d'une action corrective");

        // DELETE /api/actions-correctives/{id}
        g.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            try
            {
                await sender.Send(new DeleteActionCorrectiveCommand(id));
                return Results.NoContent();
            }
            catch (KeyNotFoundException) { return Results.NotFound(); }
        })
        .Produces(204).Produces(404)
        .WithSummary("Supprimer une action corrective");

        return app;
    }
}
