using Finance.Common.Application.Messaging;

namespace Finance.Modules.Attachments.Application.Attachments.ListAttachments;

public sealed record ListAttachmentsQuery(string OwnerType, Guid OwnerId) : IQuery<IReadOnlyList<AttachmentDto>>;
