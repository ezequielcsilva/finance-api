namespace Finance.Modules.Pockets.Application.Pockets;

/// <summary>Interface definida em Pockets, implementada por Cash.Infrastructure. Obtém saldo de conta do módulo Cash.</summary>
public interface IAccountBalanceReader
{
    Task<decimal> GetBalanceAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default);
}
