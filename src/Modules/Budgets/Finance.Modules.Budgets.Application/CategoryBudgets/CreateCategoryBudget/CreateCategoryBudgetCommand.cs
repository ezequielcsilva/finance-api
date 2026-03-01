using Finance.Common.Application.Messaging;

namespace Finance.Modules.Budgets.Application.CategoryBudgets.CreateCategoryBudget;

public sealed record CreateCategoryBudgetCommand(
    Guid? LedgerId,
    Guid CategoryId,
    int Year,
    int Month,
    decimal Amount,
    string CurrencyCode,
    string? Notes,
    ReplicateRequest? Replicate) : ICommand<Guid>;

public sealed record ReplicateRequest(
    string Type,  // "None" | "Monthly" | "Yearly"
    int? Count);
