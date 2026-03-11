using Finance.Common.Application.Tenancy;

namespace Finance.Common.Infrastructure.Tenancy;

internal sealed class ScopedLedgerContext : IScopedLedgerContext
{
    public Guid? LedgerId { get; private set; }

    public void Set(Guid ledgerId)
    {
        LedgerId = ledgerId;
    }
}
