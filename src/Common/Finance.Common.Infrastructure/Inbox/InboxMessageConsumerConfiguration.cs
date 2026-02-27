using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Common.Infrastructure.Inbox;

internal sealed class InboxMessageConsumerConfiguration : IEntityTypeConfiguration<InboxMessageConsumer>
{
    private readonly string _schema;

    public InboxMessageConsumerConfiguration(string schema)
    {
        _schema = schema;
    }

    public void Configure(EntityTypeBuilder<InboxMessageConsumer> builder)
    {
        builder.ToTable("inbox_message_consumers", _schema);

        builder.HasKey(o => new { o.InboxMessageId, o.Name });

        builder.Property(o => o.Name)
            .IsRequired()
            .HasMaxLength(500);
    }
}
