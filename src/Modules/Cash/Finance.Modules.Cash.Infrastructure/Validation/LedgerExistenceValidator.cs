using Finance.Common.Application.Validation;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Ledgers;

namespace Finance.Modules.Cash.Infrastructure.Validation;

internal sealed class LedgerExistenceValidator : ILedgerExistenceValidator
{
    private readonly ILedgerRepository _ledgerRepository;

    public LedgerExistenceValidator(ILedgerRepository ledgerRepository)
    {
        _ledgerRepository = ledgerRepository;
    }

    public async Task<bool> ExistsAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default)
    {
        Ledger? ledger = await _ledgerRepository.FindByIdAsync(tenantId, ledgerId, cancellationToken);
        return ledger is not null;
    }
}
