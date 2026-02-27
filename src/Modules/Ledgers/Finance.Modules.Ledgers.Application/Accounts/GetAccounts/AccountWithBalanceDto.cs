using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Accounts.GetAccounts;

/// <summary>
/// Conta com saldo atual (efetivado) e saldo projetado.
/// Balance = saldo atual (somente transações efetivadas).
/// BalanceProjected = saldo atual + impacto de planejados futuros nos próximos 30 dias. Null para cartões de crédito.
/// Para cartão de crédito: CreditLimit (limite total), CommittedLimit (fatura atual + todas as parcelas futuras),
/// AvailableLimit (limite disponível). Só libera limite ao pagar parcela ou fatura.
/// </summary>
public sealed record AccountWithBalanceDto(
    Guid Id,
    Guid LedgerId,
    string Name,
    string AccountNumber,
    Guid? BankId,
    string? Bank,
    string? Agency,
    AccountType AccountType,
    decimal Balance,
    decimal? BalanceProjected,
    int? ClosingDay,
    int? DueDay,
    decimal? CreditLimit,
    /// <summary>Cartão: limite já comprometido (fatura atual + todas as parcelas pendentes). Valor positivo.</summary>
    decimal? CommittedLimit,
    /// <summary>Cartão: limite disponível para uso (CreditLimit - CommittedLimit).</summary>
    decimal? AvailableLimit);
