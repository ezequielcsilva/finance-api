using Finance.Modules.Cash.Domain.Recurring;

namespace Finance.Modules.Cash.Application.RecurringRules;

/// <summary>
/// Processa uma regra de recorrência vencida. Implementado por Cash (conta) e CreditCards (cartão).
/// </summary>
public interface IRecurringRuleProcessor
{
    bool CanProcess(RecurringRule rule);

    /// <summary>
    /// Cria a transação/charge e persiste. Usa o mesmo escopo do Job (IServiceProvider).
    /// </summary>
    Task ProcessAsync(RecurringRule rule, IServiceProvider scope, CancellationToken cancellationToken = default);
}
