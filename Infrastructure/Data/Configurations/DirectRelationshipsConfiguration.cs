using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalResearchers.Entities;

namespace NationalResearchers.Data.Configurations;

public class DirectRelationshipsConfiguration :
    IEntityTypeConfiguration<Token>,
    IEntityTypeConfiguration<AuditLog>,
    IEntityTypeConfiguration<Notification>,
    IEntityTypeConfiguration<ResearcherRequest>,
    IEntityTypeConfiguration<ScientificProductionReport>,
    IEntityTypeConfiguration<IndicatorSnapshot>,
    IEntityTypeConfiguration<ResearcherExternalIndicator>,
    IEntityTypeConfiguration<FormValidation>,
    IEntityTypeConfiguration<FieldReviewDetail>,
    IEntityTypeConfiguration<ValidationEvidence>,
    IEntityTypeConfiguration<ImportedRecord>,
    IEntityTypeConfiguration<ExternalAcademicLink>,
    IEntityTypeConfiguration<EventAnnouncement>,
    IEntityTypeConfiguration<WorkEvaluation>
{
    public void Configure(EntityTypeBuilder<Token> builder)
    {
        builder.ToTable("Tokens");

        builder.HasKey(x => x.TokenId);

        builder.Property(x => x.Type)
            .HasMaxLength(100);

        builder.Property(x => x.EncryptedValue)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(x => x.ExpiresAt)
            .IsRequired();

        builder.Property(x => x.IsUsed)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.EncryptedValue);

        builder.HasOne(x => x.User)
            .WithMany(u => u.Tokens)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");

        builder.HasKey(x => x.AuditLogId);

        builder.Property(x => x.OperationType)
            .HasMaxLength(100);

        builder.Property(x => x.AffectedEntity)
            .HasMaxLength(200);

        builder.Property(x => x.Timestamp)
            .IsRequired();

        builder.Property(x => x.IpAddress)
            .HasMaxLength(45);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.Timestamp);

        builder.HasOne(x => x.User)
            .WithMany(u => u.AuditLogs)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");

        builder.HasKey(x => x.NotificationId);

        builder.Property(x => x.RelatedEntityType)
            .HasMaxLength(100);

        builder.Property(x => x.NotificationType)
            .HasMaxLength(100);

        builder.Property(x => x.NotificationText)
            .HasMaxLength(2000);

        builder.Property(x => x.SendingStatus)
            .HasMaxLength(50);

        builder.Property(x => x.Timestamp)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.SendingStatus);

        builder.HasOne(x => x.User)
            .WithMany(u => u.Notifications)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<ResearcherRequest> builder)
    {
        builder.ToTable("ResearcherRequests");

        builder.HasKey(x => x.ResearcherRequestId);

        builder.Property(x => x.RequestType)
            .HasMaxLength(100);

        builder.Property(x => x.RequestPurpose)
            .HasMaxLength(300);

        builder.Property(x => x.RequestDescription)
            .HasMaxLength(2000);

        builder.Property(x => x.RequestStatus)
            .HasMaxLength(50);

        builder.Property(x => x.ResponseNote)
            .HasMaxLength(2000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.ResearcherId);
        builder.HasIndex(x => x.RequestStatus);

        builder.HasOne(x => x.User)
            .WithMany(u => u.SentRequests)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Researcher)
            .WithMany(r => r.ReceivedRequests)
            .HasForeignKey(x => x.ResearcherId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<ScientificProductionReport> builder)
    {
        builder.ToTable("ScientificProductionReports");

        builder.HasKey(x => x.ScientificProductionReportId);

        builder.Property(x => x.ReportType)
            .HasMaxLength(100);

        builder.Property(x => x.ReportDescription)
            .HasMaxLength(2000);

        builder.Property(x => x.ReportStatus)
            .HasMaxLength(50);

        builder.Property(x => x.ProcessingResult)
            .HasMaxLength(2000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.ScientificProductionId);
        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.ReportStatus);

        builder.HasOne(x => x.ScientificProduction)
            .WithMany(sp => sp.ScientificProductionReports)
            .HasForeignKey(x => x.ScientificProductionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(u => u.SubmittedReports)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<IndicatorSnapshot> builder)
    {
        builder.ToTable("IndicatorSnapshots");

        builder.HasKey(x => x.IndicatorSnapshotId);

        builder.Property(x => x.IndicatorValue)
            .HasPrecision(18, 4);

        builder.Property(x => x.CalculationTimestamp)
            .IsRequired();

        builder.Property(x => x.DataQualityStatus)
            .HasMaxLength(50);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.IndicatorDefinitionId);
        builder.HasIndex(x => x.CalculationTimestamp);

        builder.HasOne(x => x.IndicatorDefinition)
            .WithMany(d => d.IndicatorSnapshots)
            .HasForeignKey(x => x.IndicatorDefinitionId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(
        EntityTypeBuilder<ResearcherExternalIndicator> builder)
    {
        builder.ToTable("ResearcherExternalIndicators");

        builder.HasKey(x => x.ResearcherExternalIndicatorId);

        builder.Property(x => x.IndicatorType)
            .HasMaxLength(100);

        builder.Property(x => x.Value)
            .HasPrecision(18, 4);

        builder.Property(x => x.Source)
            .HasMaxLength(150);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.ResearcherId);

        builder.HasOne(x => x.Researcher)
            .WithMany(r => r.ExternalIndicators)
            .HasForeignKey(x => x.ResearcherId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<FormValidation> builder)
    {
        builder.ToTable("FormValidations");

        builder.HasKey(x => x.FormValidationId);

        builder.Property(x => x.ValidationStatus)
            .HasMaxLength(50);

        builder.Property(x => x.CurrentVersionNumber)
            .IsRequired();

        builder.Property(x => x.ReviewDecision)
            .HasMaxLength(50);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.ResearcherId);
        builder.HasIndex(x => x.ReviewerUserId);
        builder.HasIndex(x => x.ValidationStatus);

        builder.HasOne(x => x.Researcher)
            .WithMany(r => r.FormValidations)
            .HasForeignKey(x => x.ResearcherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ReviewerUser)
            .WithMany(u => u.ReviewedFormValidations)
            .HasForeignKey(x => x.ReviewerUserId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<FieldReviewDetail> builder)
    {
        builder.ToTable("FieldReviewDetails");

        builder.HasKey(x => x.FieldReviewDetailId);

        builder.Property(x => x.SourceType)
            .HasMaxLength(100);

        builder.Property(x => x.FieldStatus)
            .HasMaxLength(50);

        builder.Property(x => x.ReviewerNotes)
            .HasMaxLength(2000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.FormValidationId);
        builder.HasIndex(x => x.FieldStatus);

        builder.HasOne(x => x.FormValidation)
            .WithMany(fv => fv.FieldReviewDetails)
            .HasForeignKey(x => x.FormValidationId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<ValidationEvidence> builder)
    {
        builder.ToTable("ValidationEvidences");

        builder.HasKey(x => x.ValidationEvidenceId);

        builder.Property(x => x.EvidenceType)
            .HasMaxLength(100);

        builder.Property(x => x.FileName)
            .HasMaxLength(255);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.StorageKey)
            .HasMaxLength(500);

        builder.Property(x => x.VerificationStatus)
            .HasMaxLength(50);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.FieldReviewDetailId);
        builder.HasIndex(x => x.UserId);

        builder.HasOne(x => x.FieldReviewDetail)
            .WithMany(fr => fr.ValidationEvidences)
            .HasForeignKey(x => x.FieldReviewDetailId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(u => u.UploadedEvidences)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<ImportedRecord> builder)
    {
        builder.ToTable("ImportedRecords");

        builder.HasKey(x => x.ImportedRecordId);

        builder.Property(x => x.ExternalReference)
            .HasMaxLength(200);

        builder.Property(x => x.RecordStatus)
            .HasMaxLength(50);

        builder.Property(x => x.MatchingScore)
            .HasPrecision(5, 2);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.ResearcherId);
        builder.HasIndex(x => x.ExternalReference);
        builder.HasIndex(x => x.RecordStatus);

        builder.HasOne(x => x.Researcher)
            .WithMany(r => r.ImportedRecords)
            .HasForeignKey(x => x.ResearcherId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<ExternalAcademicLink> builder)
    {
        builder.ToTable("ExternalAcademicLinks");

        builder.HasKey(x => x.ExternalLinkId);

        builder.Property(x => x.PlatformName)
            .HasMaxLength(100);

        builder.Property(x => x.ExternalIdentifier)
            .HasMaxLength(255);

        builder.Property(x => x.LinkSource)
            .HasMaxLength(100);

        builder.Property(x => x.LinkStatus)
            .HasMaxLength(50);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.ResearcherId);

        builder.HasOne(x => x.Researcher)
            .WithMany(r => r.ExternalAcademicLinks)
            .HasForeignKey(x => x.ResearcherId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<EventAnnouncement> builder)
    {
        builder.ToTable("EventAnnouncements");

        builder.HasKey(x => x.AnnouncementId);

        builder.Property(x => x.AnnouncementType)
            .HasMaxLength(100);

        builder.Property(x => x.AnnouncementTitle)
            .HasMaxLength(300);

        builder.Property(x => x.AnnouncementDescription)
            .HasMaxLength(4000);

        builder.Property(x => x.AnnouncementLink)
            .HasMaxLength(1000);

        builder.Property(x => x.EventLocation)
            .HasMaxLength(300);

        builder.Property(x => x.PublisherName)
            .HasMaxLength(200);

        builder.Property(x => x.AnnouncementStatus)
            .HasMaxLength(50);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.OrganizationId);
        builder.HasIndex(x => x.AnnouncementStatus);

        builder.HasOne(x => x.Organization)
            .WithMany(o => o.EventAnnouncements)
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<WorkEvaluation> builder)
    {
        builder.ToTable("WorkEvaluations");

        builder.HasKey(x => x.EvaluationId);

        builder.Property(x => x.EvaluationType)
            .HasMaxLength(100);

        builder.Property(x => x.EvaluationDate)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.ResearcherRequestId);
        builder.HasIndex(x => x.UserId);

        builder.HasOne(x => x.ResearcherRequest)
            .WithMany(rr => rr.WorkEvaluations)
            .HasForeignKey(x => x.ResearcherRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(u => u.WorkEvaluations)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

