using Finance.Modules.Ledgers.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Ledgers.Infrastructure.Categories;

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("id");

        builder.Property(c => c.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(c => c.Group)
            .HasColumnName("group")
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.Name)
            .HasColumnName("name")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Type)
            .HasColumnName("type")
            .HasDefaultValue(CategoryType.Expense)
            .IsRequired();

        builder.Property(c => c.IsSystem)
            .HasColumnName("is_system")
            .IsRequired();

        builder.Property(c => c.IsArchived)
            .HasColumnName("is_archived")
            .IsRequired();

        builder.Property(c => c.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Property(c => c.UpdatedAtUtc)
            .HasColumnName("updated_at_utc");

        builder.HasIndex(c => new { c.TenantId, c.Group, c.Name })
            .IsUnique();

        builder.HasIndex(c => new { c.TenantId, c.IsArchived });
    }
}
