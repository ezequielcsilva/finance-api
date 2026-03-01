using FluentAssertions;
using NetArchTest.Rules;
using Xunit;

namespace Finance.ArchitectureTests;

/// <summary>
/// Testes de arquitetura Clean: Domain não depende de nada; Application não depende de Infrastructure.
/// </summary>
public sealed class CleanArchitectureTests
{
    [Fact]
    [Trait("Category", "Architecture")]
    public void Domain_ShouldNot_HaveDependenciesOnExternalAssemblies()
    {
        var domainAssemblies = new[]
        {
            typeof(Finance.Modules.Tenancy.Domain.Tenants.Tenant).Assembly,
            typeof(Finance.Modules.Cash.Domain.Ledgers.Ledger).Assembly,
            typeof(Finance.Modules.Taxonomy.Domain.Categories.Category).Assembly,
            typeof(Finance.Modules.Pockets.Domain.Pockets.Pocket).Assembly
        };

        var result = Types.InAssemblies(domainAssemblies)
            .That()
            .ResideInNamespaceEndingWith(".Domain")
            .ShouldNot()
            .HaveDependencyOnAny(
                "Microsoft.EntityFrameworkCore",
                "Npgsql",
                "MediatR",
                "Newtonsoft.Json")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Domain não deve depender de infra ou frameworks. Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    [Trait("Category", "Architecture")]
    public void Handlers_Should_ResideInApplicationLayer()
    {
        var result = Types.InAssembly(typeof(Finance.Modules.Cash.Application.Ledgers.CreateLedger.CreateLedgerHandler).Assembly)
            .That()
            .HaveNameEndingWith("Handler")
            .And()
            .AreNotInterfaces()
            .Should()
            .ResideInNamespaceContaining(".Application.")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Handlers devem residir na camada Application. Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    [Trait("Category", "Architecture")]
    public void PocketsModule_ShouldNot_DependOnCashDomainOrApplication()
    {
        string[] forbidden =
        [
            "Finance.Modules.Cash.Domain",
            "Finance.Modules.Cash.Application"
        ];

        var result = Types.InAssembly(typeof(Finance.Modules.Pockets.Domain.Pockets.Pocket).Assembly)
            .That()
            .ResideInNamespaceStartingWith("Finance.Modules.Pockets")
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            "Pockets não deve depender de Cash Domain/Application (integração via eventos). Falhas: {0}",
            string.Join(", ", result.FailingTypeNames ?? []));
    }
}
