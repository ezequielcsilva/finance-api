using System.Security.Cryptography;
using System.Text;

namespace Finance.Modules.Imports.Infrastructure.Imports;

internal sealed class DedupHashService : Finance.Modules.Imports.Application.Imports.IDedupHashService
{
    public string Compute(Guid destinationId, DateTime occurredAtUtc, decimal amount, string descriptionNormalized)
    {
        string dateIso = occurredAtUtc.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        decimal amountRounded = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        string payload = $"{destinationId}|{dateIso}|{amountRounded}|{descriptionNormalized}";

        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
