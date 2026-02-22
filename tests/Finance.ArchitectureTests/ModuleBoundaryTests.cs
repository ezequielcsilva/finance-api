using FluentAssertions;
using NetArchTest.Rules;
using Xunit;

namespace Finance.ArchitectureTests;

public sealed class ModuleBoundaryTests
{
    [Fact]
    public void TenantsModule_ShouldNot_DependOnLedgersOrAnalytics_ExceptIntegrationEvents()
    {
        string[] forbidden =
        [
            "Finance.Modules.Ledgers.Domain",
            "Finance.Modules.Ledgers.Application",
            "Finance.Modules.Ledgers.Infrastructure",
            "Finance.Modules.Ledgers.Presentation",
            "Finance.Modules.Analytics.Domain",
            "Finance.Modules.Analytics.Application",
            "Finance.Modules.Analytics.Infrastructure",
            "Finance.Modules.Analytics.Presentation"
        ];

        var assemblies = new[]
        {
            typeof(Finance.Modules.Tenants.Domain.Tenant).Assembly,
            typeof(Finance.Modules.Tenants.Application.Tenants.CreateTenant.CreateTenantHandler).Assembly,
            typeof(Finance.Modules.Tenants.Infrastructure.TenantsModule).Assembly
        };
        var result = Types.InAssemblies(assemblies)
            .That()
            .ResideInNamespaceStartingWith("Finance.Modules.Tenants")
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Tenants não deve depender de Ledgers ou Analytics (exceto *.IntegrationEvents). Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void LedgersModule_ShouldNot_DependOnTenantsOrAnalytics_ExceptIntegrationEvents()
    {
        string[] forbidden =
        [
            "Finance.Modules.Tenants.Domain",
            "Finance.Modules.Tenants.Application",
            "Finance.Modules.Tenants.Infrastructure",
            "Finance.Modules.Tenants.Presentation",
            "Finance.Modules.Analytics.Domain",
            "Finance.Modules.Analytics.Application",
            "Finance.Modules.Analytics.Infrastructure",
            "Finance.Modules.Analytics.Presentation"
        ];

        var assemblies = new[]
        {
            typeof(Finance.Modules.Ledgers.Application.Ledgers.CreateLedger.CreateLedgerHandler).Assembly,
            typeof(Finance.Modules.Ledgers.Infrastructure.LedgerModule).Assembly
        };
        var result = Types.InAssemblies(assemblies)
            .That()
            .ResideInNamespaceStartingWith("Finance.Modules.Ledgers")
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Ledgers não deve depender de Tenants ou Analytics (exceto Tenants.IntegrationEvents). Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void AnalyticsModule_ShouldNot_DependOnTenantsOrLedgers_ExceptLedgersIntegrationEvents()
    {
        string[] forbidden =
        [
            "Finance.Modules.Tenants.Domain",
            "Finance.Modules.Tenants.Application",
            "Finance.Modules.Tenants.Infrastructure",
            "Finance.Modules.Tenants.Presentation",
            "Finance.Modules.Ledgers.Domain",
            "Finance.Modules.Ledgers.Application",
            "Finance.Modules.Ledgers.Infrastructure",
            "Finance.Modules.Ledgers.Presentation"
        ];

        var assemblies = new[]
        {
            typeof(Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary.GetDashboardSummaryHandler).Assembly,
            typeof(Finance.Modules.Analytics.Infrastructure.AnalyticsModule).Assembly
        };
        var result = Types.InAssemblies(assemblies)
            .That()
            .ResideInNamespaceStartingWith("Finance.Modules.Analytics")
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Analytics não deve depender de Tenants ou Ledgers (exceto Ledgers.IntegrationEvents). Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void Application_Layers_ShouldNot_DependOnInfrastructure()
    {
        var assemblies = new[]
        {
            typeof(Finance.Modules.Tenants.Application.Tenants.CreateTenant.CreateTenantHandler).Assembly,
            typeof(Finance.Modules.Ledgers.Application.Ledgers.CreateLedger.CreateLedgerHandler).Assembly,
            typeof(Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary.GetDashboardSummaryHandler).Assembly
        };
        var result = Types.InAssemblies(assemblies)
            .That()
            .ResideInNamespaceEndingWith(".Application")
            .ShouldNot()
            .HaveDependencyOn("Finance.Common.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Application não deve depender de Common.Infrastructure. Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void Domain_Layers_ShouldNot_DependOnApplicationOrInfrastructure()
    {
        var assemblies = new[]
        {
            typeof(Finance.Modules.Tenants.Domain.Tenant).Assembly,
            typeof(Finance.Modules.Ledgers.Domain.Ledger).Assembly,
            typeof(Finance.Modules.Analytics.Domain.CashDailySnapshot).Assembly
        };
        var result = Types.InAssemblies(assemblies)
            .That()
            .ResideInNamespaceEndingWith(".Domain")
            .ShouldNot()
            .HaveDependencyOnAny("Finance.Common.Application", "Finance.Common.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Domain não deve depender de Application ou Infrastructure. Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }
}
