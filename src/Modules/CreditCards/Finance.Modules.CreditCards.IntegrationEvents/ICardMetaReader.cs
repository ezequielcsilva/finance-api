namespace Finance.Modules.CreditCards.IntegrationEvents;

/// <summary>
/// Contrato para leitura de metadados de cartões (fechamento, vencimento).
/// Usado por módulos consumidores (ex.: Reporting) para projeção de faturas.
/// </summary>
public interface ICardMetaReader
{
    Task<IReadOnlyList<CardMetaDto>> GetByTenantAsync(
        Guid tenantId,
        Guid? creditCardId,
        CancellationToken cancellationToken = default);
}

public sealed record CardMetaDto(
    Guid CardId,
    string Name,
    int ClosingDay,
    int DueDay);
