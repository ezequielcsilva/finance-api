using Finance.Common.Application.Validation;
using Finance.Modules.Cash.Application.Abstractions.Data;

namespace Finance.Modules.Cash.Infrastructure.Validation;

internal sealed class TransactionExistenceValidator : ITransactionExistenceValidator
{
    private readonly ITransactionRepository _transactionRepository;

    public TransactionExistenceValidator(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<bool> ExistsAsync(Guid tenantId, Guid transactionId, CancellationToken cancellationToken = default)
    {
        return await _transactionRepository.ExistsAsync(tenantId, transactionId, cancellationToken);
    }
}
