using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Taxonomy.Application.Tags;
using TagEntity = Finance.Modules.Taxonomy.Domain.Tags.Tag;

namespace Finance.Modules.Taxonomy.Application.Tags.GetTags;

public sealed class GetTagsHandler : IQueryHandler<GetTagsQuery, IReadOnlyList<TagResponse>>
{
    private readonly ITagRepository _tagRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetTagsHandler(ITagRepository tagRepository, ICurrentTenant currentTenant)
    {
        _tagRepository = tagRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<TagResponse>>> Handle(GetTagsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();
        IReadOnlyList<TagEntity> tags = await _tagRepository.GetAllForTenantAsync(tenantId, cancellationToken);
        var response = tags.Select(t => new TagResponse(t.Id, t.Name)).ToList();
        return Result.Success<IReadOnlyList<TagResponse>>(response);
    }
}
