using System.Net.Http.Json;
using System.Text.Json;

namespace Finance.IntegrationTests.Abstractions;

/// <summary>
/// Helpers para setup de dados em testes de integração do Ledger (padrão Evently CommandHelpers).
/// </summary>
internal static class LedgerCommandHelpers
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    internal static async Task<Guid> CreateLedgerAsync(this HttpClient client, string name = "Pessoal")
    {
        var response = await client.PostAsJsonAsync("/api/v1/cash/ledgers", new { Type = 0, Name = name }); // 0=Personal
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    /// <summary>Cria BusinessEntity (PJ) e retorna o ledger Business correspondente.</summary>
    internal static async Task<Guid> CreateBusinessEntityAndGetLedgerAsync(this HttpClient client, string name = "Empresa Teste")
    {
        var createResponse = await client.PostAsJsonAsync("/api/v1/tenancy/business-entities", new { Name = name, Document = (string?)null });
        createResponse.EnsureSuccessStatusCode();

        var ledgersResponse = await client.GetAsync("/api/v1/cash/ledgers");
        ledgersResponse.EnsureSuccessStatusCode();
        var ledgers = await ledgersResponse.Content.ReadFromJsonAsync<List<LedgerDto>>(JsonOptions);
        return ledgers!.First(l => l.Name == $"PJ - {name}").Id;
    }

    /// <summary>Retorna o Id do ledger Personal (Type=0). Falha se não existir.</summary>
    internal static async Task<Guid> GetPersonalLedgerIdAsync(this HttpClient client)
    {
        var response = await client.GetAsync("/api/v1/cash/ledgers");
        response.EnsureSuccessStatusCode();
        var ledgers = await response.Content.ReadFromJsonAsync<List<LedgerDto>>(JsonOptions);
        return ledgers!.First(l => l.Type == 0).Id; // 0=Personal
    }

    private sealed record LedgerDto(Guid Id, string Name, int Type);

    internal static async Task<Guid> CreateCheckingAccountAsync(this HttpClient client, Guid ledgerId)
    {
        var response = await client.PostAsJsonAsync("/api/v1/cash/accounts", new
        {
            LedgerId = ledgerId,
            Name = "Conta corrente",
            AccountNumber = "123"
        });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    internal static async Task<Guid> CreateTransactionAsync(
        this HttpClient client,
        Guid accountId,
        decimal amount,
        string description = "Transação teste",
        DateTime? occurredAtUtc = null,
        Guid? categoryId = null,
        string? notes = null,
        IReadOnlyList<Guid>? tagIds = null)
    {
        var payload = new
        {
            AccountId = accountId,
            Amount = amount,
            Description = description,
            OccurredAtUtc = occurredAtUtc ?? DateTime.UtcNow,
            CategoryId = categoryId,
            Notes = notes,
            TagIds = tagIds
        };

        var response = await client.PostAsJsonAsync("/api/v1/cash/transactions", payload);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    private sealed record IdResponse(Guid Id);
}
