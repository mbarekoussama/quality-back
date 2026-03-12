namespace back.Application.Processus.DTOs;

public record PiloteDto(
    Guid Id,
    string Nom,
    string Prenom,
    string? Fonction,
    string Initiales
);

public record ActeurDto(
    Guid UtilisateurId,
    string NomComplet,
    string TypeActeur,
    DateTime DateAffectation
);

public record ProcessusListItemDto(
    Guid Id,
    string Code,
    string Nom,
    string? Description,
    string Type,
    string Statut,
    string PiloteInitiales,
    string PiloteNomComplet,
    int NombreProcedures,
    int NombreDocuments,
    int NombreIndicateurs,
    int NombreNC
);

public record ProcessusDto(
    Guid Id,
    Guid OrganisationId,
    string Code,
    string Nom,
    string? Description,
    string Type,
    string Statut,
    List<string> Finalites,
    List<string> Perimetres,
    List<string> Fournisseurs,
    List<string> Clients,
    List<string> DonneesEntree,
    List<string> DonneesSortie,
    List<string> Objectifs,
    PiloteDto Pilote,
    List<ActeurDto> Acteurs,
    int NombreProcedures,
    int NombreDocuments,
    int NombreIndicateurs,
    int NombreNC,
    int NombrePointsControle,
    DateTime DateCreation
);
