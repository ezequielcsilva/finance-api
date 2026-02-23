using Xunit;

namespace Finance.IntegrationTests;

/// <summary>
/// Shared fixture to ensure only one API instance runs (avoids Quartz scheduler conflicts).
/// </summary>
[CollectionDefinition("Integration")]
public sealed class IntegrationTestCollection : ICollectionFixture<FinanceApiFactory>
{
}
