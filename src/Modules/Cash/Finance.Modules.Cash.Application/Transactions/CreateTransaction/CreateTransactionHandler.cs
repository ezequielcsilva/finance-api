using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Domain.Transactions;

namespace Finance.Modules.Cash.Application.Transactions.CreateTransaction;

public sealed class CreateTransactionHandler : ICommandHandler<CreateTransactionCommand, Guid>
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ILedgerPeriodRepository _ledgerPeriodRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICategoryExistenceValidator _categoryValidator;

    public CreateTransactionHandler(
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository,
        ILedgerPeriodRepository ledgerPeriodRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICategoryExistenceValidator categoryValidator)
    {
        _transactionRepository = transactionRepository;
        _accountRepository = accountRepository;
        _ledgerPeriodRepository = ledgerPeriodRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _categoryValidator = categoryValidator;
    }

    public async Task<Result<Guid>> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Account? account = await _accountRepository.FindByIdAsync(tenantId, request.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "Account not found"));
        }

        bool periodClosed = await _ledgerPeriodRepository.IsPeriodClosedAsync(
            tenantId,
            account.LedgerId,
            request.OccurredAtUtc.Year,
            request.OccurredAtUtc.Month,
            cancellationToken);
        if (periodClosed)
        {
            return Result.Failure<Guid>(new Error(
                "LedgerPeriod.Closed",
                "Cannot add transactions to a closed period. Reopen the period to make changes.",
                ErrorType.Conflict));
        }

        if (request.CategoryId.HasValue && request.CategoryId.Value != Guid.Empty)
        {
            int expectedType = request.Amount > 0
                ? 1 // CategoryType.Income
                : 0; // CategoryType.Expense
            if (!await _categoryValidator.ExistsForTypeAsync(tenantId, request.CategoryId.Value, expectedType, cancellationToken))
            {
                return Result.Failure<Guid>(Error.Validation("Category.InvalidType", "Category must exist and match transaction type (Income for positive, Expense for negative amounts)."));
            }
        }

        string? notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        if (notes?.Length > 2000)
        {
            notes = notes[..2000];
        }

        var transaction = Transaction.Create(
            tenantId,
            request.AccountId,
            request.Amount,
            request.Description,
            request.OccurredAtUtc,
            request.CategoryId,
            notes);

        await _transactionRepository.AddAsync(transaction, cancellationToken);

        IReadOnlyList<Guid> tagIds = request.TagIds ?? [];
        if (tagIds.Count > 0)
        {
            await _transactionRepository.AddTagsAsync(transaction.Id, tagIds, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(transaction.Id);
    }
}
