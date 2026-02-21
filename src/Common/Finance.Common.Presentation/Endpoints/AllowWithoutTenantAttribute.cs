namespace Finance.Common.Presentation.Endpoints;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class AllowWithoutTenantAttribute : Attribute
{
    public bool AllowWithoutTenant { get; set; } = true;
}
