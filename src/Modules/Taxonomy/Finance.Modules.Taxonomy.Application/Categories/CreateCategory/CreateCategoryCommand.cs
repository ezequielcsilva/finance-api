using Finance.Common.Application.Messaging;
using Finance.Modules.Taxonomy.Domain.Categories;

namespace Finance.Modules.Taxonomy.Application.Categories.CreateCategory;

public sealed record CreateCategoryCommand(string Group, string Name, CategoryType Type = CategoryType.Expense) : ICommand<Guid>;
