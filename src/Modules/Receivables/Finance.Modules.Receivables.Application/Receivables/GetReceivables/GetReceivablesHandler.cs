using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;

namespace Finance.Modules.Receivables.Application.Receivables.GetReceivables;

public sealed class GetReceivablesHandler : IQueryHandler<GetReceivablesQuery, IReadOnlyList<ReceivableResponse>>
{
    private readonly IReceivableRepository _repository;
    private readonly ICurrentTenant _currentTenant;

    public GetReceivablesHandler(IReceivableRepository repository, ICurrentTenant currentTenant)
    {
        _repository = repository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<ReceivableResponse>>> Handle(GetReceivablesQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Domain.Receivables.Receivable> receivables = await _repository.GetWithCustomerAsync(
            tenantId, request.LedgerId, request.Status, request.DueFrom, request.DueTo, cancellationToken);

        var response = receivables
            .Select(r => new ReceivableResponse(
                r.Id, r.LedgerId, r.CustomerId, r.Customer.Name, r.Description, r.Amount,
                r.DueDate, r.IssuedAtUtc, r.Status, r.PaidAmount, r.ClosedAtUtc))
            .ToList();

        return Result.Success<IReadOnlyList<ReceivableResponse>>(response);
    }
}
