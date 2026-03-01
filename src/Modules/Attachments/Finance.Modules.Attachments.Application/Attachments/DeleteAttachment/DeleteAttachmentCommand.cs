using Finance.Common.Application.Messaging;

namespace Finance.Modules.Attachments.Application.Attachments.DeleteAttachment;

public sealed record DeleteAttachmentCommand(Guid AttachmentId) : ICommand;
