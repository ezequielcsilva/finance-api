namespace Finance.Modules.Cash.IntegrationEvents;

/// <summary>
/// Contrato para leitura de transações por tenant e range.
/// Usado por módulos consumidores (ex.: Reporting) sem dependência em Cash.Application.
/// </summary>
public interface ITransactionReader
{
    Task<(IReadOnlyList<TransactionDto> Items, int TotalCount)> GetByTenantAndDateRangeAsync(
        Guid tenantId,
        Guid? accountId,
        DateOnly from,
        DateOnly to,
        int take,
        CancellationToken cancellationToken = default);
}

public sealed record TransactionDto(
    Guid Id,
    decimal Amount,
    string Description,
    DateTime OccurredAtUtc,
    Guid? CategoryId,
    Guid AccountId,
    string? Notes,
    IReadOnlyList<Guid> TagIds,
    Guid? TransferGroupId,
    string? TransferKind);
