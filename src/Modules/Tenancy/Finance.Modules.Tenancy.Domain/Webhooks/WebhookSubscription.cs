using System.Diagnostics.CodeAnalysis;
using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Domain.Webhooks;

/// <summary>
/// Inscrição de um endpoint para receber eventos via webhook.
/// Disponível apenas no plano Business.
/// </summary>
public sealed class WebhookSubscription : Entity, ITenantEntity
{
    private WebhookSubscription()
    {
    }

    private WebhookSubscription(Guid id, Guid tenantId, string url, string secret, string[] events, DateTime createdAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        Url = url;
        Secret = secret;
        Events = events;
        IsActive = true;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public string Url { get; private set; } = string.Empty;

    /// <summary>
    /// Segredo compartilhado para assinatura HMAC-SHA256.
    /// O valor é enviado no header X-Webhook-Signature como sha256=&lt;hex&gt;.
    /// </summary>
    public string Secret { get; private set; } = string.Empty;

    /// <summary>
    /// Tipos de evento inscritos: transaction.created, bill.created, ledger.created, etc.
    /// </summary>
    public string[] Events { get; private set; } = [];

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    [SuppressMessage("Design", "CA1054:URI parameters should not be strings", Justification = "Webhook URLs may use non-standard schemes; string allows flexibility")]
    public static WebhookSubscription Create(Guid tenantId, string url, string secret, string[] events)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        ArgumentException.ThrowIfNullOrWhiteSpace(secret);
        if (events is null or { Length: 0 })
        {
            throw new ArgumentException("Pelo menos um tipo de evento deve ser informado.", nameof(events));
        }

        string[] normalized = events
            .Where(e => !string.IsNullOrWhiteSpace(e))
            .Select(e => e.Trim().ToLowerInvariant())
            .Distinct()
            .ToArray();

        if (normalized.Length == 0)
        {
            throw new ArgumentException("Pelo menos um tipo de evento válido deve ser informado.", nameof(events));
        }

        return new WebhookSubscription(
            Guid.NewGuid(),
            tenantId,
            url.Trim(),
            secret,
            normalized,
            DateTime.UtcNow);
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    /// <summary>
    /// Rotaciona o segredo para assinatura HMAC.
    /// O segredo anterior deixa de ser válido imediatamente.
    /// </summary>
    public void RotateSecret(string newSecret)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newSecret);
        Secret = newSecret.Trim();
    }
}
