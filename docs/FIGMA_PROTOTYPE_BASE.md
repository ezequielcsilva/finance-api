# Base para Protótipo no Figma — Finance API

Documento para guiar o protótipo do front-end no Figma. Contém visão do produto, sitemap, fluxos, telas, contratos de API, feature flags e mocks de dados.

> Convenção de rotas neste documento: os paths são mostrados sem prefixo por legibilidade.
> Em execução real da API, considerar prefixo `/api/v1` em todos os endpoints.

**Referência:** [FRONTEND_BACKEND_GAP_ANALYSIS.md](./FRONTEND_BACKEND_GAP_ANALYSIS.md) — backlog técnico e changelog v1.1–v1.22 com cobertura completa da API.

---

## 1. Visão do produto

**Objetivo**: Controle financeiro **PJ → PF → Gastos**, multiusuário simples, multi-tenant preparado para SaaS.

**Personas**:
- **Tenant user/admin** (`tenant-user`, `tenant-admin`): usuário do tenant, gestão financeira diária. Ao se cadastrar, o usuário recebe `tenant-admin` (dono do seu tenant). Membros adicionados pelo admin são tipicamente `tenant-user`.
- **Platform admin** (`platform-admin`): administrador da plataforma, cria tenants e associa membros.

**Stack esperada do front**: Angular com OIDC (Keycloak), header `X-Tenant-Id` nas requisições após bootstrap.

---

## 2. Fluxo inicial (Login e Bootstrap)

1. Usuário faz login (Keycloak OIDC + PKCE).
2. Após login, chama `POST /me/bootstrap` (idempotente).
3. Resposta: `{ tenantId, plan, featureFlags }`.
4. Armazena `tenantId` e envia header `X-Tenant-Id` em todas as requisições subsequentes.

**Bootstrap Response**:
```json
{
  "tenantId": "guid",
  "plan": "Free",
  "featureFlags": {
    "Advice": false,
    "Import": false,
    "AdvancedProjection": false
  }
}
```

---

## 3. Feature flags por plano

| Feature | Free | Pro | Business |
|---------|------|-----|----------|
| Advice | ❌ | ✅ | ✅ |
| Import | ❌ | ❌ | ✅ |
| AdvancedProjection | ❌ | ✅ | ✅ |

- **Advice**: Dicas de IA. Botão "Gerar dica" → `POST /advice/generate`. Retorna 403 se bloqueado.
- **Import**: `POST /import/upload` — upload OFX/CSV com mapeamento de colunas e categorização padrão (plano Business).
- **AdvancedProjection**: Projeções avançadas (impacto na tela de planejamento/ dashboard).

---

## 4. Autorização e roles

| Endpoint | Política | Roles aceitas |
|----------|----------|----------------|
| `POST /tenants` | PlatformAdmin | `platform-admin` |
| `POST /memberships` | memberships:manage | `tenant-admin`, `platform-admin` |
| `POST .../periods/.../close`, `/reopen` | periods:close/reopen | `tenant-admin`, `platform-admin` |
| `POST /lgpd/customers/{id}/anonymize` | lgpd:anonymize | `tenant-admin`, `platform-admin` |
| `POST /lgpd/users/{userId}/anonymize-profile` | PlatformAdmin | `platform-admin` |
| `GET /dashboard/admin` | PlatformAdmin | `platform-admin` |
| Demais endpoints | TenantUser | `tenant-user`, `tenant-admin`, `platform-admin` |

**Nota:** `tenant-user` não pode gerenciar memberships nem fechar/reabrir períodos (RBAC v1.21+).

Endpoints sem tenant obrigatório: `POST /tenants`, `POST /me/bootstrap`, `GET /dashboard/admin`, `POST /lgpd/users/{userId}/anonymize-profile`, `GET /debug/token`.

---

## 5. Sitemap e navegação

