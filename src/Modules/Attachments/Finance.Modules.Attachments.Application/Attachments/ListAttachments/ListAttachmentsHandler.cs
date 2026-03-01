using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Attachments.Domain;

namespace Finance.Modules.Attachments.Application.Attachments.ListAttachments;

public sealed class ListAttachmentsHandler : IQueryHandler<ListAttachmentsQuery, IReadOnlyList<AttachmentDto>>
{
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly ICurrentTenant _currentTenant;

    public ListAttachmentsHandler(IAttachmentRepository attachmentRepository, ICurrentTenant currentTenant)
    {
        _attachmentRepository = attachmentRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<AttachmentDto>>> Handle(ListAttachmentsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Attachment> attachments = await _attachmentRepository.ListByOwnerAsync(tenantId, request.OwnerType, request.OwnerId, cancellationToken);

        var dtos = attachments
            .Select(a => new AttachmentDto(a.Id, a.FileName, a.ContentType, a.SizeBytes, a.CreatedAtUtc))
            .ToList();

        return Result.Success<IReadOnlyList<AttachmentDto>>(dtos);
    }
}
