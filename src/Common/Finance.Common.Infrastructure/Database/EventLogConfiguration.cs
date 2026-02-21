using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Common.Infrastructure.Database;

internal sealed class EventLogConfiguration : IEntityTypeConfiguration<EventLogEntity>
{
    public void Configure(EntityTypeBuilder<EventLogEntity> builder)
    {
        builder.ToTable("event_log", Schemas.Common);

        builder.HasKey(e => e.EventId);

        builder.Property(e => e.EventId)
            .HasColumnName("event_id");

        builder.Property(e => e.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(e => e.OccurredAtUtc)
            .HasColumnName("occurred_at_utc")
            .IsRequired();

        builder.Property(e => e.EventType)
            .HasColumnName("event_type")
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(e => e.AggregateType)
            .HasColumnName("aggregate_type")
            .HasMaxLength(80);

        builder.Property(e => e.AggregateId)
            .HasColumnName("aggregate_id");

        builder.Property(e => e.ActorUserId)
            .HasColumnName("actor_user_id")
            .HasMaxLength(120);

        builder.Property(e => e.Severity)
            .HasColumnName("severity")
            .HasMaxLength(16);

        builder.Property(e => e.CorrelationId)
            .HasColumnName("correlation_id")
            .HasMaxLength(64);

        builder.Property(e => e.Data)
            .HasColumnName("data")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.HasIndex(e => new { e.TenantId, e.OccurredAtUtc });
        builder.HasIndex(e => new { e.TenantId, e.EventType, e.OccurredAtUtc });
        builder.HasIndex(e => new { e.TenantId, e.AggregateType, e.AggregateId });
    }
}
