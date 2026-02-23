namespace Finance.Common.Application.Authorization;

/// <summary>
/// Permissões granulares por recurso e ação (RBAC).
/// Permite controle fino além de tenant-admin e tenant-user.
/// </summary>
public static class Permissions
{
    public const string LedgersRead = "ledgers:read";
    public const string LedgersCreate = "ledgers:create";
    public const string LedgersUpdate = "ledgers:update";
    public const string LedgersDelete = "ledgers:delete";

    public const string AccountsRead = "accounts:read";
    public const string AccountsCreate = "accounts:create";
    public const string AccountsUpdate = "accounts:update";
    public const string AccountsDelete = "accounts:delete";

    public const string TransactionsRead = "transactions:read";
    public const string TransactionsCreate = "transactions:create";
    public const string TransactionsUpdate = "transactions:update";
    public const string TransactionsDelete = "transactions:delete";

    public const string BillsRead = "bills:read";
    public const string BillsCreate = "bills:create";
    public const string BillsUpdate = "bills:update";
    public const string BillsDelete = "bills:delete";

    public const string MembershipsManage = "memberships:manage";

    public const string PeriodsClose = "periods:close";
    public const string PeriodsReopen = "periods:reopen";

    public const string ReconciliationRead = "reconciliation:read";
    public const string ReconciliationUpdate = "reconciliation:update";

    public const string ExportRead = "export:read";

    public const string WebhooksRead = "webhooks:read";
    public const string WebhooksCreate = "webhooks:create";
    public const string WebhooksUpdate = "webhooks:update";
    public const string WebhooksDelete = "webhooks:delete";

    public const string LgpdAnonymize = "lgpd:anonymize";

    /// <summary>
    /// Todas as permissões de tenant (operacionais). Não inclui platform-admin.
    /// </summary>
    public static readonly string[] AllTenantPermissions =
    [
        LedgersRead, LedgersCreate, LedgersUpdate, LedgersDelete,
        AccountsRead, AccountsCreate, AccountsUpdate, AccountsDelete,
        TransactionsRead, TransactionsCreate, TransactionsUpdate, TransactionsDelete,
        BillsRead, BillsCreate, BillsUpdate, BillsDelete,
        MembershipsManage,
        PeriodsClose, PeriodsReopen,
        ReconciliationRead, ReconciliationUpdate,
        ExportRead,
        WebhooksRead, WebhooksCreate, WebhooksUpdate, WebhooksDelete,
        LgpdAnonymize
    ];

    /// <summary>
    /// Permissões para tenant-user (leitura + operações diárias). Exclui gestão de membros e fechamento de período.
    /// </summary>
    public static readonly string[] TenantUserPermissions =
    [
        LedgersRead, LedgersCreate, LedgersUpdate, LedgersDelete,
        AccountsRead, AccountsCreate, AccountsUpdate, AccountsDelete,
        TransactionsRead, TransactionsCreate, TransactionsUpdate, TransactionsDelete,
        BillsRead, BillsCreate, BillsUpdate, BillsDelete,
        ReconciliationRead, ReconciliationUpdate,
        ExportRead,
        WebhooksRead, WebhooksCreate, WebhooksUpdate, WebhooksDelete
    ];
}
