using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Accounts.GetAccounts;

/// <summary>
/// Conta com saldo atual (efetivado) e saldo projetado.
/// Balance = saldo atual (somente transações efetivadas).
/// BalanceProjected = saldo atual + impacto de planejados futuros no horizonte configurado.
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
    decimal BalanceProjected,
    int? ClosingDay,
    int? DueDay,
    decimal? CreditLimit);
