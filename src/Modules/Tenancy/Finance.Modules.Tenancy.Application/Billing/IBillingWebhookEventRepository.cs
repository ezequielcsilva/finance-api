namespace Finance.Modules.Tenancy.Application.Billing;

/// <summary>
/// Repositório para idempotência de webhooks. Evita processar o mesmo evento duas vezes.
/// </summary>
public interface IBillingWebhookEventRepository
{
    /// <summary>
    /// Tenta marcar evento como processado. Retorna true se foi processado, false se já existia (idempotente).
    /// </summary>
    Task<bool> TryMarkProcessedAsync(string providerKey, string externalEventId, CancellationToken cancellationToken = default);
}
