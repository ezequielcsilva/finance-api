using Finance.Modules.Tenancy.Domain.Plans;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Tenancy.Infrastructure.Plans;

internal sealed class PlanEntitlementsConfiguration : IEntityTypeConfiguration<PlanEntitlements>
{
    public void Configure(EntityTypeBuilder<PlanEntitlements> builder)
    {
        builder.ToTable("plan_entitlements");
        builder.HasKey(p => p.PlanId);
        builder.Property(p => p.PlanId).HasColumnName("plan_id");
        builder.Property(p => p.MaxPfLedgers).HasColumnName("max_pf_ledgers").IsRequired();
        builder.Property(p => p.MaxBusinessLedgers).HasColumnName("max_business_ledgers").IsRequired();
        builder.Property(p => p.MaxAccounts).HasColumnName("max_accounts").IsRequired();
        builder.Property(p => p.MaxCards).HasColumnName("max_cards").IsRequired();
        builder.Property(p => p.MaxTransactionsPerMonth).HasColumnName("max_transactions_per_month").IsRequired();
        builder.Property(p => p.MaxBusinessTransactionsPerMonth).HasColumnName("max_business_transactions_per_month").IsRequired();
        builder.Property(p => p.FeaturePjReportingEnabled).HasColumnName("feature_pj_reporting_enabled").IsRequired();
        builder.Property(p => p.FeatureAttachmentsEnabled).HasColumnName("feature_attachments_enabled").IsRequired();
        builder.Property(p => p.FeatureImportEnabled).HasColumnName("feature_import_enabled").IsRequired();
        builder.Property(p => p.FeatureWebhooksEnabled).HasColumnName("feature_webhooks_enabled").IsRequired();
        builder.Property(p => p.FeatureAdvancedProjectionEnabled).HasColumnName("feature_advanced_projection_enabled").IsRequired();
        builder.Property(p => p.FeatureBusinessLedgerEnabled).HasColumnName("feature_business_ledger_enabled").IsRequired();
        builder.Property(p => p.FeatureFullPjEnabled).HasColumnName("feature_full_pj_enabled").IsRequired();

        builder.HasOne(pe => pe.Plan)
            .WithOne(p => p.Entitlements)
            .HasForeignKey<PlanEntitlements>(pe => pe.PlanId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
