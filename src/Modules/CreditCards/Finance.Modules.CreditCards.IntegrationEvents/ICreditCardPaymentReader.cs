namespace Finance.Modules.CreditCards.IntegrationEvents;

/// <summary>
/// Contrato para leitura de pagamentos de fatura por cartão e intervalo de data.
/// Usado por módulos consumidores (ex.: Reporting) para timeline do cartão.
/// </summary>
public interface ICreditCardPaymentReader
{
    Task<IReadOnlyList<CreditCardPaymentDto>> GetByCardAndOccurredAtRangeAsync(
        Guid tenantId,
        Guid creditCardId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default);
}

public sealed record CreditCardPaymentDto(
    Guid Id,
    DateTime OccurredAtUtc,
    decimal Amount,
    string? Description,
    Guid StatementId);
