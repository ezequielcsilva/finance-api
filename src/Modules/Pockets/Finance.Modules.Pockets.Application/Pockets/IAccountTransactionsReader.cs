namespace Finance.Modules.Pockets.Application.Pockets;

/// <summary>Interface definida em Pockets, implementada por Cash.Infrastructure. Obtém transações de uma conta do módulo Cash.</summary>
public interface IAccountTransactionsReader
{
    Task<AccountTransactionsResult> GetByAccountAsync(
        Guid tenantId,
        Guid accountId,
        DateOnly? from,
        DateOnly? to,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}

public sealed record AccountTransactionsResult(
    IReadOnlyList<AccountTransactionItemDto> Items,
    int TotalCount,
    int Page,
    int PageSize);

public sealed record AccountTransactionItemDto(
    Guid Id,
    decimal Amount,
    string Description,
    DateTime OccurredAtUtc,
    Guid? CategoryId,
    Guid? TransferGroupId,
    string? TransferKind,
    string? Notes,
    IReadOnlyList<Guid> TagIds);
