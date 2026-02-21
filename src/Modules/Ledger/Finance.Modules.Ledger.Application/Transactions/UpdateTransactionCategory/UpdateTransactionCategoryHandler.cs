using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.Categories;
using Finance.Modules.Ledger.Application.Transactions.CreateTransaction;

namespace Finance.Modules.Ledger.Application.Transactions.UpdateTransactionCategory;

public interface IUpdateTransactionCategoryHandler
{
    Task<Result> Handle(UpdateTransactionCategoryCommand command, CancellationToken cancellationToken = default);
}

public sealed record UpdateTransactionCategoryCommand(Guid TransactionId, Guid? CategoryId) : ICommand;

public sealed class UpdateTransactionCategoryHandler : IUpdateTransactionCategoryHandler
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public UpdateTransactionCategoryHandler(
        ITransactionRepository transactionRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _transactionRepository = transactionRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(UpdateTransactionCategoryCommand command, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentTenant.GetRequiredTenantId();

        var transaction = await _transactionRepository.FindByIdAsync(tenantId, command.TransactionId, cancellationToken);
        if (transaction is null)
        {
            return Result.Failure(new Error("Transaction.NotFound", "Transaction not found", ErrorType.NotFound));
        }

        if (command.CategoryId.HasValue)
        {
            var category = await _categoryRepository.FindByIdAsync(tenantId, command.CategoryId.Value, cancellationToken);
            if (category is null)
            {
                return Result.Failure(new Error("Category.NotFound", "Category not found", ErrorType.NotFound));
            }
            if (category.IsArchived)
            {
                return Result.Failure(new Error("Category.Archived", "Cannot assign an archived category to a transaction", ErrorType.Validation));
            }
        }

        try
        {
            transaction.SetCategory(command.CategoryId);
        }
        catch (InvalidOperationException)
        {
            return Result.Failure(new Error("Transaction.TransferNotReclassifiable", "Cannot reclassify a transfer transaction", ErrorType.Conflict));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
