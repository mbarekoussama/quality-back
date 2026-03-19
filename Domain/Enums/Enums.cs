namespace back.Domain.Enums;

// Organisation
public enum TypeOrganisation  { UNIVERSITE, INSTITUT, CENTRE, ENTREPRISE }
public enum StatutOrganisation { ACTIF, SUSPENDUE }

// Utilisateur
public enum RoleGlobal { ADMIN_ORG, UTILISATEUR, AUDITEUR, RESPONSABLE_SMQ }

// Processus
public enum TypeProcessus   { PILOTAGE, REALISATION, SUPPORT }
public enum StatutProcessus { ACTIF, INACTIF }
public enum TypeActeur      { PILOTE, COPILOTE, CONTRIBUTEUR, OBSERVATEUR }

// Procedure / Instruction
public enum StatutProcedure  { ACTIF, INACTIF }
public enum StatutInstruction { ACTIF, INACTIF }

// Indicateur
public enum FrequenceMesure  { QUOTIDIEN, HEBDOMADAIRE, MENSUEL, TRIMESTRIEL, ANNUEL }
public enum StatutIndicateur { ACTIF, INACTIF }

// PointControle
public enum TypePointControle  { DOCUMENTAIRE, OPERATIONNEL, REGLEMENTAIRE }
public enum FrequenceControle  { QUOTIDIEN, HEBDOMADAIRE, MENSUEL, TRIMESTRIEL, ANNUEL }

// Document / Version
public enum TypeDocument  { REFERENCE, TRAVAIL }
public enum StatutVersion { BROUILLON, EN_REVISION, VALIDE, OBSOLETE }

// NonConformite
public enum SourceNC       { AUDIT, POINT_CONTROLE, RECLAMATION, AUTRE }
public enum GraviteNC      { MINEURE, MAJEURE, CRITIQUE }
public enum StatutNC       { OUVERTE, ANALYSE, ACTION_EN_COURS, CLOTUREE }
public enum MethodeAnalyse { _5M, ISHIKAWA, _5WHY, AUTRE }

// ActionCorrective
public enum StatutAction { PLANIFIEE, EN_COURS, REALISEE, VERIFIEE }

// Notifications
public enum NotificationType
{
    SYSTEM,
    ROLE_CHANGE,
    NON_CONFORMITE,
    ACTION_CORRECTIVE,
    INDICATEUR,
    DOCUMENT,
    PROCEDURE,
    PROCESSUS
}

public enum NotificationPriority { INFO, WARNING, CRITICAL }

public enum NotificationFrequency { IMMEDIATE, DAILY, WEEKLY, MONTHLY }
