using Finance.Common.Application.Messaging;

namespace Finance.Modules.Attachments.Application.Attachments.CreateAttachment;

public sealed record CreateAttachmentCommand(
    string OwnerType,
    Guid OwnerId,
    string FileName,
    string ContentType,
    long SizeBytes,
    Stream Content) : ICommand<Guid>;
