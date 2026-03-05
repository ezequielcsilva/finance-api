using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Taxonomy.Application.Tags;
using Finance.Modules.Taxonomy.Application.Tags.GetTags;
using Finance.Modules.Taxonomy.Domain.Tags;

namespace Finance.Modules.Taxonomy.Application.Tags.GetTag;

internal sealed class GetTagHandler(
    ITagRepository tagRepository,
    ICurrentTenant currentTenant) : IQueryHandler<GetTagQuery, TagResponse?>
{
    public async Task<Result<TagResponse?>> Handle(GetTagQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        Tag? tag = await tagRepository.FindByIdAsync(tenantId, request.TagId, cancellationToken);

        if (tag is null)
        {
            return Result.Success<TagResponse?>(null);
        }

        TagResponse dto = new(tag.Id, tag.Name);
        return Result.Success<TagResponse?>(dto);
    }
}
