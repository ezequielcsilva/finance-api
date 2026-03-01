using Finance.Common.Application.Messaging;

namespace Finance.Modules.Imports.Application.Imports.ConfirmImport;

public sealed record ConfirmImportCommand(Guid JobId) : ICommand;
