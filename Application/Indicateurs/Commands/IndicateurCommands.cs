using back.Domain.Enums;
using MediatR;

namespace back.Application.Indicateurs.Commands;

public record CreateIndicateurCommand(
    Guid OrganisationId,
    Guid ProcessusId,
    string Code,
    string Nom,
    string? Description,
    string? MethodeCalcul,
    string? Unite,
    float ValeurCible,
    float SeuilAlerte,
    FrequenceMesure FrequenceMesure,
    Guid ResponsableId
) : IRequest<Guid>;

public record UpdateIndicateurCommand(
    Guid Id,
    Guid ProcessusId,
    string Code,
    string Nom,
    string? Description,
    string? MethodeCalcul,
    string? Unite,
    float ValeurCible,
    float SeuilAlerte,
    FrequenceMesure FrequenceMesure,
    Guid ResponsableId,
    StatutIndicateur Statut
) : IRequest;

public record DeleteIndicateurCommand(Guid Id) : IRequest;

public record AddIndicateurValeurCommand(
    Guid IndicateurId,
    string Periode,
    float Valeur,
    string? Commentaire,
    Guid SaisiParId,
    DateTime? DateMesure = null
) : IRequest<Guid>;
