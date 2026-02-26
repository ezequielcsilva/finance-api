namespace Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;

/// <summary>
/// Informações da transação efetivada para comparação planejado x efetivado.
/// </summary>
public sealed record LinkedTransactionInfo(decimal Amount, DateOnly OccurredAt);
