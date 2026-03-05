using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;

namespace Finance.Modules.Cash.Application.Ledgers.GetLedger;

internal sealed class GetLedgerHandler(
    ILedgerRepository ledgerRepository,
    ICurrentTenant currentTenant) : IQueryHandler<GetLedgerQuery, LedgerDetailDto?>
{
    public async Task<Result<LedgerDetailDto?>> Handle(GetLedgerQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        Domain.Ledgers.Ledger? ledger = await ledgerRepository.FindByIdAsync(tenantId, request.LedgerId, cancellationToken);

        if (ledger is null)
        {
            return Result.Success<LedgerDetailDto?>(null);
        }

        var dto = new LedgerDetailDto(
            ledger.Id,
            ledger.Name,
            ledger.Type,
            ledger.BusinessEntityId,
            ledger.CreatedAtUtc);
        return Result.Success<LedgerDetailDto?>(dto);
    }
}
