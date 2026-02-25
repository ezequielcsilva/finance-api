using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Accounts.UpdateAccount;

public sealed record UpdateAccountCommand(
    Guid AccountId,
    string? Name = null,
    string? AccountNumber = null,
    Guid? BankId = null,
    bool ClearBank = false,
    string? Agency = null,
    int? ClosingDay = null,
    int? DueDay = null,
    Guid? PaymentAccountId = null,
    decimal? CreditLimit = null) : ICommand;
