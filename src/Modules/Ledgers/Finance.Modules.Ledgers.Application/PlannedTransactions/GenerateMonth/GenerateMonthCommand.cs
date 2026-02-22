using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateMonth;

public sealed record GenerateMonthCommand(int Year, int Month) : ICommand<GenerateMonthResponse>;
