using Finance.Common.Application.Messaging;

namespace Finance.Modules.Imports.Application.Imports.UploadImport;

public sealed record UploadImportCommand(
    string FileName,
    Stream Content,
    Guid? AccountId,
    Guid? CardId,
    string SourceKey,
    Guid? MappingId) : ICommand<UploadImportResult>;
