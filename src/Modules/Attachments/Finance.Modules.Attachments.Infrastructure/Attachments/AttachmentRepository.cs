using Finance.Modules.Attachments.Application.Attachments;
using Finance.Modules.Attachments.Domain;
using Finance.Modules.Attachments.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Attachments.Infrastructure.Attachments;

internal sealed class AttachmentRepository : IAttachmentRepository
{
    private readonly AttachmentsDbContext _dbContext;

    public AttachmentRepository(AttachmentsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Attachment attachment, CancellationToken cancellationToken = default)
    {
        await _dbContext.Attachments.AddAsync(attachment, cancellationToken);
    }

    public async Task<Attachment?> FindByIdAsync(Guid tenantId, Guid attachmentId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Attachments
            .FirstOrDefaultAsync(a => a.TenantId == tenantId && a.Id == attachmentId, cancellationToken)
;
    }

    public async Task<IReadOnlyList<Attachment>> ListByOwnerAsync(Guid tenantId, string ownerType, Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Attachments
            .Where(a => a.TenantId == tenantId && a.OwnerType == ownerType && a.OwnerId == ownerId)
            .OrderByDescending(a => a.CreatedAtUtc)
            .ToListAsync(cancellationToken)
;
    }

    public Task RemoveAsync(Attachment attachment, CancellationToken cancellationToken = default)
    {
        _dbContext.Attachments.Remove(attachment);
        return Task.CompletedTask;
    }
}