```mermaid
flowchart TB
    subgraph login [Login]
        Login[Login OIDC]
        Bootstrap[POST me/bootstrap]
    end
    
    subgraph tenant [Área do Tenant]
        Dashboard[Dashboard]
        Ledgers[Ledgers / Contas]
        Transactions[Transações]
        Categories[Categorias]
        Bills[Contas a pagar]
        Goals[Metas]
        Planning[Planejamento]
        Alerts[Alertas]
        Advice[Insights / Dicas IA]
        Receivables[Recebíveis]
    end
    
    subgraph admin [Admin - platform-admin]
        AdminDashboard[Admin Dashboard]
        CreateTenant[Criar Tenant]
        Memberships[Memberships]
    end
    
    Login --> Bootstrap --> tenant
    tenant --> Dashboard
    tenant --> Ledgers
    tenant --> Transactions
    tenant --> Categories
    tenant --> Bills
    tenant --> Goals
    tenant --> Planning
    tenant --> Alerts
    tenant --> Advice
    tenant --> Receivables
    admin --> AdminDashboard
    admin --> CreateTenant
    admin --> Memberships
```

---

## 6. Telas e endpoints

### 6.1 Dashboard (tenant)

**Objetivo**: Visão consolidada de saldos, burn rate, obrigações 30d, projeção de caixa livre.

**Endpoints**:
- `GET /dashboard/summary` — requer `X-Tenant-Id`

**Response**:
```json
{
  "balance": 15000.00,
  "burnRate": 0.00,
  "totalObligationsNext30Days": 3500.00,
  "totalPlannedIncomesNext30Days": 8000.00,
  "totalCardEstimateNext30Days": 0.00,
  "projectedFreeCash": 19500.00,
  "ledgerBalances": [
    { "ledgerId": "guid", "ledgerName": "PJ", "balance": 25000.00, "ledgerType": 0 },
    { "ledgerId": "guid", "ledgerName": "PF", "balance": -10000.00, "ledgerType": 1 }
  ]
}
```

**Componentes**: Cards de saldo total, saldo por ledger, obrigações 30d, projeção de caixa livre, gráfico (opcional).

**Estados**: Loading, empty (sem ledgers), error. **Assumption**: `burnRate` e `totalCardEstimateNext30Days` hoje sempre 0.

---

### 6.2 Ledgers e contas

**Listar ledgers**
- `GET /ledgers`
- Response: `[{ id, name, type }]` — `type`: 0=PJ, 1=PF

**Criar ledger**
- `POST /ledgers` — body: `{ type: 0|1, name }`

**Listar contas**
- `GET /accounts` — query: `?ledgerId=guid` (opcional)
- Response: `[{ id, ledgerId, name, accountNumber, bankId, bank, agency, accountType, balance, closingDay, dueDay, creditLimit }]`
- `accountType`: 0=Checking, 1=CreditCard

**Listar bancos (catálogo global)**
- `GET /banks`
- Response: `[{ id, code, name }]`

**Criar conta (unificado)**
- `POST /accounts` — body: `{ ledgerId, name, accountNumber, accountType?: 0|1|2|3, bankId?, agency?, initialBalance?, closingDay?, dueDay?, paymentAccountId?, creditLimit? }`
- accountType: 0=Checking, 1=CreditCard, 2=Savings, 3=Investment (default 0). Para cartão (1): closingDay, dueDay, paymentAccountId obrigatórios.

**Atualizar conta**
- `PATCH /accounts/{id}` — body parcial: `{ name?, accountNumber?, bankId?, clearBank?, agency?, closingDay?, dueDay?, paymentAccountId?, creditLimit? }`
- Para remover banco da conta: `clearBank: true`.

---

### 6.3 Transações

**Listar transações da conta**
- `GET /accounts/{id}/transactions` — query: `?from=YYYY-MM-DD&to=YYYY-MM-DD&page=1&pageSize=50`

**Response**:
```json
{
  "items": [
    {
      "id": "guid",
      "amount": 1500.50,
      "description": "Salário",
      "occurredAtUtc": "2026-02-21T10:00:00Z",
      "categoryId": "guid",
      "transferGroupId": null,
      "transferKind": null
    }
  ],
  "totalCount": 42,
  "page": 1,
  "pageSize": 50
}
```

**Registrar transação**
- `POST /transactions` — body: `{ accountId, amount, description, occurredAtUtc, categoryId? }`
- Valores positivos = receita, negativos = despesa.

