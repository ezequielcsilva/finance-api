using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;

namespace Finance.Modules.Cash.Application.Accounts.GetAccount;

internal sealed class GetAccountHandler(
    IAccountDetailReader reader,
    ICurrentTenant currentTenant) : IQueryHandler<GetAccountQuery, AccountDetailDto?>
{
    public async Task<Result<AccountDetailDto?>> Handle(GetAccountQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        AccountDetailDto? dto = await reader.GetByIdAsync(tenantId, request.AccountId, cancellationToken);
        return Result.Success<AccountDetailDto?>(dto);
    }
}
