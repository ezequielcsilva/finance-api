namespace Finance.Common.Application.Cash;

/// <summary>
/// Serviço para criar Ledger Business no módulo Cash. Usado por Tenancy quando cria BusinessEntity.
/// Evita referência direta Cash↔Tenancy. Implementação em Cash.Infrastructure.
/// </summary>
public interface ICashLedgerProvisioningService
{
    /// <summary>Cria Ledger Business para a BusinessEntity. 1 BusinessEntity ativa = 1 Ledger Business.</summary>
    /// <returns>Id do ledger criado ou existente.</returns>
    Task<Guid> EnsureBusinessLedgerForEntityAsync(Guid tenantId, Guid businessEntityId, string businessEntityName, CancellationToken cancellationToken = default);
}
