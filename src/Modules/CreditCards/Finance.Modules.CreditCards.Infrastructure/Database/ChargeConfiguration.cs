using Finance.Modules.CreditCards.Domain.Charges;
using Finance.Modules.CreditCards.Domain.Statements;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.CreditCards.Infrastructure.Database;

internal sealed class ChargeConfiguration : IEntityTypeConfiguration<Charge>
{
    public void Configure(EntityTypeBuilder<Charge> builder)
    {
        builder.ToTable("charges", Schemas.CreditCards, t =>
        {
            t.HasCheckConstraint("chk_charge_amount_non_positive", "amount <= 0");
        });

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(c => c.StatementId).HasColumnName("statement_id").IsRequired();
        builder.Property(c => c.Amount).HasColumnName("amount").HasPrecision(18, 2).IsRequired();
        builder.Property(c => c.Description).HasColumnName("description").HasMaxLength(500);
        builder.Property(c => c.OccurredAtUtc).HasColumnName("occurred_at_utc").IsRequired();
        builder.Property(c => c.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
        builder.Property(c => c.CategoryId).HasColumnName("category_id");
        builder.Property(c => c.Notes).HasColumnName("notes").HasMaxLength(2000);
        builder.Property(c => c.InstallmentGroupId).HasColumnName("installment_group_id");
        builder.Property(c => c.InstallmentIndex).HasColumnName("installment_index");
        builder.Property(c => c.InstallmentCount).HasColumnName("installment_count");
        builder.Property(c => c.PaidAtUtc).HasColumnName("paid_at_utc");

        builder.HasOne<Statement>()
            .WithMany()
            .HasForeignKey(c => c.StatementId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
