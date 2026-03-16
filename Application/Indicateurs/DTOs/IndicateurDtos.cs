namespace back.Application.Indicateurs.DTOs;

public record IndicateurValeurDto(
    Guid Id,
    string Periode,
    float Valeur,
    string? Commentaire,
    DateTime DateMesure,
    Guid SaisiParId,
    string SaisiParNom,
    string SaisiParInitiales,
    string SaisiParCouleur
);

public record IndicateurListItemDto(
    Guid Id,
    string Code,
    string Nom,
    string? Description,
    Guid ProcessusId,
    string ProcessusNom,
    string? MethodeCalcul,
    string? Unite,
    float ValeurCible,
    float SeuilAlerte,
    string FrequenceMesure,
    Guid ResponsableId,
    string ResponsableNom,
    string ResponsableInitiales,
    string ResponsableCouleur,
    string Statut,
    DateTime DateCreation,
    List<IndicateurValeurDto> Valeurs
);

public record IndicateurDetailDto(
    Guid Id,
    string Code,
    string Nom,
    string? Description,
    Guid OrganisationId,
    Guid ProcessusId,
    string ProcessusNom,
    string? MethodeCalcul,
    string? Unite,
    float ValeurCible,
    float SeuilAlerte,
    string FrequenceMesure,
    Guid ResponsableId,
    string ResponsableNom,
    string ResponsableInitiales,
    string ResponsableCouleur,
    string Statut,
    DateTime DateCreation,
    List<IndicateurValeurDto> Valeurs
);