**Reclassificar categoria**
- `PUT /transactions/{id}/category` — body: `{ categoryId }` ou `{ categoryId: null }` para remover.
- **Não aplicável** a transações de transferência (`transferGroupId` preenchido).

**Transferência PJ → PF**
- `POST /transfers/pj-to-pf` — body: `{ pjAccountId, pfAccountId, amount, description, occurredAtUtc, transferKind }`
- `transferKind`: ProfitDistribution, ProLabore, Reimbursement, Loan, Other.

**Pagar cartão**
- `POST /credit-cards/{id}/payments` — body: `{ amount, occurredAtUtc, description? }`

---

### 6.4 Categorias

**Listar**
- `GET /categories` — query: `?includeArchived=true` (opcional)
- Response: `[{ id, group, name, type, displayGroup, displayName, isSystem, isArchived }]` (`type`: `Income` | `Expense`)
- Seed lazy: primeira chamada popula categorias default.

**Criar**
- `POST /categories` — body: `{ group, name, type }` (apenas custom, `type`: `Income` | `Expense`).

**Atualizar**
- `PATCH /categories/{id}` — body: `{ group?, name?, type?, isArchived? }` — apenas custom (`isSystem: false`).

---

### 6.5 Contas a pagar (Bills)

**Listar**
- `GET /bills` — query: `?ledgerId=guid` (opcional)

**Response**: `[{ id, ledgerId, name, amount, dueDay, frequency, category, isEssential, paymentAccountId }]` — `frequency`: 0=Monthly

**Criar**
- `POST /bills` — body: `{ ledgerId, name, amount, dueDay, category, isEssential, paymentAccountId }`

---

### 6.6 Metas (Goals)

**Listar**
- `GET /goals`
- Response: `{ goals: [{ id, ledgerId, name, monthlyContribution, targetAmount, targetDate, isActive, reserveAccountId?, dayOfMonth?, currentAmount }] }`
- `currentAmount`: valor já economizado na meta (saldo da conta reserva quando `reserveAccountId` existe e pertence ao mesmo ledger; 0 caso contrário). Usar para progresso: `(currentAmount / targetAmount) * 100`.

**Criar**
- `POST /goals` — body: `{ ledgerId, name, monthlyContribution, targetAmount?, targetDate?, isActive?, reserveAccountId?, dayOfMonth? }`

**Atualizar**
- `PATCH /goals/{id}` — body: `{ name?, monthlyContribution?, targetAmount?, targetDate?, isActive?, reserveAccountId?, dayOfMonth? }`

---

### 6.7 Planejamento

**Installment plans (parcelado de cartão e financiamento)**
- `GET /installment-plans`
- Response: `[{ id, ledgerId, accountId, kind, description, categoryId, totalAmount, installmentCount, purchaseDate, firstInstallmentDate, createdAtUtc }]`

- `POST /installment-plans` — body: `{ accountId, kind, description, categoryId?, totalAmount, installmentCount, purchaseDate, firstInstallmentDate }`
- `PATCH /installment-plans/{id}` — body: `{ description?, categoryId?, totalAmount?, installmentCount?, purchaseDate?, firstInstallmentDate? }` — regenera parcelas planejadas via InstallmentPlanUpdatedDomainEvent
- `kind`: `CreditCardPurchase` | `DebtFinancing`
- Regras:
  - `CreditCardPurchase`: exige conta de cartão (`AccountType.CreditCard`)
  - `DebtFinancing`: exige conta corrente (`AccountType.Checking`)

**Transfer plans**
- `GET /transfer-plans`
- Response: `[{ id, fromLedgerId, toLedgerId, ruleType, dayOfMonth, amountType, fixedAmount, transferKind, isEnabled }]`

- `POST /transfer-plans` — body: `{ fromLedgerId, toLedgerId, dayOfMonth, fixedAmount, transferKind, isEnabled? }`

**Planned transactions**
- `GET /planned-transactions` — query: `?from=2026-02-01&to=2026-02-28&ledgerId=guid` (from/to opcionais; default: último mês; ledgerId opcional; max range 365 dias)
- Response: `[{ id, ledgerId, amount, plannedDate, sourceType, sourceId, status, linkedTransactionId }]`
- `sourceType` inclui: `Bill`, `InstallmentPlan`, `TransferPlan`, `Goal`.

