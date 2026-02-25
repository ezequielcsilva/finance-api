using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Banks;

public interface IBankRepository
{
    Task<bool> ExistsAsync(Guid bankId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Bank>> GetAllActiveAsync(CancellationToken cancellationToken = default);
}
