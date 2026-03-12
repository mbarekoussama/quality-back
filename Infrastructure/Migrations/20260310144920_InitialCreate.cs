using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace back.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Organisations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nom = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Adresse = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    Telephone = table.Column<string>(type: "text", nullable: true),
                    Statut = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organisations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Utilisateurs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganisationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Nom = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Prenom = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    MotDePasseHash = table.Column<string>(type: "text", nullable: false),
                    Fonction = table.Column<string>(type: "text", nullable: true),
                    RoleGlobal = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Actif = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateurs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Utilisateurs_Organisations_OrganisationId",
                        column: x => x.OrganisationId,
                        principalTable: "Organisations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Processus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganisationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Nom = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Finalites = table.Column<string>(type: "text", nullable: false),
                    Perimetres = table.Column<string>(type: "text", nullable: false),
                    Fournisseurs = table.Column<string>(type: "text", nullable: false),
                    Clients = table.Column<string>(type: "text", nullable: false),
                    DonneesEntree = table.Column<string>(type: "text", nullable: false),
                    DonneesSortie = table.Column<string>(type: "text", nullable: false),
                    Objectifs = table.Column<string>(type: "text", nullable: false),
                    PiloteId = table.Column<Guid>(type: "uuid", nullable: false),
                    Statut = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Processus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Processus_Organisations_OrganisationId",
                        column: x => x.OrganisationId,
                        principalTable: "Organisations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Processus_Utilisateurs_PiloteId",
                        column: x => x.PiloteId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Documents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganisationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProcessusId = table.Column<Guid>(type: "uuid", nullable: true),
                    Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Titre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    TypeDocument = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Actif = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Documents_Organisations_OrganisationId",
                        column: x => x.OrganisationId,
                        principalTable: "Organisations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Documents_Processus_ProcessusId",
                        column: x => x.ProcessusId,
                        principalTable: "Processus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Enregistrements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganisationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProcessusId = table.Column<Guid>(type: "uuid", nullable: false),
                    TypeEnregistrement = table.Column<string>(type: "text", nullable: false),
                    Reference = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    FichierPath = table.Column<string>(type: "text", nullable: true),
                    DateEnregistrement = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreeParId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enregistrements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enregistrements_Processus_ProcessusId",
                        column: x => x.ProcessusId,
                        principalTable: "Processus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Enregistrements_Utilisateurs_CreeParId",
                        column: x => x.CreeParId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Indicateurs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganisationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProcessusId = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nom = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    MethodeCalcul = table.Column<string>(type: "text", nullable: true),
                    Unite = table.Column<string>(type: "text", nullable: true),
                    ValeurCible = table.Column<float>(type: "real", nullable: false),
                    SeuilAlerte = table.Column<float>(type: "real", nullable: false),
                    FrequenceMesure = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ResponsableId = table.Column<Guid>(type: "uuid", nullable: false),
                    Statut = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Indicateurs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Indicateurs_Organisations_OrganisationId",
                        column: x => x.OrganisationId,
                        principalTable: "Organisations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Indicateurs_Processus_ProcessusId",
                        column: x => x.ProcessusId,
                        principalTable: "Processus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Indicateurs_Utilisateurs_ResponsableId",
                        column: x => x.ResponsableId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NonConformites",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganisationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProcessusId = table.Column<Guid>(type: "uuid", nullable: false),
                    Reference = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    DateDetection = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DetecteParId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false),
                    Source = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Gravite = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Statut = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nature = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ResponsableTraitementId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NonConformites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NonConformites_Processus_ProcessusId",
                        column: x => x.ProcessusId,
                        principalTable: "Processus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NonConformites_Utilisateurs_DetecteParId",
                        column: x => x.DetecteParId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NonConformites_Utilisateurs_ResponsableTraitementId",
                        column: x => x.ResponsableTraitementId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PointsControle",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganisationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProcessusId = table.Column<Guid>(type: "uuid", nullable: false),
                    Nom = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Frequence = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ResponsableId = table.Column<Guid>(type: "uuid", nullable: false),
                    Actif = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PointsControle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PointsControle_Processus_ProcessusId",
                        column: x => x.ProcessusId,
                        principalTable: "Processus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PointsControle_Utilisateurs_ResponsableId",
                        column: x => x.ResponsableId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Procedures",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganisationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProcessusId = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Titre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Objectif = table.Column<string>(type: "text", nullable: false),
                    DomaineApplication = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    ResponsableId = table.Column<Guid>(type: "uuid", nullable: false),
                    Statut = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Procedures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Procedures_Processus_ProcessusId",
                        column: x => x.ProcessusId,
                        principalTable: "Processus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Procedures_Utilisateurs_ResponsableId",
                        column: x => x.ResponsableId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProcessusActeurs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganisationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProcessusId = table.Column<Guid>(type: "uuid", nullable: false),
                    UtilisateurId = table.Column<Guid>(type: "uuid", nullable: false),
                    TypeActeur = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DateAffectation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessusActeurs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessusActeurs_Processus_ProcessusId",
                        column: x => x.ProcessusId,
                        principalTable: "Processus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProcessusActeurs_Utilisateurs_UtilisateurId",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VersionsDocument",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DocumentId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganisationId = table.Column<Guid>(type: "uuid", nullable: false),
                    NumeroVersion = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Statut = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    FichierPath = table.Column<string>(type: "text", nullable: true),
                    CommentaireRevision = table.Column<string>(type: "text", nullable: true),
                    EtabliParId = table.Column<Guid>(type: "uuid", nullable: false),
                    DateEtablissement = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    VerifieParId = table.Column<Guid>(type: "uuid", nullable: true),
                    DateVerification = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ValideParId = table.Column<Guid>(type: "uuid", nullable: true),
                    DateValidation = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DateMiseEnVigueur = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VersionsDocument", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VersionsDocument_Documents_DocumentId",
                        column: x => x.DocumentId,
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VersionsDocument_Utilisateurs_EtabliParId",
                        column: x => x.EtabliParId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VersionsDocument_Utilisateurs_ValideParId",
                        column: x => x.ValideParId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VersionsDocument_Utilisateurs_VerifieParId",
                        column: x => x.VerifieParId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IndicateursValeurs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganisationId = table.Column<Guid>(type: "uuid", nullable: false),
                    IndicateurId = table.Column<Guid>(type: "uuid", nullable: false),
                    Periode = table.Column<string>(type: "text", nullable: false),
                    Valeur = table.Column<float>(type: "real", nullable: false),
                    Commentaire = table.Column<string>(type: "text", nullable: true),
                    DateMesure = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SaisiParId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndicateursValeurs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IndicateursValeurs_Indicateurs_IndicateurId",
                        column: x => x.IndicateurId,
                        principalTable: "Indicateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IndicateursValeurs_Utilisateurs_SaisiParId",
                        column: x => x.SaisiParId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ActionsCorrectives",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NonConformiteId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ResponsableId = table.Column<Guid>(type: "uuid", nullable: false),
                    DateEcheance = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Statut = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DateRealisation = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PreuveEnregistrementId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActionsCorrectives", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActionsCorrectives_Enregistrements_PreuveEnregistrementId",
                        column: x => x.PreuveEnregistrementId,
                        principalTable: "Enregistrements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ActionsCorrectives_NonConformites_NonConformiteId",
                        column: x => x.NonConformiteId,
                        principalTable: "NonConformites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActionsCorrectives_Utilisateurs_ResponsableId",
                        column: x => x.ResponsableId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AnalysesCausesNC",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NonConformiteId = table.Column<Guid>(type: "uuid", nullable: false),
                    MethodeAnalyse = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    DateAnalyse = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AnalyseParId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalysesCausesNC", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalysesCausesNC_NonConformites_NonConformiteId",
                        column: x => x.NonConformiteId,
                        principalTable: "NonConformites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AnalysesCausesNC_Utilisateurs_AnalyseParId",
                        column: x => x.AnalyseParId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistoriquesNC",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NonConformiteId = table.Column<Guid>(type: "uuid", nullable: false),
                    AncienStatut = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    NouveauStatut = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DateChangement = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ChangeParId = table.Column<Guid>(type: "uuid", nullable: false),
                    Commentaire = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoriquesNC", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistoriquesNC_NonConformites_NonConformiteId",
                        column: x => x.NonConformiteId,
                        principalTable: "NonConformites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HistoriquesNC_Utilisateurs_ChangeParId",
                        column: x => x.ChangeParId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EvaluationsPointControle",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PointControleId = table.Column<Guid>(type: "uuid", nullable: false),
                    DateEvaluation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Conforme = table.Column<bool>(type: "boolean", nullable: false),
                    Commentaire = table.Column<string>(type: "text", nullable: true),
                    EvalueParId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaluationsPointControle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvaluationsPointControle_PointsControle_PointControleId",
                        column: x => x.PointControleId,
                        principalTable: "PointsControle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EvaluationsPointControle_Utilisateurs_EvalueParId",
                        column: x => x.EvalueParId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Instructions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganisationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProcedureId = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Titre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Statut = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DateCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Instructions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Instructions_Procedures_ProcedureId",
                        column: x => x.ProcedureId,
                        principalTable: "Procedures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActionsCorrectives_NonConformiteId",
                table: "ActionsCorrectives",
                column: "NonConformiteId");

            migrationBuilder.CreateIndex(
                name: "IX_ActionsCorrectives_PreuveEnregistrementId",
                table: "ActionsCorrectives",
                column: "PreuveEnregistrementId");

            migrationBuilder.CreateIndex(
                name: "IX_ActionsCorrectives_ResponsableId",
                table: "ActionsCorrectives",
                column: "ResponsableId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalysesCausesNC_AnalyseParId",
                table: "AnalysesCausesNC",
                column: "AnalyseParId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalysesCausesNC_NonConformiteId",
                table: "AnalysesCausesNC",
                column: "NonConformiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_OrganisationId",
                table: "Documents",
                column: "OrganisationId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_ProcessusId",
                table: "Documents",
                column: "ProcessusId");

            migrationBuilder.CreateIndex(
                name: "IX_Enregistrements_CreeParId",
                table: "Enregistrements",
                column: "CreeParId");

            migrationBuilder.CreateIndex(
                name: "IX_Enregistrements_ProcessusId",
                table: "Enregistrements",
                column: "ProcessusId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluationsPointControle_EvalueParId",
                table: "EvaluationsPointControle",
                column: "EvalueParId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluationsPointControle_PointControleId",
                table: "EvaluationsPointControle",
                column: "PointControleId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoriquesNC_ChangeParId",
                table: "HistoriquesNC",
                column: "ChangeParId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoriquesNC_NonConformiteId",
                table: "HistoriquesNC",
                column: "NonConformiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Indicateurs_OrganisationId",
                table: "Indicateurs",
                column: "OrganisationId");

            migrationBuilder.CreateIndex(
                name: "IX_Indicateurs_ProcessusId",
                table: "Indicateurs",
                column: "ProcessusId");

            migrationBuilder.CreateIndex(
                name: "IX_Indicateurs_ResponsableId",
                table: "Indicateurs",
                column: "ResponsableId");

            migrationBuilder.CreateIndex(
                name: "IX_IndicateursValeurs_IndicateurId",
                table: "IndicateursValeurs",
                column: "IndicateurId");

            migrationBuilder.CreateIndex(
                name: "IX_IndicateursValeurs_SaisiParId",
                table: "IndicateursValeurs",
                column: "SaisiParId");

            migrationBuilder.CreateIndex(
                name: "IX_Instructions_ProcedureId",
                table: "Instructions",
                column: "ProcedureId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformites_DetecteParId",
                table: "NonConformites",
                column: "DetecteParId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformites_ProcessusId",
                table: "NonConformites",
                column: "ProcessusId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformites_ResponsableTraitementId",
                table: "NonConformites",
                column: "ResponsableTraitementId");

            migrationBuilder.CreateIndex(
                name: "IX_Organisations_Code",
                table: "Organisations",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PointsControle_ProcessusId",
                table: "PointsControle",
                column: "ProcessusId");

            migrationBuilder.CreateIndex(
                name: "IX_PointsControle_ResponsableId",
                table: "PointsControle",
                column: "ResponsableId");

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_ProcessusId",
                table: "Procedures",
                column: "ProcessusId");

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_ResponsableId",
                table: "Procedures",
                column: "ResponsableId");

            migrationBuilder.CreateIndex(
                name: "IX_Processus_OrganisationId_Code",
                table: "Processus",
                columns: new[] { "OrganisationId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Processus_PiloteId",
                table: "Processus",
                column: "PiloteId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessusActeurs_ProcessusId_UtilisateurId",
                table: "ProcessusActeurs",
                columns: new[] { "ProcessusId", "UtilisateurId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProcessusActeurs_UtilisateurId",
                table: "ProcessusActeurs",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateurs_Email",
                table: "Utilisateurs",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateurs_OrganisationId",
                table: "Utilisateurs",
                column: "OrganisationId");

            migrationBuilder.CreateIndex(
                name: "IX_VersionsDocument_DocumentId",
                table: "VersionsDocument",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_VersionsDocument_EtabliParId",
                table: "VersionsDocument",
                column: "EtabliParId");

            migrationBuilder.CreateIndex(
                name: "IX_VersionsDocument_ValideParId",
                table: "VersionsDocument",
                column: "ValideParId");

            migrationBuilder.CreateIndex(
                name: "IX_VersionsDocument_VerifieParId",
                table: "VersionsDocument",
                column: "VerifieParId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActionsCorrectives");

            migrationBuilder.DropTable(
                name: "AnalysesCausesNC");

            migrationBuilder.DropTable(
                name: "EvaluationsPointControle");

            migrationBuilder.DropTable(
                name: "HistoriquesNC");

            migrationBuilder.DropTable(
                name: "IndicateursValeurs");

            migrationBuilder.DropTable(
                name: "Instructions");

            migrationBuilder.DropTable(
                name: "ProcessusActeurs");

            migrationBuilder.DropTable(
                name: "VersionsDocument");

            migrationBuilder.DropTable(
                name: "Enregistrements");

            migrationBuilder.DropTable(
                name: "PointsControle");

            migrationBuilder.DropTable(
                name: "NonConformites");

            migrationBuilder.DropTable(
                name: "Indicateurs");

            migrationBuilder.DropTable(
                name: "Procedures");

            migrationBuilder.DropTable(
                name: "Documents");

            migrationBuilder.DropTable(
                name: "Processus");

            migrationBuilder.DropTable(
                name: "Utilisateurs");

            migrationBuilder.DropTable(
                name: "Organisations");
        }
    }
}
