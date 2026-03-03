using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;

namespace Finance.Modules.Cash.Application.Transactions.UpdateTransactionCategory;

public sealed class UpdateTransactionCategoryHandler : ICommandHandler<UpdateTransactionCategoryCommand>
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICategoryExistenceValidator _categoryValidator;

    public UpdateTransactionCategoryHandler(
        ITransactionRepository transactionRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICategoryExistenceValidator categoryValidator)
    {
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _categoryValidator = categoryValidator;
    }

    public async Task<Result> Handle(UpdateTransactionCategoryCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Finance.Modules.Cash.Domain.Transactions.Transaction? transaction = await _transactionRepository.FindByIdAsync(tenantId, request.Id, cancellationToken);
        if (transaction is null)
        {
            return Result.Failure(Error.NotFound("Transaction.NotFound", "Transaction not found"));
        }

        if (request.CategoryId.HasValue && request.CategoryId.Value != Guid.Empty)
        {
            int expectedType = transaction.Amount > 0 ? 1 : 0; // Income : Expense
            if (!await _categoryValidator.ExistsForTypeAsync(tenantId, request.CategoryId.Value, expectedType, cancellationToken))
            {
                return Result.Failure(Error.Validation("Category.InvalidType", "Category must exist and match transaction type (Income for positive, Expense for negative amounts)."));
            }
        }

        try
        {
            transaction.SetCategory(request.CategoryId);
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(Error.Validation("Transaction.CannotReclassify", ex.Message));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
