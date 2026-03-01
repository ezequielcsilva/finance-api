using System.Diagnostics.CodeAnalysis;

namespace Finance.Modules.Cash.Application.Banks.GetBanks;

[SuppressMessage("Design", "CA1054:URI-like parameters should not be strings", Justification = "LogoUrl from DB as string for API contract")]
public sealed record BankResponse(
    Guid Id,
    string Code,
    string Name,
    string? LogoUrl,
    string? LogoKey,
    string? BrandColor,
    string? CountryCode,
    string? DisplayName);
