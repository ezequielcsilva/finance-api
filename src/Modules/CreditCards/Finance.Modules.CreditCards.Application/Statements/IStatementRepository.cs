using Finance.Modules.CreditCards.Domain.Statements;

namespace Finance.Modules.CreditCards.Application.Statements;

public interface IStatementRepository
{
    Task AddAsync(Statement statement, CancellationToken cancellationToken = default);

    Task<Statement?> FindByCardAndYearMonthAsync(Guid tenantId, Guid cardId, int year, int month, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Statement>> ListByCardAsync(Guid tenantId, Guid cardId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soma (TotalCharges - TotalPayments) de todas as faturas do cartão. Representa o saldo utilizado.
    /// </summary>
    Task<decimal> GetUsedBalanceByCardAsync(Guid tenantId, Guid cardId, CancellationToken cancellationToken = default);
}
