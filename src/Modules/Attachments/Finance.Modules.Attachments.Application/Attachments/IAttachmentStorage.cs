namespace Finance.Modules.Attachments.Application.Attachments;

public interface IAttachmentStorage
{
    Task<string> SaveAsync(Guid tenantId, string ownerType, Guid ownerId, Guid attachmentId, Stream content, string fileName, string contentType, CancellationToken cancellationToken = default);

    Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default);

    Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default);
}
