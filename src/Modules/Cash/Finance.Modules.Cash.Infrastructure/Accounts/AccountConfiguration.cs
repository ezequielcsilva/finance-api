using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Domain.Banks;
using Finance.Modules.Cash.Domain.Ledgers;
using Finance.Modules.Cash.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Cash.Infrastructure.Accounts;

internal sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts", Schemas.Cash, t =>
        {
            t.HasCheckConstraint("chk_account_type", "account_type IN (0, 1, 2, 3)");
        });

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

        builder.Property(a => a.ParentAccountId)
            .HasColumnName("parent_account_id");

        builder.Property(a => a.Color)
            .HasColumnName("color")
            .HasMaxLength(7);

        builder.Property(a => a.Icon)
            .HasColumnName("icon")
            .HasMaxLength(50);

        builder.Property(a => a.CurrencyCode)
            .HasColumnName("currency_code")
            .HasMaxLength(3)
            .HasDefaultValue("BRL")
            .IsRequired();

        builder.Property(a => a.IsArchived)
            .HasColumnName("is_archived")
            .HasDefaultValue(false);

        builder.Property(a => a.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder
            .HasOne<Bank>()
            .WithMany()
            .HasForeignKey(a => a.BankId)
            .OnDelete(DeleteBehavior.SetNull);

        builder
            .HasOne<Ledger>()
            .WithMany()
            .HasForeignKey(a => a.LedgerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
