using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Me.GetMyWorkspaces;

public sealed record GetMyWorkspacesQuery : IQuery<IReadOnlyList<WorkspaceDto>>;
