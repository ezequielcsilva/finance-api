using Finance.Modules.Attachments.Domain;

namespace Finance.Modules.Attachments.Application.Attachments;

public interface IAttachmentRepository
{
    Task AddAsync(Attachment attachment, CancellationToken cancellationToken = default);

    Task<Attachment?> FindByIdAsync(Guid tenantId, Guid attachmentId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Attachment>> ListByOwnerAsync(Guid tenantId, string ownerType, Guid ownerId, CancellationToken cancellationToken = default);

    Task RemoveAsync(Attachment attachment, CancellationToken cancellationToken = default);
}
