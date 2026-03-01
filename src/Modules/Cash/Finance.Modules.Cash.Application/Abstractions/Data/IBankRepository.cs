using Finance.Modules.Cash.Domain.Banks;

namespace Finance.Modules.Cash.Application.Abstractions.Data;

public interface IBankRepository
{
    Task<bool> ExistsAsync(Guid bankId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Bank>> GetAllActiveAsync(CancellationToken cancellationToken = default);
}
