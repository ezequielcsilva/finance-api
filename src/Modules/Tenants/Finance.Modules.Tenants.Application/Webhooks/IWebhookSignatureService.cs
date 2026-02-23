namespace Finance.Modules.Tenants.Application.Webhooks;

public interface IWebhookSignatureService
{
    string ComputeHmacSha256Hex(string payload, string secret);
}
