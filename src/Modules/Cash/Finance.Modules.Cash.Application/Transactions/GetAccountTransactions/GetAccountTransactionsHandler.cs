using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Domain.Transactions;

namespace Finance.Modules.Cash.Application.Transactions.GetAccountTransactions;

public sealed class GetAccountTransactionsHandler : IQueryHandler<GetAccountTransactionsQuery, GetAccountTransactionsResponse>
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetAccountTransactionsHandler(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        ICurrentTenant currentTenant)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<GetAccountTransactionsResponse>> Handle(GetAccountTransactionsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Account? account = await _accountRepository.FindByIdAsync(tenantId, request.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure<GetAccountTransactionsResponse>(Error.NotFound("Account.NotFound", "Account not found"));
        }

        DateOnly from = request.From ?? DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(-1));
        DateOnly to = request.To ?? DateOnly.FromDateTime(DateTime.UtcNow);
        int page = Math.Max(1, request.Page);
        int pageSize = Math.Clamp(request.PageSize, 1, 100);

        (IReadOnlyList<Transaction> items, int totalCount) = await _transactionRepository.GetByAccountAndDateRangeAsync(
            tenantId, request.AccountId, from, to, page, pageSize, cancellationToken);

        IReadOnlyList<Guid> transactionIds = items.Select(t => t.Id).ToList();
        IReadOnlyDictionary<Guid, IReadOnlyList<Guid>> tagIdsByTransaction = await _transactionRepository
            .GetTagIdsByTransactionIdsAsync(transactionIds, cancellationToken);

        var transactionDtos = items
            .Select(t => new TransactionItemDto(
                t.Id,
                t.Amount,
                t.Description,
                t.OccurredAtUtc,
                t.CategoryId,
                t.TransferGroupId,
                t.TransferKind,
                t.Notes,
                tagIdsByTransaction.TryGetValue(t.Id, out IReadOnlyList<Guid>? ids) ? ids : []))
            .ToList();

        return Result.Success(new GetAccountTransactionsResponse(transactionDtos, totalCount, page, pageSize));
    }
}
