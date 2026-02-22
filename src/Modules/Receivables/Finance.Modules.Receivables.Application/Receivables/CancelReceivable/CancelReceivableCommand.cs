using Finance.Common.Application.Messaging;

namespace Finance.Modules.Receivables.Application.Receivables.CancelReceivable;

public sealed record CancelReceivableCommand(Guid ReceivableId) : ICommand;
