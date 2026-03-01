using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Common.Domain;
using Finance.Modules.Attachments.Application.Abstractions.Data;
using Finance.Modules.Attachments.Domain;

namespace Finance.Modules.Attachments.Application.Attachments.CreateAttachment;

public sealed class CreateAttachmentHandler : ICommandHandler<CreateAttachmentCommand, Guid>
{
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IAttachmentStorage _storage;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ITransactionExistenceValidator _transactionValidator;
    private readonly IChargeExistenceValidator _chargeValidator;

    public CreateAttachmentHandler(
        IAttachmentRepository attachmentRepository,
        IAttachmentStorage storage,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ITransactionExistenceValidator transactionValidator,
        IChargeExistenceValidator chargeValidator)
    {
        _attachmentRepository = attachmentRepository;
        _storage = storage;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _transactionValidator = transactionValidator;
        _chargeValidator = chargeValidator;
    }

    public async Task<Result<Guid>> Handle(CreateAttachmentCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.OwnerType != Attachment.OwnerTypes.Transaction && request.OwnerType != Attachment.OwnerTypes.Charge)
        {
            return Result.Failure<Guid>(Error.Validation("Attachment.InvalidOwnerType", "OwnerType must be Transaction or Charge"));
        }

        bool ownerExists = request.OwnerType == Attachment.OwnerTypes.Transaction
            ? await _transactionValidator.ExistsAsync(tenantId, request.OwnerId, cancellationToken)            : await _chargeValidator.ExistsAsync(tenantId, request.OwnerId, cancellationToken);

        if (!ownerExists)
        {
            return Result.Failure<Guid>(Error.NotFound("Owner.NotFound", $"{request.OwnerType} not found"));
        }

        if (request.SizeBytes <= 0 || request.SizeBytes > 10 * 1024 * 1024) // 10MB max
        {
            return Result.Failure<Guid>(Error.Validation("Attachment.InvalidSize", "Size must be between 1 and 10MB"));
        }

        var attachmentId = Guid.NewGuid();
        string storageKey = await _storage.SaveAsync(
            tenantId,
            request.OwnerType,
            request.OwnerId,
            attachmentId,
            request.Content,
            request.FileName,
            request.ContentType,
            cancellationToken);

        var attachment = new Attachment(
            attachmentId,
            tenantId,
            request.OwnerType,
            request.OwnerId,
            request.FileName,
            request.ContentType,
            request.SizeBytes,
            Attachment.StorageProviders.Local,
            storageKey);

        await _attachmentRepository.AddAsync(attachment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(attachmentId);
    }
}
