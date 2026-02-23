using Finance.Modules.Ledgers.Domain.LedgerPeriods;

namespace Finance.Modules.Ledgers.Application.LedgerPeriods;

public interface ILedgerPeriodRepository
{
    Task<LedgerPeriod?> FindAsync(
        Guid tenantId,
        Guid ledgerId,
        int year,
        int month,
        CancellationToken cancellationToken = default);

    Task<bool> IsPeriodClosedAsync(
        Guid tenantId,
        Guid ledgerId,
        int year,
        int month,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        LedgerPeriod period,
        CancellationToken cancellationToken = default);
}
