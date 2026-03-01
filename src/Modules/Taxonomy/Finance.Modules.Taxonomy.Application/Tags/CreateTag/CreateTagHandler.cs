using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Taxonomy.Application.Abstractions.Data;
using Finance.Modules.Taxonomy.Application.Tags;
using Finance.Modules.Taxonomy.Domain.Tags;

namespace Finance.Modules.Taxonomy.Application.Tags.CreateTag;

public sealed class CreateTagHandler : ICommandHandler<CreateTagCommand, Guid>
{
    private readonly ITagRepository _tagRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateTagHandler(ITagRepository tagRepository, IUnitOfWork unitOfWork, ICurrentTenant currentTenant)
    {
        _tagRepository = tagRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateTagCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Tag? existing = await _tagRepository.FindByNameAsync(tenantId, request.Name.Trim(), cancellationToken);
        if (existing is not null)
        {
            return Result.Failure<Guid>(new Error("Tag.Duplicate", "A tag with this name already exists", ErrorType.Conflict));
        }

        var tag = Tag.Create(tenantId, request.Name.Trim());
        await _tagRepository.AddAsync(tag, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(tag.Id);
    }
}