- `POST /planned-transactions/generate-month` — query: `?year=2026&month=2`
- Response: `{ generatedCount: 15 }` (gera previstos de contas fixas, parcelados, transferências e metas)

---

### 6.8 Alertas e Insights

**Alertas**
- `GET /alerts`
- Response: `{ alerts: [{ id, severity, code, messageTemplateKey, data, suggestedActions, createdAtUtc }] }`
- `severity`: Critical, Warn.
- `suggestedActions`: string JSON — parsear para obter ações sugeridas e URIs.

**Códigos de alerta**: ProjectedNegativeCash, BillsCluster, CardUtilizationHigh, GoalOvercommit.

**Dicas de IA** (feature Advice)
- `POST /advice/generate` — retorna `202 Accepted` com `{ snapshotHash, queued }`.
- Se plano Free: retorna `403` com mensagem de upgrade.

**Assumptions**: IA retorna texto placeholder; front pode mockar resposta de dica para o protótipo.

---

### 6.9 Recebíveis (Receivables)

**Clientes**
- `GET /customers` — lista clientes do tenant.
- `POST /customers` — body: `{ name }` — retorna `{ id }`.
- `PATCH /customers/{id}` — editar nome; `DELETE /customers/{id}` — exclusão bloqueada se houver receivables.
- `POST /lgpd/customers/{id}/anonymize` — anonimizar dados do cliente (LGPD; requer lgpd:anonymize).

**Listar recebíveis**
- `GET /receivables` — query: `?ledgerId=guid&status=0&dueFrom=YYYY-MM-DD&dueTo=YYYY-MM-DD`
- `status`: 0=Open, 1=Paid, 2=Overdue, 3=Cancelled

**Response**: `[{ id, ledgerId, customerId, customerName, description, amount, dueDate, issuedAtUtc, status, paidAmount, closedAtUtc }]`

**Criar**
- `POST /receivables` — body: `{ ledgerId, customerId, description, amount, dueDate, issuedAtUtc }`

**Cancelar**
- `POST /receivables/{id}/cancel` — apenas se `paidAmount == 0`.

**Aplicar pagamento**
- `POST /receivables/{id}/payments` — body: `{ amount, occurredAtUtc, depositAccountId, createLedgerTransaction }`

**Aging**
- `GET /receivables/aging` — query: `?ledgerId=guid&asOf=YYYY-MM-DD`
- Response: `{ asOf, bucket0To30, bucket31To60, bucket61To90, bucketOver90, total }`

---

### 6.10 Admin (platform-admin)

**Dashboard admin**
- `GET /dashboard/admin` — sem tenant.
- Response (placeholder): `{ message: "Platform admin dashboard", timestamp }`

**Criar tenant**
- `POST /tenants` — body: `{ name }` — retorna `{ id }`.

**Criar membership**
- `POST /memberships` — body: `{ userId, role }` — requer `X-Tenant-Id` e role `tenant-admin` ou `platform-admin`.
- `userId`: `sub` do Keycloak; `role`: ex. `tenant-admin`, `tenant-user`.

---

## 7. Componentes reutilizáveis sugeridos

| Componente | Uso |
|------------|-----|
| Card de saldo | Dashboard, resumo por ledger |
| Tabela paginada | Transações, recebíveis, planned transactions |
| Seletor de ledger | Formulários de conta, bill, goal, receivable |
| Seletor de conta | Formulários de transação, pagamento cartão, bill |
| Filtro por período | Transações (from/to) |
| Badge de status | Receivable (Open, Paid, Overdue, Cancelled) |
| Modal de confirmação | Cancelar receivable, ações destrutivas |
| Toast / inline error | Feedback de sucesso/erro e 403 |
| CTA bloqueado por feature | Botão "Gerar dica" com tooltip "Upgrade para Pro" |

---

## 8. Estados de tela

Para cada tela principal, prototipar:

- **Loading**: skeleton ou spinner.
- **Empty**: sem dados (ex.: sem contas, sem transações).
- **Com dados**: layout preenchido.
- **Error**: mensagem de erro (ex.: 401, 500).
- **403 feature**: bloqueio por plano (ex.: Advice no Free).

