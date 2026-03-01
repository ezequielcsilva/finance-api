using Finance.Modules.CreditCards.Domain.Payments;
using Finance.Modules.CreditCards.Domain.Statements;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.CreditCards.Infrastructure.Database;

internal sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments", Schemas.CreditCards, t =>
        {
            t.HasCheckConstraint("chk_payment_amount_positive", "amount > 0");
        });

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(p => p.StatementId).HasColumnName("statement_id").IsRequired();
        builder.Property(p => p.Amount).HasColumnName("amount").HasPrecision(18, 2).IsRequired();
        builder.Property(p => p.OccurredAtUtc).HasColumnName("occurred_at_utc").IsRequired();
        builder.Property(p => p.Description).HasColumnName("description").HasMaxLength(500);
        builder.Property(p => p.TransferGroupId).HasColumnName("transfer_group_id").IsRequired();
        builder.Property(p => p.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        builder.HasOne<Statement>()
            .WithMany()
            .HasForeignKey(p => p.StatementId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
