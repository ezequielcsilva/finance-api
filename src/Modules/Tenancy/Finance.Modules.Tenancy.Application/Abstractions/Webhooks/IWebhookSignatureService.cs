namespace Finance.Modules.Tenancy.Application.Abstractions.Webhooks;

public interface IWebhookSignatureService
{
    string ComputeHmacSha256Hex(string payload, string secret);
}
