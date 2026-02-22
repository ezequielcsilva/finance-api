namespace Finance.Modules.Receivables.Application.Receivables.GetReceivablesAging;

public interface IReceivablesAgingReader
{
    Task<ReceivablesAgingResponse> ReadAsync(
        Guid tenantId,
        Guid? ledgerId,
        DateOnly asOf,
        CancellationToken cancellationToken = default);
}
