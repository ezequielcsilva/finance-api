using Finance.Common.Application.Cash;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Ledgers;

namespace Finance.Modules.Cash.Infrastructure.Ledgers;

internal sealed class CashLedgerProvisioningService : ICashLedgerProvisioningService
{
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CashLedgerProvisioningService(
        ILedgerRepository ledgerRepository,
        IUnitOfWork unitOfWork)
    {
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> EnsureBusinessLedgerForEntityAsync(Guid tenantId, Guid businessEntityId, string businessEntityName, CancellationToken cancellationToken = default)
    {
        Ledger? existing = await _ledgerRepository.FindByBusinessEntityIdAsync(tenantId, businessEntityId, cancellationToken);
        if (existing is not null)
        {
            return existing.Id;
        }

        var ledger = Ledger.CreateBusiness(tenantId, businessEntityId, $"PJ - {businessEntityName}");
        await _ledgerRepository.AddAsync(ledger, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ledger.Id;
    }
}
