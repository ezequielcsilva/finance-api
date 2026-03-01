namespace Finance.Modules.Attachments.Application.Attachments.ListAttachments;

public sealed record AttachmentDto(
    Guid Id,
    string FileName,
    string ContentType,
    long SizeBytes,
    DateTime CreatedAtUtc);
