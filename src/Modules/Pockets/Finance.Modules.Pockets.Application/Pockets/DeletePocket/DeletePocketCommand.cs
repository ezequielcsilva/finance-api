using Finance.Common.Application.Messaging;

namespace Finance.Modules.Pockets.Application.Pockets.DeletePocket;

public sealed record DeletePocketCommand(Guid Id) : ICommand;
