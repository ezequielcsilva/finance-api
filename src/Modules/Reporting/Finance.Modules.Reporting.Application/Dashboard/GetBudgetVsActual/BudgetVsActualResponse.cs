namespace Finance.Modules.Reporting.Application.Dashboard.GetBudgetVsActual;

public sealed record BudgetVsActualResponse(
    int Year,
    int Month,
    DateTime CutoffAtUtc,
    IReadOnlyList<BudgetVsActualItemDto> Items);

/// <summary>
/// Meta vs gasto real por categoria.
/// ActualAmount é o gasto (sempre positivo para despesas).
/// </summary>
public sealed record BudgetVsActualItemDto(
    Guid BudgetId,
    Guid CategoryId,
    string? CategoryName,
    decimal BudgetAmount,
    decimal ActualAmount,
    string CurrencyCode);
