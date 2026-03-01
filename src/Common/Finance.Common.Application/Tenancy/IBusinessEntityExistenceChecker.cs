namespace Finance.Common.Application.Tenancy;

/// <summary>
/// Verifica se uma BusinessEntity existe no tenant. Usado por Cash ao criar Ledger Business.
/// Implementado em Tenancy.Infrastructure.
/// </summary>
public interface IBusinessEntityExistenceChecker
{
    Task<bool> ExistsAsync(Guid tenantId, Guid businessEntityId, CancellationToken cancellationToken = default);
}
