namespace Finance.Modules.Reporting.Application.Dashboard.GetDashboardByCategory;

public sealed record DashboardByCategoryResponse(
    DateTime CutoffAtUtc,
    IReadOnlyList<ByCategoryItemDto> Items);

public sealed record ByCategoryItemDto(Guid CategoryId, string? CategoryName, decimal Amount);
