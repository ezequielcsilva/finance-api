using Finance.Modules.Budgets.Domain.CategoryBudgets;
using Finance.Modules.Budgets.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Budgets.Infrastructure.CategoryBudgets;

internal sealed class CategoryBudgetConfiguration : IEntityTypeConfiguration<CategoryBudget>
{
    public void Configure(EntityTypeBuilder<CategoryBudget> builder)
    {
        builder.ToTable("category_budgets", Schemas.Budgets);

        builder.HasKey(b => b.Id);

        builder.Property(b => b.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(b => b.LedgerId).HasColumnName("ledger_id");
        builder.Property(b => b.CategoryId).HasColumnName("category_id").IsRequired();
        builder.Property(b => b.PeriodYear).HasColumnName("period_year").IsRequired();
        builder.Property(b => b.PeriodMonth).HasColumnName("period_month").IsRequired();
        builder.Property(b => b.Amount).HasColumnName("amount").HasPrecision(14, 2).IsRequired();
        builder.Property(b => b.CurrencyCode).HasColumnName("currency_code").HasMaxLength(3).IsRequired();
        builder.Property(b => b.Notes).HasColumnName("notes");
        builder.Property(b => b.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
        builder.Property(b => b.UpdatedAtUtc).HasColumnName("updated_at_utc").IsRequired();

        builder.HasIndex(b => new { b.TenantId, b.LedgerId, b.PeriodYear, b.PeriodMonth });
        builder.HasIndex(b => new { b.TenantId, b.CategoryId, b.PeriodYear, b.PeriodMonth });

        // Unique: per ledger (when ledger_id IS NOT NULL)
        builder.HasIndex(b => new { b.TenantId, b.LedgerId, b.CategoryId, b.PeriodYear, b.PeriodMonth })
            .IsUnique()
            .HasFilter("ledger_id IS NOT NULL");

        // Unique: global tenant (when ledger_id IS NULL) - one budget per category/month
        builder.HasIndex(b => new { b.TenantId, b.CategoryId, b.PeriodYear, b.PeriodMonth })
            .IsUnique()
            .HasFilter("ledger_id IS NULL");
    }
}
