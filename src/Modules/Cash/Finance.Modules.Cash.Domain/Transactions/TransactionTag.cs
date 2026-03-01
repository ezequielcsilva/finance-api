using Finance.Common.Domain;

namespace Finance.Modules.Cash.Domain.Transactions;

/// <summary>
/// Many-to-many: Transaction &lt;-&gt; Tag (tag_id is logical ref to taxonomy.tags; no FK cross-schema).
/// </summary>
public sealed class TransactionTag : Entity
{
    private TransactionTag()
    {
    }

    public TransactionTag(Guid transactionId, Guid tagId)
    {
        TransactionId = transactionId;
        TagId = tagId;
    }

    public Guid TransactionId { get; private set; }

    public Guid TagId { get; private set; }
}
