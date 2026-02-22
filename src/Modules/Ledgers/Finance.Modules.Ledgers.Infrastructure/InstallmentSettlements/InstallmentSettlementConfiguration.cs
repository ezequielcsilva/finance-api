using Finance.Modules.Ledgers.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Ledgers.Infrastructure.InstallmentSettlements;

internal sealed class InstallmentSettlementConfiguration : IEntityTypeConfiguration<InstallmentSettlement>
{
    public void Configure(EntityTypeBuilder<InstallmentSettlement> builder)
    {
        builder.ToTable("installment_settlements");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .HasColumnName("id");

        builder.Property(s => s.InstallmentPlanId)
            .HasColumnName("installment_plan_id")
            .IsRequired();

        builder.Property(s => s.SettledAmount)
            .HasColumnName("settled_amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.DiscountAmount)
            .HasColumnName("discount_amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.SettledAtUtc)
            .HasColumnName("settled_at_utc")
            .IsRequired();

        builder.HasIndex(s => s.InstallmentPlanId);

        builder.HasOne<InstallmentPlan>()
            .WithMany()
            .HasForeignKey(s => s.InstallmentPlanId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
