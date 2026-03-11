using Finance.Common.Application.Exceptions;
using Finance.Common.Application.Tenancy;

namespace Finance.Common.Infrastructure.Tenancy;

internal sealed class CurrentLedger : ICurrentLedger
{
    private readonly IScopedLedgerContext? _scopedLedgerContext;

    public CurrentLedger(IScopedLedgerContext? scopedLedgerContext = null)
    {
        _scopedLedgerContext = scopedLedgerContext;
    }

    public Guid? LedgerId => _scopedLedgerContext?.LedgerId;

    public Guid GetRequiredLedgerId()
    {
        return LedgerId ?? throw new FinanceException("Ledger.Required", "Ledger ID is required. Send X-Ledger-Id header with a valid ledger GUID.");
    }
}
