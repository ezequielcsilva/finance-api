namespace Finance.Modules.Pockets.Domain.Idempotency;

/// <summary>Chave de idempotência persistida em pockets.idempotency_keys. Scope evita colisão entre operações (ex: pocket_deposit:{pocketId}).</summary>
public sealed class IdempotencyKey
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Scope { get; set; } = string.Empty;
    public string? RequestHash { get; set; }
    public string ResponseJson { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}
