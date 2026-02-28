using Finance.Modules.Ledgers.Domain.Goals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Ledgers.Infrastructure.Goals;

internal sealed class GoalConfiguration : IEntityTypeConfiguration<Goal>
{
    public void Configure(EntityTypeBuilder<Goal> builder)
    {
        builder.ToTable("goals");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.Id)
            .HasColumnName("id");

        builder.Property(g => g.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(g => g.LedgerId)
            .HasColumnName("ledger_id")
            .IsRequired();

        builder.Property(g => g.Name)
            .HasColumnName("name")
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(g => g.TargetAmount)
            .HasColumnName("target_amount")
            .HasPrecision(18, 2);

        builder.Property(g => g.MonthlyContribution)
            .HasColumnName("monthly_contribution")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(g => g.TargetDate)
            .HasColumnName("target_date");

        builder.Property(g => g.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(g => g.ReserveAccountId)
            .HasColumnName("reserve_account_id");

        builder.Property(g => g.DayOfMonth)
            .HasColumnName("day_of_month");

        builder.Property(g => g.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.HasIndex(g => new { g.TenantId, g.LedgerId });
    }
}
