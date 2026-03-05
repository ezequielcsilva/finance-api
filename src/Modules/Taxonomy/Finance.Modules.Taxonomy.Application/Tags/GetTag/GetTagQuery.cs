using Finance.Common.Application.Messaging;
using Finance.Modules.Taxonomy.Application.Tags.GetTags;

namespace Finance.Modules.Taxonomy.Application.Tags.GetTag;

public sealed record GetTagQuery(Guid TagId) : IQuery<TagResponse?>;
