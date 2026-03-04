namespace Finance.Modules.CreditCards.IntegrationEvents;

/// <summary>
/// Contrato para leitura de charges por intervalo de data de ocorrência.
/// Usado por módulos consumidores (ex.: Reporting) para timeline de compras no cartão.
/// </summary>
public interface ICreditCardChargeReader
{
    Task<IReadOnlyList<CreditCardChargeDto>> GetByOccurredAtRangeAsync(
        Guid tenantId,
        Guid creditCardId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default);
}

public sealed record CreditCardChargeDto(
    Guid Id,
    DateTime OccurredAtUtc,
    decimal Amount,
    string? Description,
    Guid? CategoryId,
    string? Notes,
    Guid? InstallmentGroupId,
    int? InstallmentIndex,
    int? InstallmentCount);
