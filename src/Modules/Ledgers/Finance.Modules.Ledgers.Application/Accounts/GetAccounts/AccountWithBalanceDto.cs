using Finance.Modules.Ledgers.Domain.Accounts;

namespace Finance.Modules.Ledgers.Application.Accounts.GetAccounts;

/// <summary>
/// Conta com saldo atual (efetivado) e saldo projetado.
/// Balance = saldo atual (somente transações efetivadas). Para conta corrente: saldo disponível. Para cartão: saldo contábil (compras - pagamentos).
/// BalanceProjected = saldo atual + impacto de planejados futuros nos próximos 30 dias. Null para cartões de crédito.
/// Para cartão de crédito:
///   - CurrentBill: valor da próxima fatura (compras do ciclo + parcelas do ciclo). Valor positivo. Null para conta corrente.
///   - CurrentBillDueDate: data de vencimento da próxima fatura. Null para conta corrente.
///   - CreditLimit: limite total.
///   - CommittedLimit: limite comprometido (CurrentBill + parcelas de ciclos futuros). Valor positivo.
///   - AvailableLimit: limite disponível (CreditLimit - CommittedLimit).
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
    /// <summary>Cartão: valor da próxima fatura (compras do ciclo + parcelas do ciclo). Exibir como "Fatura atual". Valor positivo.</summary>
    decimal? CurrentBill,
    /// <summary>Cartão: data de vencimento da próxima fatura. Exibir em destaque.</summary>
    DateOnly? CurrentBillDueDate,
    /// <summary>Cartão: limite já comprometido (CurrentBill + parcelas de ciclos futuros). Valor positivo.</summary>
    decimal? CommittedLimit,
    /// <summary>Cartão: limite disponível para uso (CreditLimit - CommittedLimit).</summary>
    decimal? AvailableLimit);
