using Finance.Modules.Cash.Domain.Transactions;
using Finance.Modules.Cash.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Cash.Infrastructure.Transactions;

internal sealed class TransactionTagConfiguration : IEntityTypeConfiguration<TransactionTag>
{
    public void Configure(EntityTypeBuilder<TransactionTag> builder)
    {
        builder.ToTable("transaction_tags", Schemas.Cash);

        builder.HasKey(tt => new { tt.TransactionId, tt.TagId });

        builder.Property(tt => tt.TransactionId)
            .HasColumnName("transaction_id")
            .IsRequired();

        builder.Property(tt => tt.TagId)
            .HasColumnName("tag_id")
            .IsRequired();

        builder.HasOne<Transaction>()
            .WithMany()
            .HasForeignKey(tt => tt.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
