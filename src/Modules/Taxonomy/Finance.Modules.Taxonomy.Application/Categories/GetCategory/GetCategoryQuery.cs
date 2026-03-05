using Finance.Common.Application.Messaging;
using Finance.Modules.Taxonomy.Application.Categories.GetCategories;

namespace Finance.Modules.Taxonomy.Application.Categories.GetCategory;

public sealed record GetCategoryQuery(Guid CategoryId) : IQuery<CategoryResponse?>;
