using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Transactions.DeleteTransaction;

public sealed class DeleteTransactionHandler : ICommandHandler<DeleteTransactionCommand>
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;

    public DeleteTransactionHandler(
        ITransactionRepository transactionRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser)
    {
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Transaction? transaction = await _transactionRepository.FindByIdAsync(tenantId, request.TransactionId, cancellationToken).ConfigureAwait(false);
        if (transaction is null)
        {
            return Result.Failure(Error.NotFound("Transaction.NotFound", "Transaction not found"));
        }

        transaction.PrepareForDeletion(_currentUser.UserId);
        _transactionRepository.Remove(transaction);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success();
    }
}
