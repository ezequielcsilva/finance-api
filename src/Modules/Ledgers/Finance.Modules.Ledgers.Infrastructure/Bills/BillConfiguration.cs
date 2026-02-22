using Finance.Modules.Ledgers.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Ledgers.Infrastructure.Bills;

internal sealed class BillConfiguration : IEntityTypeConfiguration<Bill>
{
    public void Configure(EntityTypeBuilder<Bill> builder)
    {
        builder.ToTable("bills");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasColumnName("id");

        builder.Property(b => b.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(b => b.LedgerId)
            .HasColumnName("ledger_id")
            .IsRequired();

        builder.Property(b => b.Name)
            .HasColumnName("name")
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Amount)
            .HasColumnName("amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.DueDay)
            .HasColumnName("due_day")
            .IsRequired();

        builder.Property(b => b.Frequency)
            .HasColumnName("frequency")
            .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<BillFrequency>(v))
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.Category)
            .HasColumnName("category")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.IsEssential)
            .HasColumnName("is_essential")
            .IsRequired();

        builder.Property(b => b.PaymentAccountId)
            .HasColumnName("payment_account_id")
            .IsRequired();

        builder.Property(b => b.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.HasIndex(b => new { b.TenantId, b.LedgerId });
    }
}
