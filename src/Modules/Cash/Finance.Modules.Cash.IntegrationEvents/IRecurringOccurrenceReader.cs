namespace Finance.Modules.Cash.IntegrationEvents;

/// <summary>
/// Contrato para leitura de ocorrências planejadas das regras de recorrência.
/// O consumidor deve filtrar occurrence >= NextOccurrenceUtc para evitar duplicação com transações já processadas.
/// </summary>
public interface IRecurringOccurrenceReader
{
    Task<IReadOnlyList<RecurringOccurrenceDto>> GetPlannedOccurrencesAsync(
        Guid tenantId,
        Guid? accountId,
        Guid? creditCardId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default);
}

public sealed record RecurringOccurrenceDto(
    Guid RuleId,
    Guid? AccountId,
    Guid? CreditCardId,
    decimal Amount,
    string Description,
    DateTime OccurrenceDate,
    DateTime NextOccurrenceUtc,
    Guid? CategoryId,
    string? Notes);
