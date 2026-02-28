using Finance.Modules.Ledgers.Domain.Bills;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Finance.Modules.Ledgers.Infrastructure.Bills;

internal sealed class BillPaymentConfiguration : IEntityTypeConfiguration<BillPayment>
{
    public void Configure(EntityTypeBuilder<BillPayment> builder)
    {
        builder.ToTable("bill_payments");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasColumnName("id");

        builder.Property(b => b.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(b => b.BillId)
            .HasColumnName("bill_id")
            .IsRequired();

        builder.Property(b => b.AccountId)
            .HasColumnName("account_id")
            .IsRequired();

        builder.Property(b => b.CategoryId)
            .HasColumnName("category_id");

        builder.Property(b => b.Amount)
            .HasColumnName("amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.PlannedDate)
            .HasColumnName("planned_date")
            .HasConversion(new BillPaymentDateOnlyConverter())
            .IsRequired();

        builder.Property(b => b.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.HasIndex(b => new { b.TenantId, b.BillId, b.PlannedDate });
    }
}

internal sealed class BillPaymentDateOnlyConverter : ValueConverter<DateOnly, DateTime>
{
    public BillPaymentDateOnlyConverter()
        : base(
            d => DateTime.SpecifyKind(d.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc),
            d => DateOnly.FromDateTime(d))
    {
    }
}
