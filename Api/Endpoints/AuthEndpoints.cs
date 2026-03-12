using back.Application.Auth.Commands;
using back.Domain.Enums;
using MediatR;

namespace back.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuth(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        // POST /api/auth/login
        group.MapPost("/login", async (LoginRequest body, IMediator mediator) =>
        {
            var result = await mediator.Send(new LoginCommand(body.Email, body.Password));
            return Results.Ok(result);
        });

        // POST /api/auth/register
        group.MapPost("/register", async (RegisterRequest body, IMediator mediator) =>
        {
            var result = await mediator.Send(new RegisterCommand(
                body.Nom,
                body.Prenom,
                body.Email,
                body.Password,
                body.OrganisationCode,
                body.Fonction,
                body.Role
            ));
            return Results.Created("/api/auth/me", result);
        });
    }

    private record LoginRequest(string Email, string Password);

    private record RegisterRequest(
        string     Nom,
        string     Prenom,
        string     Email,
        string     Password,
        string     OrganisationCode,
        string?    Fonction,
        RoleGlobal Role = RoleGlobal.UTILISATEUR
    );
}
