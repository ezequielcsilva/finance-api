using Finance.Modules.Pockets.Domain.Idempotency;
using Finance.Modules.Pockets.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Pockets.Infrastructure.Idempotency;

internal sealed class IdempotencyKeyConfiguration : IEntityTypeConfiguration<IdempotencyKey>
{
    public void Configure(EntityTypeBuilder<IdempotencyKey> builder)
    {
        builder.ToTable("idempotency_keys", Schemas.Pockets);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(x => x.Key).HasColumnName("key").IsRequired().HasMaxLength(100);
        builder.Property(x => x.Scope).HasColumnName("scope").IsRequired().HasMaxLength(100);
        builder.Property(x => x.RequestHash).HasColumnName("request_hash").HasMaxLength(64);
        builder.Property(x => x.ResponseJson).HasColumnName("response_json").IsRequired();
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        builder.HasIndex(x => new { x.TenantId, x.Scope });
        builder.HasIndex(x => new { x.TenantId, x.Key, x.Scope }).IsUnique();
    }
}
