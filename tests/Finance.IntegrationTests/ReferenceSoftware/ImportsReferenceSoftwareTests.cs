using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Dapper;
using Finance.Common.Infrastructure.Serialization;
using Finance.IntegrationTests.Abstractions;
using Finance.Modules.Cash.Infrastructure.Inbox;
using Finance.Modules.Imports.IntegrationEvents;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests.ReferenceSoftware;

/// <summary>
/// Testes de integração para validar o checklist de maturidade 3.8: Imports sourceKey, originalFileHash, dedup SHA-256.
/// </summary>
[Collection("Integration")]
public sealed class ImportsReferenceSoftwareTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task UploadCsv_WithSourceKey_GetPreview_Confirm_CreatesTransactions()
    {
        await Factory.SeedTestDataAsync();
        await CleanLedgerInboxOutboxAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("Imports Test");
        Guid accountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);

        string csv = """
            date,amount,description
            2026-03-01,-50.00,Lanche
            2026-03-02,-30.00,Café
            2026-03-01,-50.00,Lanche
            """;

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(accountId.ToString()), "accountId");
        content.Add(new StringContent("test-source"), "sourceKey");
        content.Add(new ByteArrayContent(Encoding.UTF8.GetBytes(csv)), "file", "import.csv");

        var uploadResponse = await HttpClient.PostAsync("/api/v1/import/upload", content);
        uploadResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var uploadBody = await uploadResponse.Content.ReadFromJsonAsync<UploadImportResult>(JsonOptions);
        uploadBody.Should().NotBeNull();
        uploadBody!.JobId.Should().NotBeEmpty();
        uploadBody.OriginalFileHash.Should().NotBeNullOrEmpty();
        uploadBody.OriginalFileHash.Length.Should().Be(64);
        uploadBody.RowsCount.Should().Be(3);
        uploadBody.DuplicatesCount.Should().Be(1);

        var previewResponse = await HttpClient.GetAsync($"/api/v1/import/{uploadBody.JobId}/preview");
        previewResponse.EnsureSuccessStatusCode();
        var preview = await previewResponse.Content.ReadFromJsonAsync<ImportPreviewResult>(JsonOptions);
        preview.Should().NotBeNull();
        preview!.Drafts.Length.Should().Be(3);
        preview.DuplicatesCount.Should().Be(1);
        preview.Drafts.Count(d => d.IsDuplicate).Should().Be(1);
        preview.Drafts.Should().Contain(d => d.RawLineJson != null);

        var confirmResponse = await HttpClient.PostAsync($"/api/v1/import/{uploadBody.JobId}/confirm", null);
        confirmResponse.EnsureSuccessStatusCode();

        await ProcessCashInboxAsync();

        var transactionsResponse = await HttpClient.GetAsync(
            $"/api/v1/cash/accounts/{accountId}/transactions?from=2026-03-01&to=2026-03-31");
        transactionsResponse.EnsureSuccessStatusCode();
        var transactions = await transactionsResponse.Content.ReadFromJsonAsync<TransactionsResponse>(JsonOptions);
        transactions.Should().NotBeNull();
        transactions!.Items.Length.Should().Be(2);
        transactions.Items.Should().Contain(t => t.Description == "Lanche" && t.Amount == -50m);
        transactions.Items.Should().Contain(t => t.Description == "Café" && t.Amount == -30m);
    }

    private sealed record UploadImportResult(Guid JobId, string OriginalFileHash, int RowsCount, int DuplicatesCount);

    private sealed record ImportPreviewResult(Guid JobId, string OriginalFileHash, string SourceKey, ImportPreviewItem[] Drafts, int DuplicatesCount);

    private sealed record ImportPreviewItem(Guid Id, int RowIndex, DateTime OccurredAtUtc, decimal Amount, string Description, bool IsDuplicate, string? RawLineJson);

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task Handler_WhenEventHasTwoItems_CreatesTwoTransactions()
    {
        await Factory.SeedTestDataAsync();
        await CleanLedgerInboxOutboxAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("Imports Handler Test");
        Guid accountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid jobId = Guid.NewGuid();

        var evt = new ImportsConfirmedIntegrationEvent(
            FinanceApiFactory.TestTenantId,
            jobId,
            ImportDestinationType.Account,
            accountId,
            [
                new ImportItemDto(new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc), -50m, "Lanche", null, null),
                new ImportItemDto(new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc), -30m, "Café", null, null)
            ],
            jobId.ToString());

        string content = JsonConvert.SerializeObject(evt, SerializerSettings.Instance);

        await using var connection = await DbConnectionFactory.OpenConnectionAsync();
        await connection.ExecuteAsync(
            "INSERT INTO cash.inbox_messages (id, type, content, occurred_on_utc) VALUES (@Id, @Type, @Content::jsonb, @OccurredOnUtc)",
            new { Id = Guid.NewGuid(), Type = "ImportsConfirmedIntegrationEvent", Content = content, OccurredOnUtc = DateTime.UtcNow });

        using var scope = Factory.Services.CreateScope();
        var processor = scope.ServiceProvider.GetRequiredService<ICashInboxProcessor>();
        int processed = await processor.ProcessPendingBatchAsync();
        processed.Should().Be(1);

        var transactionsResponse = await HttpClient.GetAsync(
            $"/api/v1/cash/accounts/{accountId}/transactions?from=2026-03-01&to=2026-03-31");
        transactionsResponse.EnsureSuccessStatusCode();
        var transactions = await transactionsResponse.Content.ReadFromJsonAsync<TransactionsResponse>(JsonOptions);
        transactions.Should().NotBeNull();
        transactions!.Items.Length.Should().Be(2);
        transactions.Items.Should().Contain(t => t.Amount == -50m && t.Description == "Lanche");
        transactions.Items.Should().Contain(t => t.Amount == -30m && t.Description == "Café");
    }

    private sealed record TransactionsResponse(TransactionItem[] Items, int TotalCount, int Page, int PageSize);

    private sealed record TransactionItem(Guid Id, decimal Amount, string? Description, DateTime OccurredAtUtc, Guid? CategoryId, Guid? TransferGroupId, string? TransferKind, string? Notes, Guid[] TagIds);
}
