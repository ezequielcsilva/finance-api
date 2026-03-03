using Finance.Modules.Cash.Domain.Recurring;
using Finance.Modules.Cash.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Cash.Infrastructure.Recurring;

internal sealed class RecurringRuleConfiguration : IEntityTypeConfiguration<RecurringRule>
{
    public void Configure(EntityTypeBuilder<RecurringRule> builder)
    {
        builder.ToTable("recurring_rules", Schemas.CashRecurring);

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(r => r.AccountId).HasColumnName("account_id");
        builder.Property(r => r.CreditCardId).HasColumnName("credit_card_id");
        builder.Property(r => r.Amount).HasColumnName("amount").HasPrecision(18, 2).IsRequired();
        builder.Property(r => r.Description).HasColumnName("description").HasMaxLength(500).IsRequired();
        builder.Property(r => r.Frequency).HasColumnName("frequency").HasConversion<int>().IsRequired();
        builder.Property(r => r.StartDateUtc).HasColumnName("start_date_utc").IsRequired();
        builder.Property(r => r.EndDateUtc).HasColumnName("end_date_utc");
        builder.Property(r => r.DayOfWeek).HasColumnName("day_of_week");
        builder.Property(r => r.DayOfMonth).HasColumnName("day_of_month");
        builder.Property(r => r.MonthOfYear).HasColumnName("month_of_year");
        builder.Property(r => r.CategoryId).HasColumnName("category_id");
        builder.Property(r => r.Notes).HasColumnName("notes").HasMaxLength(2000);
        builder.Property(r => r.IsActive).HasColumnName("is_active").IsRequired();
        builder.Property(r => r.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
        builder.Property(r => r.NextOccurrenceUtc).HasColumnName("next_occurrence_utc").IsRequired();

        builder.HasIndex(r => new { r.TenantId, r.NextOccurrenceUtc }).HasDatabaseName("ix_recurring_rules_tenant_next");
    }
}
