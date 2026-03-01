using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Attachments.Application.Attachments;

namespace Finance.Modules.Attachments.Application.Attachments.DownloadAttachment;

public sealed class DownloadAttachmentHandler : IQueryHandler<DownloadAttachmentQuery, DownloadAttachmentResult?>
{
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IAttachmentStorage _storage;
    private readonly ICurrentTenant _currentTenant;

    public DownloadAttachmentHandler(IAttachmentRepository attachmentRepository, IAttachmentStorage storage, ICurrentTenant currentTenant)
    {
        _attachmentRepository = attachmentRepository;
        _storage = storage;
        _currentTenant = currentTenant;
    }

    public async Task<Result<DownloadAttachmentResult?>> Handle(DownloadAttachmentQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Domain.Attachment? attachment = await _attachmentRepository.FindByIdAsync(tenantId, request.AttachmentId, cancellationToken);
        if (attachment is null)
        {
            return Result.Success<DownloadAttachmentResult?>(null);
        }

        Stream? stream = await _storage.OpenReadAsync(attachment.StorageKey, cancellationToken);
        if (stream is null)
        {
            return Result.Success<DownloadAttachmentResult?>(null);
        }

        return Result.Success<DownloadAttachmentResult?>(new DownloadAttachmentResult(stream, attachment.FileName, attachment.ContentType));
    }
}
