namespace Finance.Modules.Ledgers.Infrastructure.Lgpd;

/// <summary>
/// Configurações de retenção e governança de dados (LGPD).
/// </summary>
public sealed class LgpdOptions
{
    public const string SectionName = "Lgpd";

    /// <summary>
    /// Retenção em meses para registros do event_log. Registros mais antigos são purgados pelo job diário. Padrão: 24.
    /// </summary>
    public int EventLogRetentionMonths { get; set; } = 24;
}
