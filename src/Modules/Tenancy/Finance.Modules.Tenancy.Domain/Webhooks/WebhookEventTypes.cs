namespace Finance.Modules.Tenancy.Domain.Webhooks;

/// <summary>
/// Tipos de evento disponíveis para inscrição em webhooks.
/// </summary>
public static class WebhookEventTypes
{
    public const string TransactionCreated = "transaction.created";
    public const string BillCreated = "bill.created";
    public const string LedgerCreated = "ledger.created";
    public const string TenantCreated = "tenant.created";
    public const string PlannedTransactionScheduled = "planned_transaction.scheduled";

    public static readonly IReadOnlySet<string> All = new HashSet<string>
    {
        TransactionCreated,
        BillCreated,
        LedgerCreated,
        TenantCreated,
        PlannedTransactionScheduled
    };
}
