using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain.Ledgers;

namespace Finance.Modules.Ledgers.Application.Ledgers.GetLedgers;

public sealed class GetLedgersHandler : IQueryHandler<GetLedgersQuery, IReadOnlyList<LedgerResponse>>
{
    private readonly ILedgerRepository _ledgerRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetLedgersHandler(ILedgerRepository ledgerRepository, ICurrentTenant currentTenant)
    {
        _ledgerRepository = ledgerRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<LedgerResponse>>> Handle(GetLedgersQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Ledger> ledgers = await _ledgerRepository.GetAllForTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);

        var response = ledgers
            .Select(l => new LedgerResponse(l.Id, l.Name, l.Type))
            .ToList();

        return Result.Success<IReadOnlyList<LedgerResponse>>(response);
    }
}
