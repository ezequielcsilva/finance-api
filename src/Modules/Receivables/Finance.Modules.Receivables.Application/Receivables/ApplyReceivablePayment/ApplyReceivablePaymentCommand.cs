using Finance.Common.Application.Messaging;

namespace Finance.Modules.Receivables.Application.Receivables.ApplyReceivablePayment;

public sealed record ApplyReceivablePaymentCommand(
    Guid ReceivableId,
    decimal Amount,
    DateTime OccurredAtUtc,
    Guid DepositAccountId,
    bool CreateLedgerTransaction = true) : ICommand<Guid>;
