using FluentAssertions;
using NetArchTest.Rules;
using Xunit;

namespace Finance.ArchitectureTests;

public sealed class ModuleBoundaryTests
{
    [Fact]
    [Trait("Category", "Architecture")]
    public void TenancyModule_ShouldNot_DependOnCashOrReporting_ExceptIntegrationEvents()
    {
        string[] forbidden =
        [
            "Finance.Modules.Cash.Domain",
            "Finance.Modules.Cash.Application",
            "Finance.Modules.Cash.Infrastructure",
            "Finance.Modules.Cash.Presentation",
            "Finance.Modules.Reporting.Domain",
            "Finance.Modules.Reporting.Application",
            "Finance.Modules.Reporting.Infrastructure",
            "Finance.Modules.Reporting.Presentation"
        ];

        var assemblies = new[]
        {
            typeof(Finance.Modules.Tenancy.Domain.Tenants.Tenant).Assembly,
            typeof(Finance.Modules.Tenancy.Application.Tenants.CreateTenant.CreateTenantHandler).Assembly,
            typeof(Finance.Modules.Tenancy.Infrastructure.TenancyModule).Assembly
        };
        var result = Types.InAssemblies(assemblies)
            .That()
            .ResideInNamespaceStartingWith("Finance.Modules.Tenancy")
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Tenancy não deve depender de Cash ou Reporting (exceto *.IntegrationEvents). Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    [Trait("Category", "Architecture")]
    public void ReportingModule_ShouldNot_DependOnTenantsOrCash_ExceptCashIntegrationEvents()
    {
        string[] forbidden =
        [
            "Finance.Modules.Tenancy.Domain",
            "Finance.Modules.Tenancy.Application",
            "Finance.Modules.Tenancy.Infrastructure",
            "Finance.Modules.Tenancy.Presentation",
            "Finance.Modules.Cash.Domain",
            "Finance.Modules.Cash.Application",
            "Finance.Modules.Cash.Infrastructure",
            "Finance.Modules.Cash.Presentation"
        ];

        var assemblies = new[]
        {
            typeof(Finance.Modules.Reporting.Application.Dashboard.GetDashboardSummary.GetDashboardSummaryHandler).Assembly,
            typeof(Finance.Modules.Reporting.Infrastructure.ReportingModule).Assembly
        };
        var result = Types.InAssemblies(assemblies)
            .That()
            .ResideInNamespaceStartingWith("Finance.Modules.Reporting")
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Reporting não deve depender de Tenants ou Cash (exceto Cash.IntegrationEvents). Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    [Trait("Category", "Architecture")]
    public void CashModule_ShouldNot_DependOnReporting_ExceptIntegrationEvents()
    {
        string[] forbidden =
        [
            "Finance.Modules.Reporting.Domain",
            "Finance.Modules.Reporting.Application",
            "Finance.Modules.Reporting.Infrastructure",
            "Finance.Modules.Reporting.Presentation"
        ];

        var assemblies = new[]
        {
            typeof(Finance.Modules.Cash.Domain.Ledgers.Ledger).Assembly,
            typeof(Finance.Modules.Cash.Application.Ledgers.CreateLedger.CreateLedgerHandler).Assembly,
            typeof(Finance.Modules.Cash.Infrastructure.CashModule).Assembly
        };
        var result = Types.InAssemblies(assemblies)
            .That()
            .ResideInNamespaceStartingWith("Finance.Modules.Cash")
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Cash não deve depender de Reporting (exceto *.IntegrationEvents). Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    [Trait("Category", "Architecture")]
    public void TaxonomyModule_ShouldNot_DependOnReporting_ExceptIntegrationEvents()
    {
        string[] forbidden =
        [
            "Finance.Modules.Reporting.Domain",
            "Finance.Modules.Reporting.Application",
            "Finance.Modules.Reporting.Infrastructure",
            "Finance.Modules.Reporting.Presentation"
        ];

        var assemblies = new[]
        {
            typeof(Finance.Modules.Taxonomy.Domain.Categories.Category).Assembly,
            typeof(Finance.Modules.Taxonomy.Application.Categories.CreateCategory.CreateCategoryHandler).Assembly,
            typeof(Finance.Modules.Taxonomy.Infrastructure.TaxonomyModule).Assembly
        };
        var result = Types.InAssemblies(assemblies)
            .That()
            .ResideInNamespaceStartingWith("Finance.Modules.Taxonomy")
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Taxonomy não deve depender de Reporting (exceto *.IntegrationEvents). Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    [Trait("Category", "Architecture")]
    public void BudgetsModule_ShouldNot_ReferenceEfEntitiesOfTaxonomyOrCash()
    {
        string[] forbidden =
        [
            "Finance.Modules.Taxonomy.Infrastructure",
            "Finance.Modules.Cash.Infrastructure"
        ];

        var assemblies = new[]
        {
            typeof(Finance.Modules.Budgets.Domain.CategoryBudgets.CategoryBudget).Assembly,
            typeof(Finance.Modules.Budgets.Application.CategoryBudgets.CreateCategoryBudget.CreateCategoryBudgetHandler).Assembly,
            typeof(Finance.Modules.Budgets.Infrastructure.BudgetsModule).Assembly
        };
        var result = Types.InAssemblies(assemblies)
            .That()
            .ResideInNamespaceStartingWith("Finance.Modules.Budgets")
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Budgets não deve referenciar Infrastructure de Taxonomy ou Cash. Validação cross-module via ACL (ICategoryExistenceValidator, ILedgerExistenceValidator). Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    [Trait("Category", "Architecture")]
    public void Application_Layers_ShouldNot_DependOnInfrastructure()
    {
        var assemblies = new[]
        {
            typeof(Finance.Modules.Tenancy.Application.Tenants.CreateTenant.CreateTenantHandler).Assembly,
            typeof(Finance.Modules.Reporting.Application.Dashboard.GetDashboardSummary.GetDashboardSummaryHandler).Assembly,
            typeof(Finance.Modules.Cash.Application.Ledgers.CreateLedger.CreateLedgerHandler).Assembly,
            typeof(Finance.Modules.Taxonomy.Application.Categories.CreateCategory.CreateCategoryHandler).Assembly,
            typeof(Finance.Modules.Budgets.Application.CategoryBudgets.CreateCategoryBudget.CreateCategoryBudgetHandler).Assembly
        };
        var result = Types.InAssemblies(assemblies)
            .That()
            .ResideInNamespaceContaining(".Application.")
            .ShouldNot()
            .HaveDependencyOn("Finance.Common.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Application não deve depender de Common.Infrastructure. Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    [Trait("Category", "Architecture")]
    public void Domain_Layers_ShouldNot_DependOnApplicationOrInfrastructure()
    {
        var assemblies = new[]
        {
            typeof(Finance.Modules.Tenancy.Domain.Tenants.Tenant).Assembly,
            typeof(Finance.Modules.Reporting.Domain.CashDailySnapshot).Assembly,
            typeof(Finance.Modules.Cash.Domain.Ledgers.Ledger).Assembly,
            typeof(Finance.Modules.Taxonomy.Domain.Categories.Category).Assembly,
            typeof(Finance.Modules.Pockets.Domain.Pockets.Pocket).Assembly,
            typeof(Finance.Modules.Budgets.Domain.CategoryBudgets.CategoryBudget).Assembly
        };
        var result = Types.InAssemblies(assemblies)
            .That()
            .ResideInNamespaceContaining(".Domain.")
            .ShouldNot()
            .HaveDependencyOnAny("Finance.Common.Application", "Finance.Common.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Domain não deve depender de Application ou Infrastructure. Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }
}
