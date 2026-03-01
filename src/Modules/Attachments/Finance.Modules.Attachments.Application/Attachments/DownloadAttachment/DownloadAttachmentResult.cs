namespace Finance.Modules.Attachments.Application.Attachments.DownloadAttachment;

public sealed record DownloadAttachmentResult(Stream Stream, string FileName, string ContentType);
