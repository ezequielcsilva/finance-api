using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Transactions;

namespace Finance.Modules.Cash.Application.Transactions.GetTransaction;

internal sealed class GetTransactionHandler(
    ITransactionRepository transactionRepository,
    ICurrentTenant currentTenant,
    ICurrentLedger currentLedger) : IQueryHandler<GetTransactionQuery, TransactionDetailDto?>
{
    public async Task<Result<TransactionDetailDto?>> Handle(GetTransactionQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        Guid ledgerId = currentLedger.GetRequiredLedgerId();
        Transaction? transaction = await transactionRepository.FindByIdAndLedgerAsync(tenantId, ledgerId, request.TransactionId, cancellationToken);

        if (transaction is null)
        {
            return Result.Success<TransactionDetailDto?>(null);
        }

        IReadOnlyDictionary<Guid, IReadOnlyList<Guid>> tagIdsByTransaction = await transactionRepository
            .GetTagIdsByTransactionIdsAsync([transaction.Id], cancellationToken);
        IReadOnlyList<Guid> tagIds = tagIdsByTransaction.TryGetValue(transaction.Id, out IReadOnlyList<Guid>? ids) ? ids : [];

        TransactionDetailDto dto = new(
            transaction.Id,
            transaction.AccountId,
            transaction.Amount,
            transaction.Description,
            transaction.OccurredAtUtc,
            transaction.CategoryId,
            transaction.TransferGroupId,
            transaction.TransferKind,
            transaction.Notes,
            tagIds);
        return Result.Success<TransactionDetailDto?>(dto);
    }
}
