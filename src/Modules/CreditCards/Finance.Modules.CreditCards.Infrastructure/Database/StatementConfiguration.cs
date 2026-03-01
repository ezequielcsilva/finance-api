using Finance.Modules.CreditCards.Domain.Cards;
using Finance.Modules.CreditCards.Domain.Statements;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.CreditCards.Infrastructure.Database;

internal sealed class StatementConfiguration : IEntityTypeConfiguration<Statement>
{
    public void Configure(EntityTypeBuilder<Statement> builder)
    {
        builder.ToTable("statements", Schemas.CreditCards);

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(s => s.CardId).HasColumnName("card_id").IsRequired();
        builder.Property(s => s.Year).HasColumnName("year").IsRequired();
        builder.Property(s => s.Month).HasColumnName("month").IsRequired();
        builder.Property(s => s.DueDate).HasColumnName("due_date").IsRequired();
        builder.Property(s => s.Status).HasColumnName("status").IsRequired().HasMaxLength(20);
        builder.Property(s => s.TotalCharges).HasColumnName("total_charges").HasPrecision(18, 2).HasDefaultValue(0).IsRequired();
        builder.Property(s => s.TotalPayments).HasColumnName("total_payments").HasPrecision(18, 2).HasDefaultValue(0).IsRequired();
        builder.Property(s => s.PeriodStartAtUtc).HasColumnName("period_start_at_utc").IsRequired();
        builder.Property(s => s.PeriodEndAtUtc).HasColumnName("period_end_at_utc").IsRequired();
        builder.Property(s => s.ClosingAtUtc).HasColumnName("closing_at_utc");
        builder.Property(s => s.ClosedAtUtc).HasColumnName("closed_at_utc");
        builder.Property(s => s.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        builder.HasOne<Card>()
            .WithMany()
            .HasForeignKey(s => s.CardId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => new { s.CardId, s.Year, s.Month }).IsUnique();
        builder.HasIndex(s => new { s.CardId, s.PeriodStartAtUtc, s.PeriodEndAtUtc });
    }
}
