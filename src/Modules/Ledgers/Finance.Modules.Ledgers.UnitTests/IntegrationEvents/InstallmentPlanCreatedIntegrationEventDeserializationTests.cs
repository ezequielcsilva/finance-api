using Finance.Common.Infrastructure.Serialization;
using Finance.Modules.Ledgers.IntegrationEvents;
using FluentAssertions;
using Newtonsoft.Json;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.IntegrationEvents;

/// <summary>
/// Garante que JSON sem TenantId/InstallmentPlanId falha na deserialização (Required.Always),
/// evitando Guid.Empty silencioso que causava "Installment plan not found for tenant 00000000...".
/// </summary>
public sealed class InstallmentPlanCreatedIntegrationEventDeserializationTests
{
    [Fact]
    public void Deserialize_WhenJsonMissingTenantIdAndInstallmentPlanId_ThrowsJsonSerializationException()
    {
        string json = """
            {
                "$type": "Finance.Modules.Ledgers.IntegrationEvents.InstallmentPlanCreatedIntegrationEvent, Finance.Modules.Ledgers.IntegrationEvents",
                "Id": "11111111-1111-1111-1111-111111111111",
                "OccurredOnUtc": "2026-02-26T12:00:00Z"
            }
            """;

        Action act = () => JsonConvert.DeserializeObject<InstallmentPlanCreatedIntegrationEvent>(json, SerializerSettings.Instance);

        act.Should().Throw<JsonSerializationException>()
            .WithMessage("*TenantId*")
            .WithMessage("*Required*");
    }

    [Fact]
    public void Deserialize_WhenJsonHasTenantIdAndInstallmentPlanId_ProducesCorrectGuids()
    {
        var tenantId = Guid.NewGuid();
        var planId = Guid.NewGuid();
        string json = $$"""
            {
                "$type": "Finance.Modules.Ledgers.IntegrationEvents.InstallmentPlanCreatedIntegrationEvent, Finance.Modules.Ledgers.IntegrationEvents",
                "Id": "11111111-1111-1111-1111-111111111111",
                "OccurredOnUtc": "2026-02-26T12:00:00Z",
                "TenantId": "{{tenantId}}",
                "InstallmentPlanId": "{{planId}}"
            }
            """;

        var evt = JsonConvert.DeserializeObject<InstallmentPlanCreatedIntegrationEvent>(json, SerializerSettings.Instance);

        evt.Should().NotBeNull();
        evt!.TenantId.Should().Be(tenantId);
        evt.InstallmentPlanId.Should().Be(planId);
    }
}
