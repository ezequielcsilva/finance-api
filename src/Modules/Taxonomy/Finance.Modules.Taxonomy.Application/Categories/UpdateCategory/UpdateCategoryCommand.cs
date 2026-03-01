using Finance.Common.Application.Messaging;
using Finance.Modules.Taxonomy.Domain.Categories;

namespace Finance.Modules.Taxonomy.Application.Categories.UpdateCategory;

public sealed record UpdateCategoryCommand(
    Guid Id,
    string? Group,
    string? Name,
    CategoryType? Type,
    bool? IsArchived) : ICommand;
