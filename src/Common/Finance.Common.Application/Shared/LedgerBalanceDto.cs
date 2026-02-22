namespace Finance.Common.Application.Shared;

/// <summary>
/// Ledger balance with type. LedgerType: 0 = PJ (business), 1 = PF (personal).
/// </summary>
public sealed record LedgerBalanceDto(Guid LedgerId, string LedgerName, decimal Balance, int LedgerType = 0);
