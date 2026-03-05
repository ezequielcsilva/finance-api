namespace Finance.Modules.CreditCards.IntegrationEvents;

/// <summary>
/// Contrato para leitura de saldo de faturas por data de vencimento.
/// Usado por módulos consumidores (ex.: Reporting) para timeline de faturas planejadas.
/// </summary>
public interface ICardStatementBalanceReader
{
    Task<IReadOnlyList<CardStatementBalanceDto>> GetByDueDateRangeAsync(
        Guid tenantId,
        Guid? creditCardId,
        DateOnly from,
        DateOnly to,
        Guid? ledgerId = null,
        CancellationToken cancellationToken = default);
}

public sealed record CardStatementBalanceDto(
    Guid CardId,
    string CardName,
    DateOnly DueDate,
    decimal Balance);
