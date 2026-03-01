using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests.ReferenceSoftware;

/// <summary>
/// Testes de integração para o módulo Budgets (metas por categoria).
/// </summary>
[Collection("Integration")]
public sealed class BudgetsReferenceSoftwareTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task CreateBudget_WithReplicateMonthly_Count2_Creates3Records()
    {
        await Factory.SeedTestDataAsync();

        Guid categoryId = await CreateCategoryAsync($"Alimentação-{Guid.NewGuid():N}");

        var createPayload = new
        {
            LedgerId = (Guid?)null,
            CategoryId = categoryId,
            Year = 2026,
            Month = 3,
            Amount = 1500m,
            CurrencyCode = "BRL",
            Notes = (string?)null,
            Replicate = new { Type = "Monthly", Count = 2 }
        };

        var createResponse = await HttpClient.PostAsJsonAsync("/api/v1/budgets/category-budgets", createPayload);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var listResponse = await HttpClient.GetAsync("/api/v1/budgets/category-budgets?year=2026&month=3");
        listResponse.EnsureSuccessStatusCode();
        var budgetsMar = await listResponse.Content.ReadFromJsonAsync<CategoryBudgetDto[]>(JsonOptions);
        budgetsMar.Should().NotBeNull();
        budgetsMar!.Length.Should().BeGreaterOrEqualTo(1);

        var listApr = await HttpClient.GetAsync("/api/v1/budgets/category-budgets?year=2026&month=4");
        listApr.EnsureSuccessStatusCode();
        var budgetsApr = await listApr.Content.ReadFromJsonAsync<CategoryBudgetDto[]>(JsonOptions);
        budgetsApr!.Any(b => b.CategoryId == categoryId).Should().BeTrue();

        var listMay = await HttpClient.GetAsync("/api/v1/budgets/category-budgets?year=2026&month=5");
        listMay.EnsureSuccessStatusCode();
        var budgetsMay = await listMay.Content.ReadFromJsonAsync<CategoryBudgetDto[]>(JsonOptions);
        budgetsMay!.Any(b => b.CategoryId == categoryId).Should().BeTrue();
    }

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task CreateBudget_WithReplicateYearly_Count2_Creates3Records()
    {
        await Factory.SeedTestDataAsync();

        Guid categoryId = await CreateCategoryAsync($"Transporte-{Guid.NewGuid():N}");

        var createPayload = new
        {
            LedgerId = (Guid?)null,
            CategoryId = categoryId,
            Year = 2026,
            Month = 3,
            Amount = 500m,
            CurrencyCode = "BRL",
            Replicate = new { Type = "Yearly", Count = 2 }
        };

        var createResponse = await HttpClient.PostAsJsonAsync("/api/v1/budgets/category-budgets", createPayload);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var list2026 = await HttpClient.GetAsync("/api/v1/budgets/category-budgets?year=2026&month=3");
        list2026.EnsureSuccessStatusCode();
        var budgets2026 = await list2026.Content.ReadFromJsonAsync<CategoryBudgetDto[]>(JsonOptions);
        budgets2026!.Any(b => b.CategoryId == categoryId).Should().BeTrue();

        var list2027 = await HttpClient.GetAsync("/api/v1/budgets/category-budgets?year=2027&month=3");
        list2027.EnsureSuccessStatusCode();
        var budgets2027 = await list2027.Content.ReadFromJsonAsync<CategoryBudgetDto[]>(JsonOptions);
        budgets2027!.Any(b => b.CategoryId == categoryId).Should().BeTrue();

        var list2028 = await HttpClient.GetAsync("/api/v1/budgets/category-budgets?year=2028&month=3");
        list2028.EnsureSuccessStatusCode();
        var budgets2028 = await list2028.Content.ReadFromJsonAsync<CategoryBudgetDto[]>(JsonOptions);
        budgets2028!.Any(b => b.CategoryId == categoryId).Should().BeTrue();
    }

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task CreateBudget_TwiceWithSameReplication_IsIdempotent()
    {
        await Factory.SeedTestDataAsync();

        Guid categoryId = await CreateCategoryAsync($"Idempotent-{Guid.NewGuid():N}");

        var createPayload = new
        {
            LedgerId = (Guid?)null,
            CategoryId = categoryId,
            Year = 2026,
            Month = 6,
            Amount = 1000m,
            Replicate = new { Type = "Monthly", Count = 1 }
        };

        var create1 = await HttpClient.PostAsJsonAsync("/api/v1/budgets/category-budgets", createPayload);
        create1.StatusCode.Should().Be(HttpStatusCode.Created);

        var create2 = await HttpClient.PostAsJsonAsync("/api/v1/budgets/category-budgets", createPayload);
        create2.StatusCode.Should().Be(HttpStatusCode.Created);

        var listJun = await HttpClient.GetAsync("/api/v1/budgets/category-budgets?year=2026&month=6");
        listJun.EnsureSuccessStatusCode();
        var budgetsJun = await listJun.Content.ReadFromJsonAsync<CategoryBudgetDto[]>(JsonOptions);
        budgetsJun!.Count(b => b.CategoryId == categoryId).Should().Be(1);

        var listJul = await HttpClient.GetAsync("/api/v1/budgets/category-budgets?year=2026&month=7");
        listJul.EnsureSuccessStatusCode();
        var budgetsJul = await listJul.Content.ReadFromJsonAsync<CategoryBudgetDto[]>(JsonOptions);
        budgetsJul!.Count(b => b.CategoryId == categoryId).Should().Be(1);
    }

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task CreateBudget_InvalidMonth_Returns400()
    {
        await Factory.SeedTestDataAsync();
        Guid categoryId = await CreateCategoryAsync($"InvalidMonth-{Guid.NewGuid():N}");

        var createPayload = new
        {
            LedgerId = (Guid?)null,
            CategoryId = categoryId,
            Year = 2026,
            Month = 13,
            Amount = 100m
        };

        var response = await HttpClient.PostAsJsonAsync("/api/v1/budgets/category-budgets", createPayload);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task GetBudgetVsActual_ReturnsBudgetAndActualPerCategory()
    {
        await Factory.SeedTestDataAsync();

        Guid categoryId = await CreateCategoryAsync($"Report-{Guid.NewGuid():N}");

        var createPayload = new
        {
            LedgerId = (Guid?)null,
            CategoryId = categoryId,
            Year = 2026,
            Month = 3,
            Amount = 2000m,
            CurrencyCode = "BRL"
        };

        var createResponse = await HttpClient.PostAsJsonAsync("/api/v1/budgets/category-budgets", createPayload);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var reportResponse = await HttpClient.GetAsync("/api/v1/dashboard/budget-vs-actual?year=2026&month=3");
        reportResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var report = await reportResponse.Content.ReadFromJsonAsync<BudgetVsActualReportDto>(JsonOptions);
        report.Should().NotBeNull();
        report!.Year.Should().Be(2026);
        report.Month.Should().Be(3);
        report.Items.Should().Contain(i => i.CategoryId == categoryId && i.BudgetAmount == 2000m);
    }

    [Fact]
    [Trait("Category", "ReferenceSoftware")]
    [Trait("Category", "Integration")]
    public async Task CreateBudget_InvalidCategoryId_Returns400()
    {
        await Factory.SeedTestDataAsync();

        var createPayload = new
        {
            LedgerId = (Guid?)null,
            CategoryId = Guid.NewGuid(),
            Year = 2026,
            Month = 3,
            Amount = 100m
        };

        var response = await HttpClient.PostAsJsonAsync("/api/v1/budgets/category-budgets", createPayload);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private async Task<Guid> CreateCategoryAsync(string name)
    {
        var createResponse = await HttpClient.PostAsJsonAsync("/api/v1/taxonomy/categories", new
        {
            Group = "expense",
            name,
            Type = 0
        });
        createResponse.EnsureSuccessStatusCode();
        var body = await createResponse.Content.ReadFromJsonAsync<IdResponse>(JsonOptions);
        return body!.Id;
    }

    private sealed record IdResponse(Guid Id);

    private sealed record CategoryBudgetDto(
        Guid Id,
        Guid? LedgerId,
        Guid CategoryId,
        decimal Amount,
        string CurrencyCode,
        string? Notes,
        int Year,
        int Month);

    private sealed record BudgetVsActualReportDto(
        int Year,
        int Month,
        DateTime CutoffAtUtc,
        BudgetVsActualItemDto[] Items);

    private sealed record BudgetVsActualItemDto(
        Guid BudgetId,
        Guid CategoryId,
        string? CategoryName,
        decimal BudgetAmount,
        decimal ActualAmount,
        string CurrencyCode);
}
