namespace Finance.Common.Application.Tenancy;

/// <summary>
/// Provides the current ledger ID for the request context.
/// Set by LedgerContextMiddleware when X-Ledger-Id header is present and valid.
/// Required for ledger-scoped endpoints (transactions, accounts, credit cards, etc.).
/// </summary>
public interface ICurrentLedger
{
    Guid? LedgerId { get; }

    Guid GetRequiredLedgerId();
}
