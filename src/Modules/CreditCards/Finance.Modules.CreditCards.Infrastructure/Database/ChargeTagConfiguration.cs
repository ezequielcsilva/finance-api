using Finance.Modules.CreditCards.Domain.Charges;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.CreditCards.Infrastructure.Database;

internal sealed class ChargeTagConfiguration : IEntityTypeConfiguration<ChargeTag>
{
    public void Configure(EntityTypeBuilder<ChargeTag> builder)
    {
        builder.ToTable("charge_tags", Schemas.CreditCards);

        builder.HasKey(ct => new { ct.ChargeId, ct.TagId });

        builder.Property(ct => ct.ChargeId).HasColumnName("charge_id");
        builder.Property(ct => ct.TagId).HasColumnName("tag_id");

        builder.HasOne<Charge>()
            .WithMany()
            .HasForeignKey(ct => ct.ChargeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
