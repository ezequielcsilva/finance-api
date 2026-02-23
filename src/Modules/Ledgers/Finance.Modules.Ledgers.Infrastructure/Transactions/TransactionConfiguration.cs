using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.CostCenters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Ledgers.Infrastructure.Transactions;

internal sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .HasColumnName("id");

        builder.Property(t => t.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(t => t.AccountId)
            .HasColumnName("account_id")
            .IsRequired();

        builder.Property(t => t.Amount)
            .HasColumnName("amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(t => t.Description)
            .HasColumnName("description")
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(t => t.OccurredAtUtc)
            .HasColumnName("occurred_at_utc")
            .IsRequired();

        builder.Property(t => t.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Property(t => t.ReversalOfTransactionId)
            .HasColumnName("reversal_of_transaction_id");

        builder.Property(t => t.TransferGroupId)
            .HasColumnName("transfer_group_id");

        builder.Property(t => t.TransferKind)
            .HasColumnName("transfer_kind")
            .HasMaxLength(50);

        builder.Property(t => t.CategoryId)
            .HasColumnName("category_id");

        builder.Property(t => t.CostCenterId)
            .HasColumnName("cost_center_id");

        builder.Property(t => t.Tags)
            .HasColumnName("tags")
            .HasMaxLength(200);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<CostCenter>()
            .WithMany()
            .HasForeignKey(t => t.CostCenterId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
