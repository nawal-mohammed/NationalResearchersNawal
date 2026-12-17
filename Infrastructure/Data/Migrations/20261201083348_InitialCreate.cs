using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace NationalResearchers.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IndicatorDefinitions",
                columns: table => new
                {
                    IndicatorDefinitionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IndicatorName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    IndicatorDescription = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    DisplayScope = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    UpdateFrequency = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ImplementationStartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    MeasurementUnit = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CalculationFormula = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndicatorDefinitions", x => x.IndicatorDefinitionId);
                });

            migrationBuilder.CreateTable(
                name: "Organizations",
                columns: table => new
                {
                    OrganizationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OrganizationName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    AddedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AccreditationStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    OrganizationType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DetailedAddress = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ParentOrganizationId = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organizations", x => x.OrganizationId);
                    table.CheckConstraint("CK_Organizations_NoSelfParent", "\"ParentOrganizationId\" IS NULL OR \"ParentOrganizationId\" <> \"OrganizationId\"");
                    table.ForeignKey(
                        name: "FK_Organizations_Organizations_ParentOrganizationId",
                        column: x => x.ParentOrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "OrganizationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Participations",
                columns: table => new
                {
                    ParticipationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EventName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    EventType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Location = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    City = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    OrganizingOrganizationName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Participations", x => x.ParticipationId);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    PermissionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.PermissionId);
                });

            migrationBuilder.CreateTable(
                name: "Qualifications",
                columns: table => new
                {
                    QualificationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    QualificationSpecialization = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    QualificationDegree = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    GrantingOrganization = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    GrantingOrganizationCountry = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    QualificationYear = table.Column<int>(type: "integer", nullable: true),
                    StatementStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    DataSource = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Qualifications", x => x.QualificationId);
                });

            migrationBuilder.CreateTable(
                name: "ResearchInterests",
                columns: table => new
                {
                    ResearchInterestId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    InterestName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    InterestDescription = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResearchInterests", x => x.ResearchInterestId);
                });

            migrationBuilder.CreateTable(
                name: "ResearchSpecialties",
                columns: table => new
                {
                    ResearchSpecialtyId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SpecialtyName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    SpecialtyDescription = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    AvailabilityStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    AddedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResearchSpecialties", x => x.ResearchSpecialtyId);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PermissionLevel = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "ScientificProductions",
                columns: table => new
                {
                    ScientificProductionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ScientificProductionTitle = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Doi = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ScientificProductionAbstract = table.Column<string>(type: "text", nullable: true),
                    Keywords = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    SourceRecord = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    SourceLink = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    PublisherName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    ScientificProductionLanguage = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ScientificProductionType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ScientificProductionClassification = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ScientificProductionStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    PublicationYear = table.Column<int>(type: "integer", nullable: true),
                    Issn = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Isbn = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScientificProductions", x => x.ScientificProductionId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    EmailConfirmedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AccountStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    AccountType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "IndicatorSnapshots",
                columns: table => new
                {
                    IndicatorSnapshotId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IndicatorDefinitionId = table.Column<int>(type: "integer", nullable: false),
                    IndicatorValue = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    PeriodStartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PeriodEndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CalculationTimestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DataQualityStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndicatorSnapshots", x => x.IndicatorSnapshotId);
                    table.ForeignKey(
                        name: "FK_IndicatorSnapshots_IndicatorDefinitions_IndicatorDefinition~",
                        column: x => x.IndicatorDefinitionId,
                        principalTable: "IndicatorDefinitions",
                        principalColumn: "IndicatorDefinitionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EventAnnouncements",
                columns: table => new
                {
                    AnnouncementId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OrganizationId = table.Column<int>(type: "integer", nullable: false),
                    AnnouncementType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    AnnouncementTitle = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    AnnouncementDescription = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    AnnouncementLink = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    EventLocation = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    EventStartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PublisherName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    PublicationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AnnouncementStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventAnnouncements", x => x.AnnouncementId);
                    table.ForeignKey(
                        name: "FK_EventAnnouncements_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "OrganizationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrganizationParticipations",
                columns: table => new
                {
                    OrganizationParticipationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OrganizationId = table.Column<int>(type: "integer", nullable: false),
                    ParticipationId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationParticipations", x => x.OrganizationParticipationId);
                    table.ForeignKey(
                        name: "FK_OrganizationParticipations_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "OrganizationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrganizationParticipations_Participations_ParticipationId",
                        column: x => x.ParticipationId,
                        principalTable: "Participations",
                        principalColumn: "ParticipationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    RolePermissionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<int>(type: "integer", nullable: false),
                    PermissionId = table.Column<int>(type: "integer", nullable: false),
                    AssignmentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => x.RolePermissionId);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "PermissionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScientificProductionParticipations",
                columns: table => new
                {
                    ScientificProductionParticipationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ScientificProductionId = table.Column<int>(type: "integer", nullable: false),
                    ParticipationId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScientificProductionParticipations", x => x.ScientificProductionParticipationId);
                    table.ForeignKey(
                        name: "FK_ScientificProductionParticipations_Participations_Participa~",
                        column: x => x.ParticipationId,
                        principalTable: "Participations",
                        principalColumn: "ParticipationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScientificProductionParticipations_ScientificProductions_Sc~",
                        column: x => x.ScientificProductionId,
                        principalTable: "ScientificProductions",
                        principalColumn: "ScientificProductionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    AuditLogId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    BeforeValue = table.Column<string>(type: "text", nullable: true),
                    AfterValue = table.Column<string>(type: "text", nullable: true),
                    OperationType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    AffectedEntity = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IpAddress = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.AuditLogId);
                    table.ForeignKey(
                        name: "FK_AuditLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    NotificationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    RelatedEntityType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    NotificationType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    NotificationText = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    SendingStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Researchers",
                columns: table => new
                {
                    ResearcherId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    NationalId = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    PersonalPhoto = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    BirthDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Gender = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    MaritalStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    CurriculumVitae = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    AcademicBiography = table.Column<string>(type: "text", nullable: true),
                    CurrentProfessionalTitle = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    AccountStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Researchers", x => x.ResearcherId);
                    table.ForeignKey(
                        name: "FK_Researchers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScientificProductionReports",
                columns: table => new
                {
                    ScientificProductionReportId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ScientificProductionId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ReportType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ReportDescription = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ReportDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReportStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ProcessingDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ProcessingResult = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScientificProductionReports", x => x.ScientificProductionReportId);
                    table.ForeignKey(
                        name: "FK_ScientificProductionReports_ScientificProductions_Scientifi~",
                        column: x => x.ScientificProductionId,
                        principalTable: "ScientificProductions",
                        principalColumn: "ScientificProductionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScientificProductionReports_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tokens",
                columns: table => new
                {
                    TokenId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    EncryptedValue = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsUsed = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tokens", x => x.TokenId);
                    table.ForeignKey(
                        name: "FK_Tokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserRoleId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    RoleId = table.Column<int>(type: "integer", nullable: false),
                    OrganizationScope = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: true),
                    AppointmentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => x.UserRoleId);
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ResearchSpecialtyAnnouncements",
                columns: table => new
                {
                    ResearchSpecialtyAnnouncementId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ResearchSpecialtyId = table.Column<int>(type: "integer", nullable: false),
                    AnnouncementId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResearchSpecialtyAnnouncements", x => x.ResearchSpecialtyAnnouncementId);
                    table.ForeignKey(
                        name: "FK_ResearchSpecialtyAnnouncements_EventAnnouncements_Announcem~",
                        column: x => x.AnnouncementId,
                        principalTable: "EventAnnouncements",
                        principalColumn: "AnnouncementId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ResearchSpecialtyAnnouncements_ResearchSpecialties_Research~",
                        column: x => x.ResearchSpecialtyId,
                        principalTable: "ResearchSpecialties",
                        principalColumn: "ResearchSpecialtyId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExternalAcademicLinks",
                columns: table => new
                {
                    ExternalLinkId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ResearcherId = table.Column<int>(type: "integer", nullable: false),
                    PlatformName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ExternalIdentifier = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    LinkSource = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    LinkStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LinkedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalAcademicLinks", x => x.ExternalLinkId);
                    table.ForeignKey(
                        name: "FK_ExternalAcademicLinks_Researchers_ResearcherId",
                        column: x => x.ResearcherId,
                        principalTable: "Researchers",
                        principalColumn: "ResearcherId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FormValidations",
                columns: table => new
                {
                    FormValidationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ResearcherId = table.Column<int>(type: "integer", nullable: false),
                    ReviewerUserId = table.Column<int>(type: "integer", nullable: true),
                    ValidationStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CurrentVersionNumber = table.Column<int>(type: "integer", nullable: false),
                    ReviewDecision = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormValidations", x => x.FormValidationId);
                    table.ForeignKey(
                        name: "FK_FormValidations_Researchers_ResearcherId",
                        column: x => x.ResearcherId,
                        principalTable: "Researchers",
                        principalColumn: "ResearcherId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FormValidations_Users_ReviewerUserId",
                        column: x => x.ReviewerUserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ImportedRecords",
                columns: table => new
                {
                    ImportedRecordId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ResearcherId = table.Column<int>(type: "integer", nullable: true),
                    ExternalReference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    RecordStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    MatchingScore = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportedRecords", x => x.ImportedRecordId);
                    table.ForeignKey(
                        name: "FK_ImportedRecords_Researchers_ResearcherId",
                        column: x => x.ResearcherId,
                        principalTable: "Researchers",
                        principalColumn: "ResearcherId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ResearcherExternalIndicators",
                columns: table => new
                {
                    ResearcherExternalIndicatorId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ResearcherId = table.Column<int>(type: "integer", nullable: false),
                    IndicatorType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Value = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    Source = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    CapturedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResearcherExternalIndicators", x => x.ResearcherExternalIndicatorId);
                    table.ForeignKey(
                        name: "FK_ResearcherExternalIndicators_Researchers_ResearcherId",
                        column: x => x.ResearcherId,
                        principalTable: "Researchers",
                        principalColumn: "ResearcherId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ResearcherInterests",
                columns: table => new
                {
                    ResearcherInterestId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ResearcherId = table.Column<int>(type: "integer", nullable: false),
                    ResearchInterestId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResearcherInterests", x => x.ResearcherInterestId);
                    table.ForeignKey(
                        name: "FK_ResearcherInterests_ResearchInterests_ResearchInterestId",
                        column: x => x.ResearchInterestId,
                        principalTable: "ResearchInterests",
                        principalColumn: "ResearchInterestId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ResearcherInterests_Researchers_ResearcherId",
                        column: x => x.ResearcherId,
                        principalTable: "Researchers",
                        principalColumn: "ResearcherId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ResearcherOrganizationAffiliations",
                columns: table => new
                {
                    ResearcherOrganizationAffiliationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ResearcherId = table.Column<int>(type: "integer", nullable: false),
                    OrganizationId = table.Column<int>(type: "integer", nullable: false),
                    Position = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    AffiliationSource = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IsPrimaryAffiliation = table.Column<bool>(type: "boolean", nullable: true),
                    AffiliationStartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AffiliationEndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AcademicRank = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResearcherOrganizationAffiliations", x => x.ResearcherOrganizationAffiliationId);
                    table.ForeignKey(
                        name: "FK_ResearcherOrganizationAffiliations_Organizations_Organizati~",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "OrganizationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ResearcherOrganizationAffiliations_Researchers_ResearcherId",
                        column: x => x.ResearcherId,
                        principalTable: "Researchers",
                        principalColumn: "ResearcherId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ResearcherParticipations",
                columns: table => new
                {
                    ResearcherParticipationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ResearcherId = table.Column<int>(type: "integer", nullable: false),
                    ParticipationId = table.Column<int>(type: "integer", nullable: false),
                    ResearcherRole = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResearcherParticipations", x => x.ResearcherParticipationId);
                    table.ForeignKey(
                        name: "FK_ResearcherParticipations_Participations_ParticipationId",
                        column: x => x.ParticipationId,
                        principalTable: "Participations",
                        principalColumn: "ParticipationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ResearcherParticipations_Researchers_ResearcherId",
                        column: x => x.ResearcherId,
                        principalTable: "Researchers",
                        principalColumn: "ResearcherId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ResearcherQualifications",
                columns: table => new
                {
                    ResearcherQualificationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ResearcherId = table.Column<int>(type: "integer", nullable: false),
                    QualificationId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResearcherQualifications", x => x.ResearcherQualificationId);
                    table.ForeignKey(
                        name: "FK_ResearcherQualifications_Qualifications_QualificationId",
                        column: x => x.QualificationId,
                        principalTable: "Qualifications",
                        principalColumn: "QualificationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ResearcherQualifications_Researchers_ResearcherId",
                        column: x => x.ResearcherId,
                        principalTable: "Researchers",
                        principalColumn: "ResearcherId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ResearcherRequests",
                columns: table => new
                {
                    ResearcherRequestId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ResearcherId = table.Column<int>(type: "integer", nullable: false),
                    RequestType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RequestPurpose = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    RequestDescription = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    SubmissionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RequestStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ResponseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ResponseNote = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResearcherRequests", x => x.ResearcherRequestId);
                    table.ForeignKey(
                        name: "FK_ResearcherRequests_Researchers_ResearcherId",
                        column: x => x.ResearcherId,
                        principalTable: "Researchers",
                        principalColumn: "ResearcherId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ResearcherRequests_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ResearcherScientificProductions",
                columns: table => new
                {
                    ResearcherScientificProductionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ResearcherId = table.Column<int>(type: "integer", nullable: false),
                    ScientificProductionId = table.Column<int>(type: "integer", nullable: false),
                    AuthorName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    AuthorRole = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    AuthorOrder = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResearcherScientificProductions", x => x.ResearcherScientificProductionId);
                    table.ForeignKey(
                        name: "FK_ResearcherScientificProductions_Researchers_ResearcherId",
                        column: x => x.ResearcherId,
                        principalTable: "Researchers",
                        principalColumn: "ResearcherId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ResearcherScientificProductions_ScientificProductions_Scien~",
                        column: x => x.ScientificProductionId,
                        principalTable: "ScientificProductions",
                        principalColumn: "ScientificProductionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ResearcherSpecialties",
                columns: table => new
                {
                    ResearcherSpecialtyId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ResearcherId = table.Column<int>(type: "integer", nullable: false),
                    ResearchSpecialtyId = table.Column<int>(type: "integer", nullable: false),
                    DeterminationSource = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    SpecialtyOrder = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResearcherSpecialties", x => x.ResearcherSpecialtyId);
                    table.ForeignKey(
                        name: "FK_ResearcherSpecialties_ResearchSpecialties_ResearchSpecialty~",
                        column: x => x.ResearchSpecialtyId,
                        principalTable: "ResearchSpecialties",
                        principalColumn: "ResearchSpecialtyId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ResearcherSpecialties_Researchers_ResearcherId",
                        column: x => x.ResearcherId,
                        principalTable: "Researchers",
                        principalColumn: "ResearcherId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FieldReviewDetails",
                columns: table => new
                {
                    FieldReviewDetailId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FormValidationId = table.Column<int>(type: "integer", nullable: false),
                    SourceType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FieldValue = table.Column<string>(type: "text", nullable: true),
                    FieldStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ReviewerNotes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ReviewDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldReviewDetails", x => x.FieldReviewDetailId);
                    table.ForeignKey(
                        name: "FK_FieldReviewDetails_FormValidations_FormValidationId",
                        column: x => x.FormValidationId,
                        principalTable: "FormValidations",
                        principalColumn: "FormValidationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkEvaluations",
                columns: table => new
                {
                    EvaluationId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ResearcherRequestId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    EvaluationType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ResponseSpeed = table.Column<int>(type: "integer", nullable: true),
                    CooperationQuality = table.Column<int>(type: "integer", nullable: true),
                    CommitmentAndProcedureClarity = table.Column<int>(type: "integer", nullable: true),
                    EvaluationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkEvaluations", x => x.EvaluationId);
                    table.ForeignKey(
                        name: "FK_WorkEvaluations_ResearcherRequests_ResearcherRequestId",
                        column: x => x.ResearcherRequestId,
                        principalTable: "ResearcherRequests",
                        principalColumn: "ResearcherRequestId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkEvaluations_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ValidationEvidences",
                columns: table => new
                {
                    ValidationEvidenceId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FieldReviewDetailId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    EvidenceType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    StorageKey = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    UploadedBy = table.Column<int>(type: "integer", nullable: true),
                    UploadDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    VerificationStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<int>(type: "integer", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ValidationEvidences", x => x.ValidationEvidenceId);
                    table.ForeignKey(
                        name: "FK_ValidationEvidences_FieldReviewDetails_FieldReviewDetailId",
                        column: x => x.FieldReviewDetailId,
                        principalTable: "FieldReviewDetails",
                        principalColumn: "FieldReviewDetailId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ValidationEvidences_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Timestamp",
                table: "AuditLogs",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_EventAnnouncements_AnnouncementStatus",
                table: "EventAnnouncements",
                column: "AnnouncementStatus");

            migrationBuilder.CreateIndex(
                name: "IX_EventAnnouncements_OrganizationId",
                table: "EventAnnouncements",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_ExternalAcademicLinks_ResearcherId",
                table: "ExternalAcademicLinks",
                column: "ResearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_FieldReviewDetails_FieldStatus",
                table: "FieldReviewDetails",
                column: "FieldStatus");

            migrationBuilder.CreateIndex(
                name: "IX_FieldReviewDetails_FormValidationId",
                table: "FieldReviewDetails",
                column: "FormValidationId");

            migrationBuilder.CreateIndex(
                name: "IX_FormValidations_ResearcherId",
                table: "FormValidations",
                column: "ResearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_FormValidations_ReviewerUserId",
                table: "FormValidations",
                column: "ReviewerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FormValidations_ValidationStatus",
                table: "FormValidations",
                column: "ValidationStatus");

            migrationBuilder.CreateIndex(
                name: "IX_ImportedRecords_ExternalReference",
                table: "ImportedRecords",
                column: "ExternalReference");

            migrationBuilder.CreateIndex(
                name: "IX_ImportedRecords_RecordStatus",
                table: "ImportedRecords",
                column: "RecordStatus");

            migrationBuilder.CreateIndex(
                name: "IX_ImportedRecords_ResearcherId",
                table: "ImportedRecords",
                column: "ResearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_IndicatorDefinitions_IndicatorName",
                table: "IndicatorDefinitions",
                column: "IndicatorName",
                unique: true,
                filter: "\"IndicatorName\" IS NOT NULL AND \"IndicatorName\" <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_IndicatorSnapshots_CalculationTimestamp",
                table: "IndicatorSnapshots",
                column: "CalculationTimestamp");

            migrationBuilder.CreateIndex(
                name: "IX_IndicatorSnapshots_IndicatorDefinitionId",
                table: "IndicatorSnapshots",
                column: "IndicatorDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_SendingStatus",
                table: "Notifications",
                column: "SendingStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationParticipations_OrganizationId_ParticipationId",
                table: "OrganizationParticipations",
                columns: new[] { "OrganizationId", "ParticipationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationParticipations_ParticipationId",
                table: "OrganizationParticipations",
                column: "ParticipationId");

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_ParentOrganizationId",
                table: "Organizations",
                column: "ParentOrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Name",
                table: "Permissions",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherExternalIndicators_ResearcherId",
                table: "ResearcherExternalIndicators",
                column: "ResearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherInterests_ResearcherId_ResearchInterestId",
                table: "ResearcherInterests",
                columns: new[] { "ResearcherId", "ResearchInterestId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherInterests_ResearchInterestId",
                table: "ResearcherInterests",
                column: "ResearchInterestId");

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherOrganizationAffiliations_OrganizationId",
                table: "ResearcherOrganizationAffiliations",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherOrganizationAffiliations_ResearcherId_Organizatio~",
                table: "ResearcherOrganizationAffiliations",
                columns: new[] { "ResearcherId", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherParticipations_ParticipationId",
                table: "ResearcherParticipations",
                column: "ParticipationId");

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherParticipations_ResearcherId_ParticipationId",
                table: "ResearcherParticipations",
                columns: new[] { "ResearcherId", "ParticipationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherQualifications_QualificationId",
                table: "ResearcherQualifications",
                column: "QualificationId");

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherQualifications_ResearcherId_QualificationId",
                table: "ResearcherQualifications",
                columns: new[] { "ResearcherId", "QualificationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherRequests_RequestStatus",
                table: "ResearcherRequests",
                column: "RequestStatus");

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherRequests_ResearcherId",
                table: "ResearcherRequests",
                column: "ResearcherId");

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherRequests_UserId",
                table: "ResearcherRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Researchers_UserId",
                table: "Researchers",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Researchers_NationalId",
                table: "Researchers",
                column: "NationalId",
                unique: true,
                filter: "\"NationalId\" IS NOT NULL AND \"NationalId\" <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherScientificProductions_ResearcherId_ScientificProd~",
                table: "ResearcherScientificProductions",
                columns: new[] { "ResearcherId", "ScientificProductionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherScientificProductions_ScientificProductionId",
                table: "ResearcherScientificProductions",
                column: "ScientificProductionId");

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherSpecialties_ResearcherId_ResearchSpecialtyId",
                table: "ResearcherSpecialties",
                columns: new[] { "ResearcherId", "ResearchSpecialtyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResearcherSpecialties_ResearchSpecialtyId",
                table: "ResearcherSpecialties",
                column: "ResearchSpecialtyId");

            migrationBuilder.CreateIndex(
                name: "IX_ResearchInterests_InterestName",
                table: "ResearchInterests",
                column: "InterestName",
                unique: true,
                filter: "\"InterestName\" IS NOT NULL AND \"InterestName\" <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_ResearchSpecialties_SpecialtyName",
                table: "ResearchSpecialties",
                column: "SpecialtyName",
                unique: true,
                filter: "\"SpecialtyName\" IS NOT NULL AND \"SpecialtyName\" <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_ResearchSpecialtyAnnouncements_AnnouncementId",
                table: "ResearchSpecialtyAnnouncements",
                column: "AnnouncementId");

            migrationBuilder.CreateIndex(
                name: "IX_ResearchSpecialtyAnnouncements_ResearchSpecialtyId_Announce~",
                table: "ResearchSpecialtyAnnouncements",
                columns: new[] { "ResearchSpecialtyId", "AnnouncementId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_RoleId_PermissionId",
                table: "RolePermissions",
                columns: new[] { "RoleId", "PermissionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScientificProductionParticipations_ParticipationId",
                table: "ScientificProductionParticipations",
                column: "ParticipationId");

            migrationBuilder.CreateIndex(
                name: "IX_ScientificProductionParticipations_ScientificProductionId_P~",
                table: "ScientificProductionParticipations",
                columns: new[] { "ScientificProductionId", "ParticipationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScientificProductionReports_ReportStatus",
                table: "ScientificProductionReports",
                column: "ReportStatus");

            migrationBuilder.CreateIndex(
                name: "IX_ScientificProductionReports_ScientificProductionId",
                table: "ScientificProductionReports",
                column: "ScientificProductionId");

            migrationBuilder.CreateIndex(
                name: "IX_ScientificProductionReports_UserId",
                table: "ScientificProductionReports",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ScientificProductions_Doi",
                table: "ScientificProductions",
                column: "Doi",
                unique: true,
                filter: "\"Doi\" IS NOT NULL AND \"Doi\" <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_ScientificProductions_PublicationYear",
                table: "ScientificProductions",
                column: "PublicationYear");

            migrationBuilder.CreateIndex(
                name: "IX_ScientificProductions_ScientificProductionType",
                table: "ScientificProductions",
                column: "ScientificProductionType");

            migrationBuilder.CreateIndex(
                name: "IX_Tokens_EncryptedValue",
                table: "Tokens",
                column: "EncryptedValue");

            migrationBuilder.CreateIndex(
                name: "IX_Tokens_UserId",
                table: "Tokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "UX_UserRoles_User_Role_Global",
                table: "UserRoles",
                columns: new[] { "UserId", "RoleId" },
                unique: true,
                filter: "\"OrganizationScope\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_UserRoles_User_Role_Scope",
                table: "UserRoles",
                columns: new[] { "UserId", "RoleId", "OrganizationScope" },
                unique: true,
                filter: "\"OrganizationScope\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Users_PhoneNumber",
                table: "Users",
                column: "PhoneNumber",
                unique: true,
                filter: "\"PhoneNumber\" IS NOT NULL AND \"PhoneNumber\" <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_ValidationEvidences_FieldReviewDetailId",
                table: "ValidationEvidences",
                column: "FieldReviewDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_ValidationEvidences_UserId",
                table: "ValidationEvidences",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkEvaluations_ResearcherRequestId",
                table: "WorkEvaluations",
                column: "ResearcherRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkEvaluations_UserId",
                table: "WorkEvaluations",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "ExternalAcademicLinks");

            migrationBuilder.DropTable(
                name: "ImportedRecords");

            migrationBuilder.DropTable(
                name: "IndicatorSnapshots");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "OrganizationParticipations");

            migrationBuilder.DropTable(
                name: "ResearcherExternalIndicators");

            migrationBuilder.DropTable(
                name: "ResearcherInterests");

            migrationBuilder.DropTable(
                name: "ResearcherOrganizationAffiliations");

            migrationBuilder.DropTable(
                name: "ResearcherParticipations");

            migrationBuilder.DropTable(
                name: "ResearcherQualifications");

            migrationBuilder.DropTable(
                name: "ResearcherScientificProductions");

            migrationBuilder.DropTable(
                name: "ResearcherSpecialties");

            migrationBuilder.DropTable(
                name: "ResearchSpecialtyAnnouncements");

            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "ScientificProductionParticipations");

            migrationBuilder.DropTable(
                name: "ScientificProductionReports");

            migrationBuilder.DropTable(
                name: "Tokens");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "ValidationEvidences");

            migrationBuilder.DropTable(
                name: "WorkEvaluations");

            migrationBuilder.DropTable(
                name: "IndicatorDefinitions");

            migrationBuilder.DropTable(
                name: "ResearchInterests");

            migrationBuilder.DropTable(
                name: "Qualifications");

            migrationBuilder.DropTable(
                name: "EventAnnouncements");

            migrationBuilder.DropTable(
                name: "ResearchSpecialties");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "Participations");

            migrationBuilder.DropTable(
                name: "ScientificProductions");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "FieldReviewDetails");

            migrationBuilder.DropTable(
                name: "ResearcherRequests");

            migrationBuilder.DropTable(
                name: "Organizations");

            migrationBuilder.DropTable(
                name: "FormValidations");

            migrationBuilder.DropTable(
                name: "Researchers");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
