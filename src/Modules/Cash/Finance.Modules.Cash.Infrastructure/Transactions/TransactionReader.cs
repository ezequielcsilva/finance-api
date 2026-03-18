using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.IntegrationEvents;
using Finance.Modules.Cash.Domain.Transactions;

namespace Finance.Modules.Cash.Infrastructure.Transactions;

internal sealed class TransactionReader(
    ITransactionRepository transactionRepository) : ITransactionReader
{
    public async Task<(IReadOnlyList<TransactionDto> Items, int TotalCount)> GetByTenantAndDateRangeAsync(
        Guid tenantId,
        Guid? accountId,
        DateOnly from,
        DateOnly to,
        int take,
        CancellationToken cancellationToken = default)
    {
        (IReadOnlyList<Transaction> items, int totalCount) = await transactionRepository
            .GetByTenantAndDateRangeAsync(tenantId, accountId, from, to, take, cancellationToken);

        if (items.Count == 0)
        {
            return ([], totalCount);
        }

        var ids = items.Select(t => t.Id).ToList();
        IReadOnlyDictionary<Guid, IReadOnlyList<Guid>> tagIdsByTransaction = await transactionRepository
            .GetTagIdsByTransactionIdsAsync(ids, cancellationToken);

        var dtos = items
            .Select(t => new TransactionDto(
                t.Id,
                t.Amount,
                t.Description,
                t.OccurredAtUtc,
                t.CategoryId,
                t.AccountId,
                t.Notes,
                tagIdsByTransaction.TryGetValue(t.Id, out IReadOnlyList<Guid>? tagIds) ? tagIds : [],
                t.TransferGroupId,
                t.TransferKind))
            .ToList();

        return (dtos, totalCount);
    }
}
