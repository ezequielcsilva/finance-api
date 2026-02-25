using Finance.Modules.Ledgers.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Ledgers.Infrastructure.Accounts;

internal sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("id");

        builder.Property(a => a.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(a => a.LedgerId)
            .HasColumnName("ledger_id")
            .IsRequired();

        builder.Property(a => a.Name)
            .HasColumnName("name")
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.AccountNumber)
            .HasColumnName("account_number")
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(a => a.BankId)
            .HasColumnName("bank_id");

        builder.Property(a => a.Agency)
            .HasColumnName("agency")
            .HasMaxLength(20);

        builder.Property(a => a.AccountType)
            .HasColumnName("account_type")
            .HasDefaultValue(AccountType.Checking)
            .IsRequired();

        builder.Property(a => a.ClosingDay)
            .HasColumnName("closing_day");

        builder.Property(a => a.DueDay)
            .HasColumnName("due_day");

        builder.Property(a => a.PaymentAccountId)
            .HasColumnName("payment_account_id");

        builder.Property(a => a.CreditLimit)
            .HasColumnName("credit_limit")
            .HasPrecision(18, 2);

        builder.Property(a => a.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder
            .HasOne<Bank>()
            .WithMany()
            .HasForeignKey(a => a.BankId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
