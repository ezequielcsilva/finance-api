using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;

namespace Finance.Modules.Receivables.Application.Receivables.GetReceivablesAging;

public sealed class GetReceivablesAgingHandler : IQueryHandler<GetReceivablesAgingQuery, ReceivablesAgingResponse>
{
    private readonly IReceivablesAgingReader _reader;
    private readonly ICurrentTenant _currentTenant;

    public GetReceivablesAgingHandler(IReceivablesAgingReader reader, ICurrentTenant currentTenant)
    {
        _reader = reader;
        _currentTenant = currentTenant;
    }

    public async Task<Result<ReceivablesAgingResponse>> Handle(GetReceivablesAgingQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();
        DateOnly asOf = request.AsOf ?? DateOnly.FromDateTime(DateTime.UtcNow);

        ReceivablesAgingResponse response = await _reader.ReadAsync(tenantId, request.LedgerId, asOf, cancellationToken);

        return Result.Success(response);
    }
}
