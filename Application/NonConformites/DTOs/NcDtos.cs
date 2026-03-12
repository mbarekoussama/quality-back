namespace back.Application.NonConformites.DTOs;

public record NcListItemDto(
    Guid     Id,
    string   Reference,
    string   Description,
    string   Nature,
    string   Type,
    Guid     ProcessusId,
    string   ProcessusNom,
    string   Source,          // enum name: AUDIT | POINT_CONTROLE | RECLAMATION | AUTRE
    string   Gravite,         // enum name: MINEURE | MAJEURE | CRITIQUE
    string   Statut,          // enum name: OUVERTE | ANALYSE | ACTION_EN_COURS | CLOTUREE
    int      Avancement,      // computed 0-100
    Guid     ResponsableId,
    string   ResponsableNom,
    string   ResponsableInitiales,
    string   ResponsableCouleur,
    DateTime DateDetection,
    DateTime DateEcheance,
    int      NbActionsCorrectives
);

public record ActionCorrectiveDto(
    Guid      Id,
    string    Type,
    string    Description,
    Guid      ResponsableId,
    string    ResponsableNom,
    string    ResponsableInitiales,
    string    ResponsableCouleur,
    DateTime  DateEcheance,
    string    Statut,         // enum name: PLANIFIEE | EN_COURS | REALISEE | VERIFIEE
    DateTime? DateRealisation
);

public record AnalyseCauseDto(
    Guid     Id,
    string   MethodeAnalyse, // enum name: _5M | ISHIKAWA | _5WHY | AUTRE
    string   Description,
    DateTime DateAnalyse,
    Guid     AnalyseParId,
    string   AnalyseParNom,
    string   AnalyseParInitiales
);

public record HistoriqueNcDto(
    Guid     Id,
    string   AncienStatut,
    string   NouveauStatut,
    DateTime DateChangement,
    string   ChangeParNom,
    string?  Commentaire
);

public record NcDetailDto(
    Guid     Id,
    string   Reference,
    string   Description,
    string   Nature,
    string   Type,
    Guid     ProcessusId,
    string   ProcessusNom,
    string   Source,
    string   Gravite,
    string   Statut,
    int      Avancement,
    Guid     DetecteParId,
    string   DetecteParNom,
    string   DetecteParInitiales,
    string   DetecteParCouleur,
    Guid     ResponsableId,
    string   ResponsableNom,
    string   ResponsableInitiales,
    string   ResponsableCouleur,
    DateTime DateDetection,
    DateTime DateEcheance,
    IReadOnlyList<AnalyseCauseDto>     AnalysesCauses,
    IReadOnlyList<ActionCorrectiveDto> ActionsCorrectives,
    IReadOnlyList<HistoriqueNcDto>     Historique
);
