using Finance.Modules.Pockets.Domain.Pockets;
using Finance.Modules.Pockets.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Pockets.Infrastructure.Pockets;

internal sealed class PocketConfiguration : IEntityTypeConfiguration<Pocket>
{
    public void Configure(EntityTypeBuilder<Pocket> builder)
    {
        builder.ToTable("pockets", Schemas.Pockets);

        builder.HasKey(p => p.Id);

        builder.Property(p => p.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(p => p.LedgerId).HasColumnName("ledger_id").IsRequired();
        builder.Property(p => p.AccountId).HasColumnName("account_id").IsRequired();
        builder.Property(p => p.Name).HasColumnName("name").IsRequired().HasMaxLength(200);
        builder.Property(p => p.Description).HasColumnName("description").HasMaxLength(500);
        builder.Property(p => p.Color).HasColumnName("color").HasMaxLength(7);
        builder.Property(p => p.Icon).HasColumnName("icon").HasMaxLength(50);
        builder.Property(p => p.TargetAmount).HasColumnName("target_amount").HasPrecision(18, 2);
        builder.Property(p => p.TargetDate).HasColumnName("target_date");
        builder.Property(p => p.IsActive).HasColumnName("is_active").HasDefaultValue(true);
        builder.Property(p => p.IsArchived).HasColumnName("is_archived").HasDefaultValue(false);
        builder.Property(p => p.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
        builder.Property(p => p.UpdatedAtUtc).HasColumnName("updated_at_utc");

        builder.HasIndex(p => p.TenantId);
        builder.HasIndex(p => p.LedgerId);
        builder.HasIndex(p => p.AccountId).IsUnique();

        // No FK to Cash - LedgerId and AccountId are logical references
    }
}
