namespace back.Application.NonConformites.DTOs;

public record NcListItemDto(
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
    string    Statut,
    DateTime? DateRealisation
);

// Full list item for the dedicated /api/actions-correctives endpoint
public record ActionCorrectiveListItemDto(
    Guid      Id,
    Guid      NonConformiteId,
    string    NcReference,
    string    NcDescription,
    string    Type,
    string    Description,
    Guid      ResponsableId,
    string    ResponsableNom,
    string    ResponsableInitiales,
    string    ResponsableCouleur,
    DateTime  DateEcheance,
    string    Statut,
    DateTime? DateRealisation
);

// Detail DTO for single AC
public record ActionCorrectiveDetailDto(
    Guid      Id,
    Guid      NonConformiteId,
    string    NcReference,
    string    NcDescription,
    string    Type,
    string    Description,
    Guid      ResponsableId,
    string    ResponsableNom,
    string    ResponsableInitiales,
    string    ResponsableCouleur,
    DateTime  DateEcheance,
    string    Statut,
    DateTime? DateRealisation,
    Guid?     PreuveEnregistrementId
);

public record AnalyseCauseDto(
    Guid     Id,
    string   MethodeAnalyse,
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
