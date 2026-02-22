using Finance.Modules.Ledgers.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Ledgers.Infrastructure.Advice;

internal sealed class TenantAiAdviceSettingsConfiguration : IEntityTypeConfiguration<TenantAiAdviceSettings>
{
    public void Configure(EntityTypeBuilder<TenantAiAdviceSettings> builder)
    {
        builder.ToTable("tenant_ai_advice_settings");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .HasColumnName("id");

        builder.Property(s => s.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(s => s.MinHoursBetweenCalls)
            .HasColumnName("min_hours_between_calls")
            .IsRequired();

        builder.Property(s => s.MonthlyCommitmentIncreasePctThreshold)
            .HasColumnName("monthly_commitment_increase_pct_threshold")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.BillsCluster15To20RatioThreshold)
            .HasColumnName("bills_cluster_15_to_20_ratio_threshold")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.CardUtilizationPctThreshold)
            .HasColumnName("card_utilization_pct_threshold")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.LargeTransactionAmountThreshold)
            .HasColumnName("large_transaction_amount_threshold")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasIndex(s => s.TenantId)
            .IsUnique();
    }
}
