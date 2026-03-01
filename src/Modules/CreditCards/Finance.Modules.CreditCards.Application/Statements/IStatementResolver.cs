using Finance.Modules.CreditCards.Domain.Cards;
using Finance.Modules.CreditCards.Domain.Statements;

namespace Finance.Modules.CreditCards.Application.Statements;

/// <summary>
/// Resolves the statement for a charge based on card closing_day and occurredAtUtc.
/// Period: if day(occurredAtUtc) &lt;= closing_day then (year, month) of occurredAtUtc; else next month.
/// </summary>
public interface IStatementResolver
{
    Task<Statement> GetOrCreateForCardAndOccurredAtAsync(Card card, DateTime occurredAtUtc, CancellationToken cancellationToken = default);
}
