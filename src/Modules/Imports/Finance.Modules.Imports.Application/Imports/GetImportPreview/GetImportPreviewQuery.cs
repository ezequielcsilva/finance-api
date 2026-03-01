using Finance.Common.Application.Messaging;

namespace Finance.Modules.Imports.Application.Imports.GetImportPreview;

public sealed record GetImportPreviewQuery(Guid JobId) : IQuery<ImportPreviewResult?>;
