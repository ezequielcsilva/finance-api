using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain.Reconciliation;

namespace Finance.Modules.Ledgers.Application.Reconciliation.GetReconciliationDiscrepancies;

public sealed class GetReconciliationDiscrepanciesHandler : IQueryHandler<GetReconciliationDiscrepanciesQuery, IReadOnlyList<ReconciliationDiscrepancyResponse>>
{
    private readonly IGetReconciliationDiscrepanciesRepository _repository;
    private readonly ICurrentTenant _currentTenant;

    public GetReconciliationDiscrepanciesHandler(
        IGetReconciliationDiscrepanciesRepository repository,
        ICurrentTenant currentTenant)
    {
        _repository = repository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<ReconciliationDiscrepancyResponse>>> Handle(
        GetReconciliationDiscrepanciesQuery request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<ReconciliationDiscrepancyDto> dtos = await _repository.GetAsync(
            tenantId,
            request.Status,
            request.AccountId,
            cancellationToken).ConfigureAwait(false);

        IReadOnlyList<ReconciliationDiscrepancyResponse> responses = dtos
            .Select(d =>
            {
                string[]? idStrings = System.Text.Json.JsonSerializer.Deserialize<string[]>(d.TransactionIdsJson);
                Guid[] ids = idStrings?
                    .Select(s => Guid.TryParse(s, out Guid g) ? g : Guid.Empty)
                    .Where(g => g != Guid.Empty)
                    .ToArray() ?? [];
                return new ReconciliationDiscrepancyResponse(
                    d.Id,
                    d.AccountId,
                    (ReconciliationDiscrepancyType)d.DiscrepancyType,
                    d.Amount,
                    d.OccurredDate,
                    d.Description,
                    d.DetectedAtUtc,
                    (ReconciliationDiscrepancyStatus)d.Status,
                    ids);
            })
            .ToList();

        return Result.Success(responses);
    }
}
