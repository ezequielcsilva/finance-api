namespace Finance.Modules.Imports.IntegrationEvents;

public sealed record ImportItemDto(
    DateTime Date,
    decimal Amount,
    string Description,
    Guid? CategoryId,
    string? IdempotencyKey);
