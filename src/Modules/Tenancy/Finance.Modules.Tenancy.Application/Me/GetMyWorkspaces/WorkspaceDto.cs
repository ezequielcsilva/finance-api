namespace Finance.Modules.Tenancy.Application.Me.GetMyWorkspaces;

public sealed record WorkspaceDto(
    Guid TenantId,
    string TenantName,
    string Role,
    string Plan);
