using Finance.Common.Application.Messaging;

namespace Finance.Modules.Taxonomy.Application.Tags.GetTags;

public sealed record GetTagsQuery : IQuery<IReadOnlyList<TagResponse>>;

public sealed record TagResponse(Guid Id, string Name);
