using System.Security.Cryptography;
using System.Text;
using Finance.Modules.Tenants.Application.Webhooks;

namespace Finance.Modules.Tenants.Infrastructure.Webhooks;

internal sealed class WebhookSignatureService : IWebhookSignatureService
{
    public string ComputeHmacSha256Hex(string payload, string secret)
    {
        byte[] keyBytes = Encoding.UTF8.GetBytes(secret);
        byte[] payloadBytes = Encoding.UTF8.GetBytes(payload);

        byte[] hash = HMACSHA256.HashData(keyBytes, payloadBytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
