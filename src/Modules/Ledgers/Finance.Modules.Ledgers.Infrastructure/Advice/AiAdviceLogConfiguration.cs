using Finance.Modules.Ledgers.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Ledgers.Infrastructure.Advice;

internal sealed class AiAdviceLogConfiguration : IEntityTypeConfiguration<AiAdviceLog>
{
    public void Configure(EntityTypeBuilder<AiAdviceLog> builder)
    {
        builder.ToTable("ai_advice_logs");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("id");

        builder.Property(a => a.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(a => a.SnapshotHash)
            .HasColumnName("snapshot_hash")
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(a => a.Trigger)
            .HasColumnName("trigger")
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(a => a.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Property(a => a.PromptTokens)
            .HasColumnName("prompt_tokens");

        builder.Property(a => a.CompletionTokens)
            .HasColumnName("completion_tokens");

        builder.Property(a => a.ResponseSummary)
            .HasColumnName("response_summary")
            .HasMaxLength(2000);

        builder.HasIndex(a => new { a.TenantId, a.CreatedAtUtc });
    }
}