---

## 9. Lacunas do backend (assumptions do protótipo)

| Lacuna | Impacto no protótipo |
|--------|----------------------|
| BurnRate sempre 0 | Card "Burn rate" pode mostrar 0 ou ser omitido/placeholder. |
| TotalCardEstimateNext30Days sempre 0 | Não exibir ou mostrar 0. |
| MarkOverdue não é executado automaticamente | Status Overdue pode não refletir realidade; protótipo pode assumir dados mockados corretos. |
| Aging inclui itens a vencer no bucket 0–30 | Bucket 0–30 pode conter valores não vencidos; rótulo "0–30 dias (vencidos)" pode ser impreciso. |
| SuggestedActions URIs | Alguns URIs (ex. `/planned-transactions/generate`) não batem com o real (`/planned-transactions/generate-month`). Protótipo usar URIs corretos. |
| IA Advice stub | Resposta de dica é placeholder; protótipo pode mockar texto genérico. |

**Implementado (v1.1+):** `GET /customers`, `PATCH /customers/{id}`, `DELETE /customers/{id}`; Import (`POST /import/upload`); RBAC granular (memberships, períodos); LGPD (anonimização).

---

## 10. Apêndice — Mocks de dados

### Bootstrap (Free)
```json
{
  "tenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "plan": "Free",
  "featureFlags": {
    "Advice": false,
    "Import": false,
    "AdvancedProjection": false
  }
}
```

### Bootstrap (Pro)
```json
{
  "tenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "plan": "Pro",
  "featureFlags": {
    "Advice": true,
    "Import": false,
    "AdvancedProjection": true
  }
}
```

### Dashboard summary
```json
{
  "balance": 18500.00,
  "burnRate": 0.00,
  "totalObligationsNext30Days": 4200.00,
  "totalPlannedIncomesNext30Days": 9000.00,
  "totalCardEstimateNext30Days": 0.00,
  "projectedFreeCash": 23300.00,
  "ledgerBalances": [
    { "ledgerId": "11111111-1111-1111-1111-111111111111", "ledgerName": "PJ Principal", "balance": 35000.00, "ledgerType": 0 },
    { "ledgerId": "22222222-2222-2222-2222-222222222222", "ledgerName": "Pessoal", "balance": -16500.00, "ledgerType": 1 }
  ]
}
```

### Ledgers
```json
[
  { "id": "11111111-1111-1111-1111-111111111111", "name": "PJ Principal", "type": 0 },
  { "id": "22222222-2222-2222-2222-222222222222", "name": "Pessoal", "type": 1 }
]
```

### Accounts
```json
[
  { "id": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa", "ledgerId": "11111111-1111-1111-1111-111111111111", "name": "Conta Corrente", "accountNumber": "12345-6", "bankId": "11111111-1111-1111-1111-111111111111", "bank": "Banco do Brasil", "agency": "1234", "accountType": 0, "balance": 35000.00, "closingDay": null, "dueDay": null, "creditLimit": null },
  { "id": "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb", "ledgerId": "22222222-2222-2222-2222-222222222222", "name": "Cartão Nubank", "accountNumber": "**** 1234", "bankId": "66666666-6666-6666-6666-666666666666", "bank": "Nu Pagamentos (Nubank)", "agency": null, "accountType": 1, "balance": -2500.00, "closingDay": 15, "dueDay": 22, "creditLimit": 10000.00 }
]
```

### Categories (exemplo)
```json
[
  { "id": "cccccccc-cccc-cccc-cccc-cccccccccccc", "group": "Receitas", "name": "Salário", "type": "Income", "displayGroup": "Receitas", "displayName": "Salário", "isSystem": true, "isArchived": false },
  { "id": "dddddddd-dddd-dddd-dddd-dddddddddddd", "group": "Food", "name": "Delivery", "type": "Expense", "displayGroup": "Alimentação", "displayName": "Delivery", "isSystem": false, "isArchived": false }
]
```

