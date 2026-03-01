namespace Finance.Modules.Tenancy.Infrastructure.Billing;

/// <summary>
/// Configuração do provedor Stripe. Chave e webhook secret em variáveis de ambiente ou User Secrets.
/// </summary>
public sealed class StripeOptions
{
    public const string SectionName = "Stripe";

    public string SecretKey { get; set; } = string.Empty;

    public string WebhookSecret { get; set; } = string.Empty;
}
