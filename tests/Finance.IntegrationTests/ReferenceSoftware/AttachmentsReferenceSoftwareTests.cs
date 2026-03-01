using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests.ReferenceSoftware;

/// <summary>
/// Testes de integração para validar o checklist de maturidade 3.6: Attachments em transactions e charges.
/// </summary>
[Collection("Integration")]
public sealed class AttachmentsReferenceSoftwareTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task UploadAttachment_ToListTransaction_GetList_Download_Delete()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("Attachments Transaction");
        Guid accountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);
        Guid transactionId = await HttpClient.CreateTransactionAsync(accountId, -50m, "Compra com anexo");

        using var content = new MultipartFormDataContent();
        byte[] fileBytes = [0x01, 0x02, 0x03];
        content.Add(new ByteArrayContent(fileBytes), "file", "test.pdf");

        var uploadResponse = await HttpClient.PostAsync(
            $"/api/v1/cash/transactions/{transactionId}/attachments",
            content);
        uploadResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var uploadBody = await uploadResponse.Content.ReadFromJsonAsync<AttachmentIdResponse>(JsonOptions);
        uploadBody.Should().NotBeNull();
        Guid attachmentId = uploadBody!.Id;

        var listResponse = await HttpClient.GetAsync($"/api/v1/cash/transactions/{transactionId}/attachments");
        listResponse.EnsureSuccessStatusCode();
        var attachments = await listResponse.Content.ReadFromJsonAsync<AttachmentDto[]>(JsonOptions);
        attachments.Should().NotBeNull();
        attachments!.Length.Should().Be(1);
        attachments[0].Id.Should().Be(attachmentId);
        attachments[0].FileName.Should().Be("test.pdf");

        var downloadResponse = await HttpClient.GetAsync($"/api/v1/attachments/{attachmentId}/download");
        downloadResponse.EnsureSuccessStatusCode();
        var downloadedBytes = await downloadResponse.Content.ReadAsByteArrayAsync();
        downloadedBytes.Should().Equal(fileBytes);

        var deleteResponse = await HttpClient.DeleteAsync($"/api/v1/attachments/{attachmentId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var listAfterResponse = await HttpClient.GetAsync($"/api/v1/cash/transactions/{transactionId}/attachments");
        listAfterResponse.EnsureSuccessStatusCode();
        var attachmentsAfter = await listAfterResponse.Content.ReadFromJsonAsync<AttachmentDto[]>(JsonOptions);
        attachmentsAfter.Should().NotBeNull();
        attachmentsAfter!.Length.Should().Be(0);
    }

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task UploadAttachment_ToCharge_GetList_Download_Delete()
    {
        await Factory.SeedTestDataAsync();

        Guid ledgerId = await HttpClient.CreateLedgerAsync("Attachments Charge");
        Guid paymentAccountId = await HttpClient.CreateCheckingAccountAsync(ledgerId);

        var cardPayload = new
        {
            LedgerId = ledgerId,
            Name = "Cartão Anexos",
            ClosingDay = 15,
            DueDay = 20,
            PaymentAccountId = paymentAccountId,
            Color = "#00F",
            Last4 = "1234"
        };
        var cardResponse = await HttpClient.PostAsJsonAsync("/api/v1/credit-cards", cardPayload);
        cardResponse.EnsureSuccessStatusCode();
        var cardBody = await cardResponse.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        Guid cardId = cardBody!.Id;

        var chargePayload = new
        {
            Amount = -75.50m,
            Description = "Compra com recibo",
            OccurredAtUtc = new DateTime(2026, 3, 5, 10, 0, 0, DateTimeKind.Utc)
        };
        var chargeResponse = await HttpClient.PostAsJsonAsync($"/api/v1/credit-cards/{cardId}/charges", chargePayload);
        chargeResponse.EnsureSuccessStatusCode();
        var chargeBody = await chargeResponse.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        Guid chargeId = chargeBody!.Id;

        using var content = new MultipartFormDataContent();
        byte[] fileBytes = [0xAB, 0xCD, 0xEF];
        content.Add(new ByteArrayContent(fileBytes), "file", "recibo.jpg");

        var uploadResponse = await HttpClient.PostAsync(
            $"/api/v1/credit-cards/charges/{chargeId}/attachments",
            content);
        uploadResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var uploadBody = await uploadResponse.Content.ReadFromJsonAsync<AttachmentIdResponse>(JsonOptions);
        uploadBody.Should().NotBeNull();
        Guid attachmentId = uploadBody!.Id;

        var listResponse = await HttpClient.GetAsync($"/api/v1/credit-cards/charges/{chargeId}/attachments");
        listResponse.EnsureSuccessStatusCode();
        var attachments = await listResponse.Content.ReadFromJsonAsync<AttachmentDto[]>(JsonOptions);
        attachments.Should().NotBeNull();
        attachments!.Length.Should().Be(1);
        attachments[0].FileName.Should().Be("recibo.jpg");

        var downloadResponse = await HttpClient.GetAsync($"/api/v1/attachments/{attachmentId}/download");
        downloadResponse.EnsureSuccessStatusCode();
        var downloadedBytes = await downloadResponse.Content.ReadAsByteArrayAsync();
        downloadedBytes.Should().Equal(fileBytes);

        var deleteResponse = await HttpClient.DeleteAsync($"/api/v1/attachments/{attachmentId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    private sealed record IdResponse(Guid Id);

    private sealed record AttachmentIdResponse(Guid Id);

    private sealed record AttachmentDto(Guid Id, string FileName, string ContentType, long SizeBytes, DateTime CreatedAtUtc);
}
