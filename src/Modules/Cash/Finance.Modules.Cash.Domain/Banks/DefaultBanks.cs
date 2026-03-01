using System.Diagnostics.CodeAnalysis;

namespace Finance.Modules.Cash.Domain.Banks;

/// <summary>
/// Bancos padrão para seed (BR + GENERIC fallback).
/// GENERIC deve sempre existir para uso quando bankId é desconhecido.
/// </summary>
public static class DefaultBanks
{
    public const string GenericCode = "GENERIC";

    public static readonly Guid GenericId = Guid.Parse("11111111-1111-1111-1111-111111111199");

    public static readonly IReadOnlyList<DefaultBank> All =
    [
        new DefaultBank(Guid.Parse("11111111-1111-1111-1111-111111111101"), "001", "Banco do Brasil", "#FF6600", "BR", "Banco do Brasil"),
        new DefaultBank(Guid.Parse("11111111-1111-1111-1111-111111111102"), "033", "Santander", "#EC0000", "BR", "Santander"),
        new DefaultBank(Guid.Parse("11111111-1111-1111-1111-111111111103"), "104", "Caixa Econômica", "#0066B3", "BR", "Caixa"),
        new DefaultBank(Guid.Parse("11111111-1111-1111-1111-111111111104"), "237", "Bradesco", "#CC092F", "BR", "Bradesco"),
        new DefaultBank(Guid.Parse("11111111-1111-1111-1111-111111111105"), "341", "Itaú", "#EC7000", "BR", "Itaú"),
        new DefaultBank(Guid.Parse("11111111-1111-1111-1111-111111111106"), "260", "Nubank", "#820AD1", "BR", "Nubank"),
        new DefaultBank(Guid.Parse("11111111-1111-1111-1111-111111111107"), "077", "Banco Inter", "#FF7A00", "BR", "Inter"),
        new DefaultBank(Guid.Parse("11111111-1111-1111-1111-111111111199"), GenericCode, "Genérico", "#999999", "BR", "Outros")
    ];
}

[SuppressMessage("Design", "CA1054:URI-like parameters should not be strings", Justification = "LogoUrl stored as string in DB and seed")]
public sealed record DefaultBank(
    Guid Id,
    string Code,
    string Name,
    string? BrandColor,
    string? CountryCode,
    string? DisplayName,
    string? LogoUrl = null,
    string? LogoKey = null,
    bool IsActive = true);
