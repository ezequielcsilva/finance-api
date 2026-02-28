using Finance.Modules.Ledgers.Domain.InstallmentPlans;
using FluentAssertions;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.Domain;

public sealed class InstallmentSettlementTests
{
    [Fact]
    public void Create_ByInstallment_WithNumber_Succeeds()
    {
        var settlement = InstallmentSettlement.Create(
            Guid.NewGuid(),
            100m,
            5m,
            SettlementKind.ByInstallment,
            installmentNumber: 3);

        settlement.SettlementKind.Should().Be(SettlementKind.ByInstallment);
        settlement.InstallmentNumber.Should().Be(3);
        settlement.SettledAmount.Should().Be(100m);
        settlement.DiscountAmount.Should().Be(5m);
        settlement.NetAmount.Should().Be(95m);
    }

    [Fact]
    public void Create_Extraordinary_WithoutNumber_Succeeds()
    {
        var settlement = InstallmentSettlement.Create(
            Guid.NewGuid(),
            200m,
            0m,
            SettlementKind.Extraordinary);

        settlement.SettlementKind.Should().Be(SettlementKind.Extraordinary);
        settlement.InstallmentNumber.Should().BeNull();
        settlement.NetAmount.Should().Be(200m);
    }

    [Fact]
    public void Create_ByInstallment_WithoutNumber_Throws()
    {
        var act = () => InstallmentSettlement.Create(
            Guid.NewGuid(),
            100m,
            0m,
            SettlementKind.ByInstallment,
            installmentNumber: null);

        act.Should().Throw<ArgumentException>()
            .WithParameterName("installmentNumber");
    }

    [Fact]
    public void Create_Extraordinary_WithNumber_Throws()
    {
        var act = () => InstallmentSettlement.Create(
            Guid.NewGuid(),
            100m,
            0m,
            SettlementKind.Extraordinary,
            installmentNumber: 1);

        act.Should().Throw<ArgumentException>()
            .WithParameterName("installmentNumber");
    }
}
