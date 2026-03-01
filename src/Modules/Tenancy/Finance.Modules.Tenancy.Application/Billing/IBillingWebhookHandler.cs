using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Application.Billing;

/// <summary>
/// Handler de webhooks do provedor de billing. Cada provedor (Stripe, Mercado Pago, etc.) implementa esta interface.
/// O endpoint de webhook roteia por ProviderKey para o handler correto.
/// Responsável por: verificar assinatura, parsear payload, atualizar subscription (idempotente).
/// </summary>
public interface IBillingWebhookHandler
{
    /// <summary>
    /// Chave do provedor para roteamento. Ex: "stripe", "mercadopago".
    /// </summary>
    string ProviderKey { get; }

    /// <summary>
    /// Processa o webhook. Deve verificar assinatura antes de processar.
    /// Retorna Failure se assinatura inválida ou payload malformado.
    /// </summary>
    Task<Result> HandleAsync(
        Stream rawBody,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken cancellationToken = default);
}
