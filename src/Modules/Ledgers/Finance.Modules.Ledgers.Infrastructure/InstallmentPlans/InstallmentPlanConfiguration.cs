using Finance.Modules.Ledgers.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Finance.Modules.Ledgers.Infrastructure.InstallmentPlans;

internal sealed class InstallmentPlanConfiguration : IEntityTypeConfiguration<InstallmentPlan>
{
    public void Configure(EntityTypeBuilder<InstallmentPlan> builder)
    {
        builder.ToTable("installment_plans");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(p => p.AccountId)
            .HasColumnName("account_id")
            .IsRequired();

        builder.Property(p => p.LedgerId)
            .HasColumnName("ledger_id")
            .IsRequired();

        builder.Property(p => p.Description)
            .HasColumnName("description")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(p => p.CategoryId)
            .HasColumnName("category_id");

        builder.Property(p => p.Kind)
            .HasColumnName("kind")
            .HasDefaultValue(InstallmentPlanKind.CreditCardPurchase)
            .IsRequired();

        builder.Property(p => p.TotalAmount)
            .HasColumnName("total_amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.InstallmentCount)
            .HasColumnName("installment_count")
            .IsRequired();

        builder.Property(p => p.PurchaseDate)
            .HasColumnName("purchase_date")
            .HasColumnType("date")
            .HasConversion(new InstallmentDateOnlyConverter())
            .IsRequired();

        builder.Property(p => p.FirstInstallmentDate)
            .HasColumnName("first_installment_date")
            .HasColumnType("date")
            .HasConversion(new InstallmentDateOnlyConverter())
            .IsRequired();

        builder.Property(p => p.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.HasIndex(p => new { p.TenantId, p.AccountId });
        builder.HasIndex(p => new { p.TenantId, p.LedgerId, p.FirstInstallmentDate });

        builder.HasOne<Account>()
            .WithMany()
            .HasForeignKey(p => p.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Ledger>()
            .WithMany()
            .HasForeignKey(p => p.LedgerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class InstallmentDateOnlyConverter : ValueConverter<DateOnly, DateTime>
{
    public InstallmentDateOnlyConverter()
        : base(
            d => d.ToDateTime(TimeOnly.MinValue),
            d => DateOnly.FromDateTime(d))
    {
    }
}
