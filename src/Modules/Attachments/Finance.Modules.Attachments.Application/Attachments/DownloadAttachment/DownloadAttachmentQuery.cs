using Finance.Common.Application.Messaging;

namespace Finance.Modules.Attachments.Application.Attachments.DownloadAttachment;

public sealed record DownloadAttachmentQuery(Guid AttachmentId) : IQuery<DownloadAttachmentResult?>;
