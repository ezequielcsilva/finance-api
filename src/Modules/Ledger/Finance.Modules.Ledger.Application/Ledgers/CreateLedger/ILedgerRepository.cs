using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.Ledgers.CreateLedger;

public interface ILedgerRepository
{
    Task AddAsync(Ledger ledger, CancellationToken cancellationToken = default);
}
