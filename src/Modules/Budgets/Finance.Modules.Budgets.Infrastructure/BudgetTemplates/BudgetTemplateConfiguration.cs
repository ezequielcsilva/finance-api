using Finance.Modules.Budgets.Domain.BudgetTemplates;
using Finance.Modules.Budgets.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Budgets.Infrastructure.BudgetTemplates;

internal sealed class BudgetTemplateConfiguration : IEntityTypeConfiguration<BudgetTemplate>
{
    public void Configure(EntityTypeBuilder<BudgetTemplate> builder)
    {
        builder.ToTable("budget_templates", Schemas.Budgets);

        builder.HasKey(t => t.Id);

        builder.Property(t => t.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(t => t.LedgerId).HasColumnName("ledger_id");
        builder.Property(t => t.CategoryId).HasColumnName("category_id").IsRequired();
        builder.Property(t => t.Amount).HasColumnName("amount").HasPrecision(14, 2).IsRequired();
        builder.Property(t => t.CurrencyCode).HasColumnName("currency_code").HasMaxLength(3).IsRequired();
        builder.Property(t => t.RecurrenceType).HasColumnName("recurrence_type").IsRequired();
        builder.Property(t => t.StartYear).HasColumnName("start_year").IsRequired();
        builder.Property(t => t.StartMonth).HasColumnName("start_month").IsRequired();
        builder.Property(t => t.EndYear).HasColumnName("end_year");
        builder.Property(t => t.EndMonth).HasColumnName("end_month");
        builder.Property(t => t.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();
        builder.Property(t => t.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
        builder.Property(t => t.UpdatedAtUtc).HasColumnName("updated_at_utc").IsRequired();

        builder.HasIndex(t => new { t.TenantId, t.LedgerId, t.IsActive });
    }
}
