using back.Application.Indicateurs.Commands;
using back.Application.Indicateurs.DTOs;
using back.Application.Indicateurs.Queries;
using MediatR;

namespace back.Api.Endpoints;

public static class IndicateurEndpoints
{
    public static IEndpointRouteBuilder MapIndicateurs(
        this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/indicateurs")
            .WithTags("Indicateurs");

        // GET /api/indicateurs?organisationId=&processusId=
        g.MapGet("/", async (
            ISender sender,
            Guid organisationId,
            Guid? processusId) =>
        {
            var result = await sender.Send(
                new GetIndicateurListQuery(organisationId, processusId));
            return Results.Ok(result);
        })
        .Produces<List<IndicateurListItemDto>>(200)
        .WithSummary("Liste des indicateurs");

        // GET /api/indicateurs/{id}
        g.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            try
            {
                var dto = await sender.Send(new GetIndicateurByIdQuery(id));
                return Results.Ok(dto);
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        })
        .Produces<IndicateurDetailDto>(200)
        .Produces(404)
        .WithSummary("Détail d'un indicateur");

        // POST /api/indicateurs
        g.MapPost("/", async (CreateIndicateurCommand cmd, ISender sender) =>
        {
            var id = await sender.Send(cmd);
            return Results.Created($"/api/indicateurs/{id}", new { id });
        })
        .Produces(201)
        .Produces(400)
        .WithSummary("Créer un indicateur");

        // PUT /api/indicateurs/{id}
        g.MapPut("/{id:guid}", async (
            Guid id, UpdateIndicateurCommand cmd, ISender sender) =>
        {
            if (id != cmd.Id) return Results.BadRequest("Id mismatch.");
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
        .WithSummary("Modifier un indicateur");

        // DELETE /api/indicateurs/{id}
        g.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            try
            {
                await sender.Send(new DeleteIndicateurCommand(id));
                return Results.NoContent();
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        })
        .Produces(204)
        .Produces(404)
        .WithSummary("Supprimer un indicateur");

        // POST /api/indicateurs/{id}/valeurs
        g.MapPost("/{id:guid}/valeurs", async (
            Guid id, AddIndicateurValeurCommand cmd, ISender sender) =>
        {
            var valeurId = await sender.Send(cmd with { IndicateurId = id });
            return Results.Created(
                $"/api/indicateurs/{id}/valeurs/{valeurId}",
                new { id = valeurId });
        })
        .Produces(201)
        .Produces(400)
        .WithSummary("Ajouter une valeur à un indicateur");

        return app;
    }
}
