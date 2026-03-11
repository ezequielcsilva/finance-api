namespace Finance.Common.Presentation.Endpoints;

/// <summary>
/// Marks an endpoint as requiring X-Ledger-Id header. LedgerContextMiddleware
/// will validate the ledger belongs to the tenant before allowing the request.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class RequireLedgerAttribute : Attribute
{
    public bool RequireLedger { get; set; } = true;
}
