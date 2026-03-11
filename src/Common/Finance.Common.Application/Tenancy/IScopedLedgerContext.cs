namespace Finance.Common.Application.Tenancy;

/// <summary>
/// Scoped ledger context for the current request. Set by LedgerContextMiddleware
/// when endpoint has RequireLedgerAttribute and X-Ledger-Id is valid.
/// </summary>
public interface IScopedLedgerContext
{
    Guid? LedgerId { get; }

    void Set(Guid ledgerId);
}
