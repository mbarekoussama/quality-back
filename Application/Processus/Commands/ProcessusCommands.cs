using back.Domain.Enums;
using MediatR;

namespace back.Application.Processus.Commands;

public record CreateProcessusCommand(
    Guid OrganisationId,
    string Code,
    string Nom,
    string? Description,
    TypeProcessus Type,
    List<string> Finalites,
    List<string> Perimetres,
    List<string> Fournisseurs,
    List<string> Clients,
    List<string> DonneesEntree,
    List<string> DonneesSortie,
    List<string> Objectifs,
    Guid PiloteId
) : IRequest<Guid>;

public record UpdateProcessusCommand(
    Guid Id,
    string Code,
    string Nom,
    string? Description,
    TypeProcessus Type,
    StatutProcessus Statut,
    List<string> Finalites,
    List<string> Perimetres,
    List<string> Fournisseurs,
    List<string> Clients,
    List<string> DonneesEntree,
    List<string> DonneesSortie,
    List<string> Objectifs,
    Guid PiloteId
) : IRequest;

public record DeleteProcessusCommand(Guid Id) : IRequest;

public record AjouterActeurCommand(
    Guid ProcessusId,
    Guid OrganisationId,
    Guid UtilisateurId,
    TypeActeur TypeActeur
) : IRequest<Guid>;

public record RetirerActeurCommand(
    Guid ProcessusId,
    Guid UtilisateurId
) : IRequest;
