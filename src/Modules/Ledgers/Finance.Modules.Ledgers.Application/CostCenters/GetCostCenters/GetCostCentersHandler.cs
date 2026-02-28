using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Application.CostCenters.GetCostCenters;

public sealed class GetCostCentersHandler : IQueryHandler<GetCostCentersQuery, IReadOnlyList<CostCenterResponse>>
{
    private readonly ICostCenterRepository _repository;
    private readonly ICurrentTenant _currentTenant;

    public GetCostCentersHandler(ICostCenterRepository repository, ICurrentTenant currentTenant)
    {
        _repository = repository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<CostCenterResponse>>> Handle(
        GetCostCentersQuery request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();
        IReadOnlyList<Domain.CostCenters.CostCenter> items = await _repository.GetAllForTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<CostCenterResponse> response = items.Select(c => new CostCenterResponse(c.Id, c.Name, c.Code)).ToList();
        return Result.Success(response);
    }
}
