using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;

namespace Finance.Modules.Cash.Application.Accounts.GetAccount;

internal sealed class GetAccountHandler(
    IAccountDetailReader reader,
    ICurrentTenant currentTenant,
    ICurrentLedger currentLedger) : IQueryHandler<GetAccountQuery, AccountDetailDto?>
{
    public async Task<Result<AccountDetailDto?>> Handle(GetAccountQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        Guid ledgerId = currentLedger.GetRequiredLedgerId();
        AccountDetailDto? dto = await reader.GetByIdAndLedgerAsync(tenantId, ledgerId, request.AccountId, cancellationToken);
        return Result.Success<AccountDetailDto?>(dto);
    }
}
