using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Common.Infrastructure.Outbox;

internal sealed class OutboxMessageConsumerConfiguration : IEntityTypeConfiguration<OutboxMessageConsumer>
{
    private readonly string _schema;

    public OutboxMessageConsumerConfiguration(string schema)
    {
        _schema = schema;
    }

    public void Configure(EntityTypeBuilder<OutboxMessageConsumer> builder)
    {
        builder.ToTable("outbox_message_consumers", _schema);

        builder.HasKey(o => new { o.OutboxMessageId, o.Name });

        builder.Property(o => o.Name)
            .IsRequired()
            .HasMaxLength(500);
    }
}
