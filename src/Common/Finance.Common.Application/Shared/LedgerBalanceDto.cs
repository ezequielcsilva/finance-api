namespace Finance.Common.Application.Shared;

public sealed record LedgerBalanceDto(Guid LedgerId, string LedgerName, decimal Balance);
