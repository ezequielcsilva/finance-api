using Finance.Modules.Analytics.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Analytics.Infrastructure.Snapshots;

internal sealed class ObligationSnapshotConfiguration : IEntityTypeConfiguration<ObligationSnapshot>
{
    public void Configure(EntityTypeBuilder<ObligationSnapshot> builder)
    {
        builder.ToTable("obligation_snapshots");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PlannedDate).IsRequired();
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.Status).IsRequired().HasMaxLength(50);
    }
}