### Receivables
```json
[
  {
    "id": "eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee",
    "ledgerId": "11111111-1111-1111-1111-111111111111",
    "customerId": "ffffffff-ffff-ffff-ffff-ffffffffffff",
    "customerName": "Cliente ABC",
    "description": "Serviço de consultoria",
    "amount": 5000.00,
    "dueDate": "2026-03-15",
    "issuedAtUtc": "2026-02-01T10:00:00Z",
    "status": 0,
    "paidAmount": 0,
    "closedAtUtc": null
  }
]
```

### Alerts
```json
{
  "alerts": [
    {
      "id": "aaaaaaaa-1111-2222-3333-444444444444",
      "severity": "Critical",
      "code": "ProjectedNegativeCash",
      "messageTemplateKey": "Alerts.ProjectedNegativeCash",
      "data": "{\"projectedFreeCash30d\":-500.00,\"totalBalance\":1000.00,\"obligations30d\":1500.00}",
      "suggestedActions": "[{\"action\":\"ReviewBills\",\"labelKey\":\"Alerts.ReviewBillsAction\",\"uri\":null},{\"action\":\"GenerateMonth\",\"labelKey\":\"Alerts.GenerateMonthAction\",\"uri\":\"/planned-transactions/generate-month\"},{\"action\":\"DelayTransfer\",\"labelKey\":\"Alerts.DelayTransferAction\",\"uri\":null}]",
      "createdAtUtc": "2026-02-22T12:00:00Z"
    }
  ]
}
```

---

## 11. Resumo de endpoints por método

| Método | Path | Descrição |
|--------|------|-----------|
| POST | /me/bootstrap | Bootstrap pós-login |
| POST | /tenants | Criar tenant (platform-admin) |
| POST | /memberships | Criar membership (tenant-admin) |
| GET | /ledgers | Listar ledgers |
| POST | /ledgers | Criar ledger |
| GET | /banks | Listar bancos (catálogo global) |
| GET | /accounts | Listar contas |
| POST | /accounts | Criar conta (accountType 0/1/2/3) |
| PATCH | /accounts/{id} | Atualizar conta |
| DELETE | /accounts/{id} | Excluir conta |
| GET | /accounts/{id}/transactions | Transações da conta |
| POST | /transactions | Criar transação |
| PUT | /transactions/{id}/category | Reclassificar categoria |
| POST | /transfers/pj-to-pf | Transferência PJ→PF |
| POST | /credit-cards/{id}/payments | Pagar cartão |
| GET | /categories | Listar categorias |
| POST | /categories | Criar categoria |
| PATCH | /categories/{id} | Atualizar categoria |
| GET | /bills | Listar bills |
| POST | /bills | Criar bill |
| GET | /goals | Listar metas |
| POST | /goals | Criar meta |
| PATCH | /goals/{id} | Atualizar meta |
| GET | /transfer-plans | Listar transfer plans |
| POST | /transfer-plans | Criar transfer plan |
| GET | /planned-transactions | Listar planejadas |
| POST | /planned-transactions/generate-month | Gerar mês |
| GET | /alerts | Listar alertas |
| POST | /advice/generate | Gerar dica IA |
| GET | /dashboard/summary | Dashboard tenant |
| GET | /dashboard/admin | Dashboard admin |
| POST | /customers | Criar cliente |
| POST | /receivables | Criar receivable |
| GET | /receivables | Listar receivables |
| POST | /receivables/{id}/cancel | Cancelar receivable |
| POST | /receivables/{id}/payments | Aplicar pagamento |
| GET | /receivables/aging | Aging receivables |
| GET | /customers | Listar clientes |
| PATCH | /customers/{id} | Editar cliente |
| DELETE | /customers/{id} | Excluir cliente |
| POST | /lgpd/customers/{id}/anonymize | Anonimizar cliente (LGPD) |
| POST | /lgpd/users/{userId}/anonymize-profile | Anonimizar perfil usuário (platform-admin) |
| POST | /import/upload | Upload OFX/CSV (plano Business) |
| GET | /api/v1/export/transactions | Exportar transações (CSV) |
| GET | /api/v1/reconciliation/discrepancies | Divergências de reconciliação |
| POST | /ledgers/{id}/periods/{year}/{month}/close | Fechar período |
| POST | /ledgers/{id}/periods/{year}/{month}/reopen | Reabrir período |
