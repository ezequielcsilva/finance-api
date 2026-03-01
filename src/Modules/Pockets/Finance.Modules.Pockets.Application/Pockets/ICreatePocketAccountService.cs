namespace Finance.Modules.Pockets.Application.Pockets;

/// <summary>Interface definida em Pockets, implementada por Cash.Infrastructure. Cria conta tipo Pocket em cash.accounts.</summary>
public interface ICreatePocketAccountService
{
    Task<Guid> CreateAsync(
        Guid tenantId,
        Guid ledgerId,
        Guid fundingAccountId,
        string name,
        CancellationToken cancellationToken = default);
}
