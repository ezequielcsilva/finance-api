using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;

namespace Finance.Modules.Cash.Application.Transactions.UpdateTransactionCategory;

public sealed class UpdateTransactionCategoryHandler : ICommandHandler<UpdateTransactionCategoryCommand>
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public UpdateTransactionCategoryHandler(
        ITransactionRepository transactionRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(UpdateTransactionCategoryCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Finance.Modules.Cash.Domain.Transactions.Transaction? transaction = await _transactionRepository.FindByIdAsync(tenantId, request.Id, cancellationToken);
        if (transaction is null)
        {
            return Result.Failure(Error.NotFound("Transaction.NotFound", "Transaction not found"));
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
