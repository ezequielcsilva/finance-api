namespace Finance.Modules.Cash.Infrastructure.Inbox;

/// <summary>
/// Processa mensagens pendentes do inbox do Cash.
/// Usado por ProcessInboxJob (Quartz) e por testes de integração para validar deposit/withdraw end-to-end.
/// </summary>
public interface ICashInboxProcessor
{
    /// <summary>
    /// Processa um lote de mensagens pendentes.
    /// </summary>
    /// <returns>Quantidade de mensagens processadas.</returns>
    Task<int> ProcessPendingBatchAsync(CancellationToken cancellationToken = default);
}
