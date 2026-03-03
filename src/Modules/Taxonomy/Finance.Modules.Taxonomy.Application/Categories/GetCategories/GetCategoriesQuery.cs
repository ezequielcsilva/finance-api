using Finance.Common.Application.Messaging;
using Finance.Modules.Taxonomy.Domain.Categories;

namespace Finance.Modules.Taxonomy.Application.Categories.GetCategories;

public sealed record GetCategoriesQuery(CategoryType Type, bool IncludeArchived = false) : IQuery<IReadOnlyList<CategoryResponse>>;

public sealed record CategoryResponse(
    Guid Id,
    string Group,
    string Name,
    CategoryType Type,
    string DisplayGroup,
    string DisplayName,
    bool IsSystem,
    bool IsArchived);
