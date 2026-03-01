using Finance.Common.Application.Validation;
using Finance.Modules.Cash.Application.Abstractions.Data;

namespace Finance.Modules.Cash.Infrastructure.Validation;

internal sealed class BankExistenceValidator : IBankExistenceValidator
{
    private readonly IBankRepository _bankRepository;

    public BankExistenceValidator(IBankRepository bankRepository)
    {
        _bankRepository = bankRepository;
    }

    public async Task<bool> ExistsAsync(Guid bankId, CancellationToken cancellationToken = default)
    {
        return await _bankRepository.ExistsAsync(bankId, cancellationToken);
    }
}
