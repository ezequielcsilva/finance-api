using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Attachments.Application.Abstractions.Data;
using Finance.Modules.Attachments.Application.Attachments;

namespace Finance.Modules.Attachments.Application.Attachments.DeleteAttachment;

public sealed class DeleteAttachmentHandler : ICommandHandler<DeleteAttachmentCommand>
{
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IAttachmentStorage _storage;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public DeleteAttachmentHandler(
        IAttachmentRepository attachmentRepository,
        IAttachmentStorage storage,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _attachmentRepository = attachmentRepository;
        _storage = storage;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(DeleteAttachmentCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Domain.Attachment? attachment = await _attachmentRepository.FindByIdAsync(tenantId, request.AttachmentId, cancellationToken);
        if (attachment is null)
        {
            return Result.Failure(Error.NotFound("Attachment.NotFound", "Attachment not found"));
        }

        await _storage.DeleteAsync(attachment.StorageKey, cancellationToken);
        await _attachmentRepository.RemoveAsync(attachment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
