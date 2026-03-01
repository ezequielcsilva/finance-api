using Finance.Modules.CreditCards.Domain.Charges;

namespace Finance.Modules.CreditCards.Application.Charges;

public interface IChargeRepository
{
    Task<bool> ExistsAsync(Guid tenantId, Guid chargeId, CancellationToken cancellationToken = default);

    Task AddAsync(Charge charge, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Charge>> ListByStatementIdAsync(Guid tenantId, Guid statementId, CancellationToken cancellationToken = default);
}
