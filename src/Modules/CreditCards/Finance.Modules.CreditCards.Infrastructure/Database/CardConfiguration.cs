using Finance.Modules.CreditCards.Domain.Cards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.CreditCards.Infrastructure.Database;

internal sealed class CardConfiguration : IEntityTypeConfiguration<Card>
{
    public void Configure(EntityTypeBuilder<Card> builder)
    {
        builder.ToTable("cards", Schemas.CreditCards, t =>
        {
            t.HasCheckConstraint("chk_closing_day", "closing_day BETWEEN 1 AND 31");
            t.HasCheckConstraint("chk_due_day", "due_day BETWEEN 1 AND 31");
        });

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(c => c.LedgerId).HasColumnName("ledger_id").IsRequired();
        builder.Property(c => c.Name).HasColumnName("name").IsRequired().HasMaxLength(200);
        builder.Property(c => c.ClosingDay).HasColumnName("closing_day").IsRequired();
        builder.Property(c => c.DueDay).HasColumnName("due_day").IsRequired();
        builder.Property(c => c.PaymentAccountId).HasColumnName("payment_account_id").IsRequired();
        builder.Property(c => c.CreditLimit).HasColumnName("credit_limit").HasPrecision(18, 2);
        builder.Property(c => c.Color).HasColumnName("color").HasMaxLength(7);
        builder.Property(c => c.Last4).HasColumnName("last4").HasMaxLength(4);
        builder.Property(c => c.Network).HasColumnName("network").HasMaxLength(20);
        builder.Property(c => c.CurrencyCode).HasColumnName("currency_code").HasMaxLength(3).HasDefaultValue("BRL").IsRequired();
        builder.Property(c => c.BankId).HasColumnName("bank_id");
        builder.Property(c => c.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
    }
}
