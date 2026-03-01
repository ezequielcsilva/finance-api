using Finance.Modules.Cash.Domain.LedgerPeriods;

namespace Finance.Modules.Cash.Application.Abstractions.Data;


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
    Task AddAsync(LedgerPeriod period, CancellationToken cancellationToken = default);
}
