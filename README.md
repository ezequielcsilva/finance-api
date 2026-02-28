# Finance API

Sistema de controle financeiro PJ -> PF -> Gastos, multiusuário simples e multi-tenant preparado para virar SaaS.

## Stack

- .NET 10
- EF Core + Postgres
- Keycloak (OIDC/JWT)
- Docker Compose

## Arquitetura

Modular Monolith seguindo o padrão do projeto de referência Evently:

- **Host**: `src/API/Finance.Api` - Compõe todos os módulos
- **Common**: Infraestrutura compartilhada (Domain, Application, Infrastructure, Presentation)
- **Modules**: Módulos independentes (Tenants, Ledgers, Analytics, Receivables, Products)
  - Cada módulo tem: Domain, Application, Infrastructure, Presentation
  - Cada módulo tem seu próprio schema no Postgres
  - Comunicação entre módulos via Integration Events (read-model do Analytics em schema `analytics`)

### Funcionalidades implementadas (v1.30)

- **CRUD completo:** Ledgers, Accounts, Transactions, Bills, Goals, Transfer Plans, Categories, Customers, Receivables, Products, Sales, CategoryBudgets, InstallmentPlans, CostCenters
- **Versionamento:** prefixo `/api/v1` em todas as rotas
- **Auditoria:** Domain Events → Outbox (Interceptor) → ProcessOutboxJob → DomainEventHandler → IntegrationEvent; EventLog (auditoria operacional e 401/403)
- **RBAC:** Permissões granulares (memberships:manage, periods:close/reopen, lgpd:anonymize)
- **LGPD:** Retenção de event_log, trilha de acesso a dados sensíveis, anonimização (customers, user profiles)
- **Webhooks:** Eventos para integrações (plano Business)
- **Rate limiting:** Por tenant/plano (Free 150, Pro 300, Business 600 req/min). Configurável via `RateLimiting:*` em appsettings ou env.
- **Exportação:** CSV de transações, reconciliação de divergências, fechamento de períodos
- **Saldo e projeção:** Contas com `balance` (efetivado) e `balanceProjected`; snapshot com separação realizado/planejado
- **Quitação mista:** Parcelas por parcela (parcial/total) ou amortização extraordinária; progresso (quitadas/total) e saldo remanescente
- **InstallmentPlan:** `PATCH /installment-plans/{id}` para edição; PurchaseDate e FirstInstallmentDate opcionais; preenchimento automático na criação; edição dispara `InstallmentPlanUpdatedDomainEvent` e regenera parcelas planejadas automaticamente
- **Planejado x efetivado:** Métricas de desvio (amountVariance, dateVarianceDays) em transações planejadas executadas

## Documentação

- [Contexto do projeto](docs/PROJECT_CONTEXT.md) — estrutura, módulos, multi-tenant, RBAC, LGPD, webhooks (fonte única de verdade para prompts).
- [Análise de Gap (Roadmap)](docs/FRONTEND_BACKEND_GAP_ANALYSIS.md) — backlog técnico, changelog v1.1–v1.30, cobertura funcional.
- [Referência de arquitetura (Evently)](docs/REFERENCE_ARCHITECTURE.md) — padrões, camadas, CQRS, Integration Events.

## Como subir o ambiente

### Opção 1: Docker Compose

Pré-requisitos: Docker, Docker Compose e .NET 10 SDK.

```bash
docker compose up -d
```

Isso sobe:
- **Postgres** na porta 5432
- **Keycloak** na porta 18080 (admin console: http://localhost:18080)
- **Finance API** nas portas 5000 (HTTP) e 5001 (HTTPS)
- **Seq** na porta 5341 (logs: http://localhost:5341)
- **Jaeger** na porta 16686 (tracing UI: http://localhost:16686)

### Opção 2: Aspire AppHost

Para desenvolvimento local com orquestração via .NET Aspire (usa Aspire.AppHost.Sdk 13, sem workload):

```bash
cd src/Hosts/Finance.AppHost
dotnet run
```

O AppHost sobe Postgres, PgAdmin, Seq e a API com configurações injetadas automaticamente (Dashboard Aspire, tracing, etc.).

### Verificar serviços

```bash
# Health check da API
curl http://localhost:5000/health

# Swagger UI
open http://localhost:5000/swagger
```

## Keycloak

### Import automático do realm

O realm `finance` é importado automaticamente ao subir o Keycloak via `--import-realm` e os arquivos JSON versionados no repositório `finance-infra/keycloak/import/*.json`.

### Credenciais padrão

- **Admin Console**: http://localhost:18080
  - Username: `admin`
  - Password: `admin`

### Usuário de dev (export)

Apenas **um** usuário vem no export do realm (dono da plataforma):

- **admin** (platform-admin)
  - Username: `admin`
  - Password: `admin123`
  - Role: `platform-admin`

**Registro:** Usuários que se cadastram via `POST /auth/register` recebem automaticamente a role `tenant-admin` no Keycloak (são admin do próprio tenant). Membros adicionados pelo admin via `POST /memberships` têm tipicamente a role `tenant-user` no Membership. Para testar `tenant-user`, crie o usuário no Keycloak, atribua a realm role `tenant-user` e depois adicione-o via `POST /memberships`.

### Obter token (Password Grant - apenas em dev)

```bash
# Token para admin (platform-admin)
curl -X POST "http://localhost:18080/realms/finance/protocol/openid-connect/token" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "client_id=finance-api" \
  -d "client_secret=finance-api-secret" \
  -d "grant_type=password" \
  -d "username=admin" \
  -d "password=admin123"

# Token para tenant-admin (crie o usuário no Keycloak antes)
curl -X POST "http://localhost:18080/realms/finance/protocol/openid-connect/token" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "client_id=finance-api" \
  -d "client_secret=finance-api-secret" \
  -d "grant_type=password" \
  -d "username=tenant-admin" \
  -d "password=tenant-admin123"
```

**Nota**: O client `finance-web` tem um audience mapper que adiciona `finance-api` ao token. Quando o Angular usar OIDC Authorization Code + PKCE com `finance-web`, o token incluirá a audience correta para a API.

O token retornado terá o formato:
```json
{
  "access_token": "eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expires_in": 1800,
  "token_type": "Bearer"
}
```

### Debug token (Development)

Para diagnosticar 401 ou claims, use o endpoint `GET /api/v1/debug/token` (disponível apenas em Development/IntegrationTest):

```bash
TOKEN="eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9..."  # cole o access_token do Keycloak

curl -X GET "http://localhost:5000/api/v1/debug/token" \
  -H "Authorization: Bearer $TOKEN"
```

Retorna: `user.Identity.Name`, `iss`, `aud`, `azp`, `sub`, roles extraídas e claims brutas (`realm_access`, `resource_access`).

### Fluxo de registro e login (bootstrap + X-Tenant-Id)

1. **Registro:** `POST /auth/register` cria o usuário no Keycloak, atribui `tenant-admin`, e já cria UserProfile (com email), Tenant, Membership (owner), Subscription (Free) e o ledger Personal (PF) de forma assíncrona via integration events.
2. Obtenha o token (password grant ou, no futuro, OIDC via Angular).
3. Chame `POST /api/v1/me/bootstrap` (idempotente) — útil para usuários antigos ou quando o tenant ainda não existir:
   ```bash
   curl -X POST "http://localhost:5000/api/v1/me/bootstrap" \
     -H "Authorization: Bearer $TOKEN"
   ```
   Retorna `tenantId`, `plan` e `featureFlags`.
4. Passe o header `X-Tenant-Id` em todas as requisições subsequentes:
   ```bash
   curl -X GET "http://localhost:5000/api/v1/dashboard/summary" \
     -H "Authorization: Bearer $TOKEN" \
     -H "X-Tenant-Id: $TENANT_ID"
   ```

**Importante**: O registro já cria o tenant e o ledger Personal. O `POST /api/v1/me/bootstrap` permanece para retrocompatibilidade. Para platform-admin, use `POST /api/v1/tenants` para criar tenants e `POST /api/v1/memberships` para vincular usuários. O tenant é passado via header `X-Tenant-Id`, não via claim.

## Endpoints

### Autenticação

Todos os endpoints (exceto `/health`, `/swagger`, `POST /api/v1/auth/register` e `POST /api/v1/auth/logout`) requerem autenticação via Bearer token.

### 1. Criar Tenant (Bootstrap)

**POST** `/api/v1/tenants`

Requires: `platform-admin` role (não requer tenant_id no token)

```bash
TOKEN="seu_token_aqui"

curl -X POST "http://localhost:5000/api/v1/tenants" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Meu Tenant"
  }'
```

Response:
```json
{
  "id": "guid-do-tenant"
}
```

### 2. Upgrade de plano (Subscription)

**PATCH** `/api/v1/tenants/{tenantId}/subscription`

Requires: `platform-admin` role. Atualiza o plano da assinatura (Free, Pro, Business). Planos pagos (Pro, Business) habilitam o ledger PJ (Business), criado automaticamente via integration event.

```bash
curl -X PATCH "http://localhost:5000/api/v1/tenants/{tenantId}/subscription" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"plan": "Pro"}'
```

### 3. Bootstrap (primeiro login)

**POST** `/api/v1/me/bootstrap`

Idempotente. Cria UserProfile, Tenant default, Membership (owner) e Subscription (Free) se o usuário não tiver tenant. Retorna `tenantId`, `plan`, `featureFlags`. Chame após o login; depois envie `X-Tenant-Id` nas requisições.

```bash
curl -X POST "http://localhost:5000/api/v1/me/bootstrap" \
  -H "Authorization: Bearer $TOKEN"
```

### 4. Criar Membership

**POST** `/api/v1/memberships`

Vincula um usuário (sub) ao tenant atual. Requer header `X-Tenant-Id` e permissão `memberships:manage` (tenant-admin ou platform-admin). O usuário adicionado é tipicamente `tenant-user` (membros do tenant). O dono do tenant, criado no registro, já tem `tenant-admin`.

```bash
curl -X POST "http://localhost:5000/api/v1/memberships" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "guid-do-user-sub",
    "role": "tenant-admin"
  }'
```

### 5. Ledgers (PF e PJ)

Dois ledgers são criados automaticamente por tenant:
- **Personal (PF)** — sempre criado no registro (plano Free)
- **Business (PJ)** — criado ao fazer upgrade para Pro ou Business via `PATCH /api/v1/tenants/{id}/subscription`

Para criar ledgers adicionais manualmente:

**POST** `/api/v1/ledgers`

Requires: header `X-Tenant-Id`

```bash
curl -X POST "http://localhost:5000/api/v1/ledgers" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "type": 0,
    "name": "Ledger PJ adicional"
  }'
```

Tipos:
- `0` = PJ (Business)
- `1` = PF (Personal)

### 6. Catálogo de bancos

Os bancos são globais (não dependem de tenant) e são carregados via seed/migrations em `ledger.banks`.

**GET** `/api/v1/banks`

Requires: tenant_id no token

```bash
curl -X GET "http://localhost:5000/api/v1/banks" \
  -H "Authorization: Bearer $TOKEN" \
  -H "X-Tenant-Id: $TENANT_ID"
```

Response (exemplo):
```json
[
  { "id": "11111111-1111-1111-1111-111111111111", "code": "001", "name": "Banco do Brasil" },
  { "id": "66666666-6666-6666-6666-666666666666", "code": "260", "name": "Nu Pagamentos (Nubank)" }
]
```

### 7. Criar Account

**POST** `/api/v1/accounts`

Requires: tenant_id no token

```bash
curl -X POST "http://localhost:5000/api/v1/accounts" \
  -H "Authorization: Bearer $TOKEN" \
  -H "X-Tenant-Id: $TENANT_ID" \
  -H "Content-Type: application/json" \
  -d '{
    "ledgerId": "guid-do-ledger",
    "name": "Conta Corrente",
    "accountNumber": "12345-6",
    "bankId": "66666666-6666-6666-6666-666666666666",
    "agency": "0001",
    "initialBalance": 1500.00
  }'
```

Opcionais: `bankId` (referência ao catálogo de bancos), `agency` (agência), `initialBalance` (saldo inicial). Se `initialBalance` for informado, uma transação "Saldo inicial" é criada automaticamente.

Para criar cartão de crédito, use o mesmo endpoint com `accountType: 1` e campos obrigatórios `closingDay`, `dueDay`, `paymentAccountId`:

```bash
curl -X POST "http://localhost:5000/api/v1/accounts" \
  -H "Authorization: Bearer $TOKEN" \
  -H "X-Tenant-Id: $TENANT_ID" \
  -H "Content-Type: application/json" \
  -d '{
    "ledgerId": "guid-do-ledger",
    "name": "Cartao Principal",
    "accountNumber": "**** 1234",
    "accountType": 1,
    "closingDay": 15,
    "dueDay": 22,
    "paymentAccountId": "guid-da-conta-corrente",
    "creditLimit": 10000,
    "bankId": "66666666-6666-6666-6666-666666666666",
    "agency": "0001"
  }'
```

accountType: 0=Checking, 1=CreditCard, 2=Savings, 3=Investment.

**PATCH** `/api/v1/accounts/{id}`

Atualiza conta; para remover vínculo com banco use `clearBank: true`.

```bash
curl -X PATCH "http://localhost:5000/api/v1/accounts/guid-da-conta" \
  -H "Authorization: Bearer $TOKEN" \
  -H "X-Tenant-Id: $TENANT_ID" \
  -H "Content-Type: application/json" \
  -d '{
    "bankId": null,
    "clearBank": true,
    "agency": "0002"
  }'
```

### 8. Categorias

As categorias são **por tenant**. No primeiro `GET /api/v1/categories`, o sistema faz um **seed lazy** das categorias default (boas práticas de educação financeira). Você pode criar categorias custom e editar/arquivar apenas as que não são de sistema.

**GET** `/api/v1/categories`

Garante seed lazy e retorna categorias do tenant. Por padrão exclui arquivadas. Use `?includeArchived=true` para incluí-las.

```bash
curl -X GET "http://localhost:5000/api/v1/categories" \
  -H "Authorization: Bearer $TOKEN"

# Incluir categorias arquivadas
curl -X GET "http://localhost:5000/api/v1/categories?includeArchived=true" \
  -H "Authorization: Bearer $TOKEN"
```

Response (exemplo):
```json
[
  {
    "id": "guid-da-categoria",
    "group": "Receitas",
    "name": "Salário",
    "type": "Income",
    "displayGroup": "Receitas",
    "displayName": "Salário",
    "isSystem": true,
    "isArchived": false
  },
  ...
]
```

**POST** `/api/v1/categories` – criar categoria custom

```bash
curl -X POST "http://localhost:5000/api/v1/categories" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "group": "Food",
    "name": "Delivery",
    "type": "Expense"
  }'
```

**PATCH** `/api/v1/categories/{id}` – editar ou arquivar categoria (apenas se `isSystem: false`)

```bash
curl -X PATCH "http://localhost:5000/api/v1/categories/guid-da-categoria" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "group": "Food",
    "name": "Delivery Mensal",
    "isArchived": false
  }'
```

### 9. Criar Transaction

**POST** `/api/v1/transactions`

Requires: tenant_id no token. Opcionalmente, informe `categoryId` para classificar a transação.

```bash
curl -X POST "http://localhost:5000/api/v1/transactions" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "accountId": "guid-da-conta",
    "amount": 1000.50,
    "description": "Salário",
    "occurredAtUtc": "2026-02-21T10:00:00Z",
    "categoryId": "guid-da-categoria-income-salary"
  }'
```

### 10. Reclassificar Transaction

**PUT** `/api/v1/transactions/{id}/category`

Permite alterar a categoria de uma transação **normal**. Transações de transferência são categorizadas automaticamente e **não podem** ser reclassificadas.

```bash
curl -X PUT "http://localhost:5000/api/v1/transactions/guid-da-transacao/category" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "categoryId": "guid-de-outra-categoria"
  }'
```

Para remover a categoria: `"categoryId": null`.

### 11. Criar Transfer PJ -> PF

**POST** `/api/v1/transfers/pj-to-pf`

Cria 2 transações ligadas (saída PJ, entrada PF) com TransferGroupId. As transações são **categorizadas automaticamente** com `Transfers/<TransferKind>` e **não podem** ser reclassificadas posteriormente.

Requires: tenant_id no token

```bash
curl -X POST "http://localhost:5000/api/v1/transfers/pj-to-pf" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "pjAccountId": "guid-conta-pj",
    "pfAccountId": "guid-conta-pf",
    "amount": 5000.00,
    "description": "Pró-labore",
    "occurredAtUtc": "2026-02-21T10:00:00Z",
    "transferKind": "ProLabore"
  }'
```

TransferKind válidos:
- `ProfitDistribution`
- `ProLabore`
- `Reimbursement`
- `Loan`
- `Other`

Response:
```json
{
  "transferGroupId": "guid-do-grupo-de-transferencia"
}
```

### 12. Dashboard Admin (PlatformAdmin)

**GET** `/api/v1/dashboard/admin`

Requer role `platform-admin`. Não requer tenant. Demonstra RBAC.

```bash
curl -X GET "http://localhost:5000/api/v1/dashboard/admin" \
  -H "Authorization: Bearer $TOKEN"
```

### 13. Dashboard Summary (tenant)

**GET** `/api/v1/dashboard/summary`

Requires: header `X-Tenant-Id`

```bash
curl -X GET "http://localhost:5000/api/v1/dashboard/summary" \
  -H "Authorization: Bearer $TOKEN"
```

Response (placeholder):
```json
{
  "balance": 0.0,
  "burnRate": 0.0
}
```

### 14. Financial Insights Summary (saldo + renda mensal)

**GET** `/api/v1/financial-insights/summary`

Retorna resumo financeiro em tempo real: saldo acumulado até hoje, renda mensal (entradas do mês corrente), projeções. Use para o dashboard com indicadores precisos. Ver `docs/frontend-dashboard-prompt.md` para prompt de integração no frontend.

Requires: header `X-Tenant-Id`

```bash
curl -X GET "http://localhost:5000/api/v1/financial-insights/summary" \
  -H "Authorization: Bearer $TOKEN" \
  -H "X-Tenant-Id: $TENANT_ID"
```

Response: `{ totalBalance, monthlyIncome, totalBalanceProjected, plannedIncomes30d, obligations30d, projectedFreeCash30d, monthlyCommitment, ledgerBalances }`

## Multi-tenancy e autorização

- **Header X-Tenant-Id**: O cliente (Angular) envia o tenant no header. Resolvido via `TenantContextMiddleware` (valida membership; platform-admin pode acessar qualquer tenant).
- **TenantId obrigatório**: Todas as entidades (exceto `Tenant`) têm `TenantId` obrigatório.
- **Isolamento**: `HasQueryFilter` em entidades `ITenantEntity`; `SaveChangesAsync` seta `TenantId` em inserts.
- **Endpoints sem tenant**: `POST /api/v1/tenants`, `POST /api/v1/me/bootstrap`, `GET /api/v1/dashboard/admin`, `POST /api/v1/lgpd/users/{userId}/anonymize-profile` e `GET /api/v1/debug/token` usam `AllowWithoutTenant`.
- **RBAC**: `tenant-admin` e `platform-admin` têm permissões completas; `tenant-user` não pode gerenciar memberships nem fechar/reabrir períodos. `lgpd:anonymize` para anonimização LGPD.

## Deploy em produção (Docker)

Ao publicar a API em um servidor (docker compose nas VMs), configure as variáveis de ambiente para que o registro (`POST /auth/register`) e o restante da aplicação funcionem corretamente.

### Variáveis obrigatórias para registro de usuário

| Variável | Descrição | Exemplo |
|----------|------------|---------|
| `Keycloak__Authority` ou `Keycloak__BaseUrl` | URL base do Keycloak **acessível pelo container da API** (não use `localhost` se Keycloak estiver em outro container) | `https://keycloak.dev.contaclara.app` |
| `Keycloak__AdminUsername` | Usuário admin do realm **master** do Keycloak | `admin` |
| `Keycloak__AdminPassword` | Senha do usuário admin master | (ex.: mesma do `KEYCLOAK_ADMIN_PASSWORD`) |
| `ConnectionStrings__Database` | String de conexão com Postgres | `Host=postgres;Port=5432;Database=finance;...` |
| `Authentication__MetadataAddress` | URL do OpenID Config do realm finance | `https://keycloak.dev.contaclara.app/realms/finance/.well-known/openid-configuration` |
| `Authentication__TokenValidationParameters__ValidIssuers__0` | Issuer do JWT (URL que o frontend usa para acessar o Keycloak) | `https://keycloak.dev.contaclara.app/realms/finance` |
| `KEYCLOAK_PUBLIC_HOST` | Hostname público do Keycloak (para `iss` consistente nos tokens) | `keycloak.dev.contaclara.app` |

**Alternativa ao AdminUsername/AdminPassword:** use `Keycloak__AdminClientId` e `Keycloak__AdminClientSecret` (service account do client `finance-api`). O client precisa ter a role `manage-users` em `realm-management` e a role `tenant-admin` no realm `finance` para poder atribuir essa role a novos usuários.

**Rate limiting (opcional):** `RateLimiting__AnonymousPerMinute` (150), `RateLimiting__TenantFreePerMinute` (150), `RateLimiting__TenantProPerMinute` (300), `RateLimiting__TenantBusinessPerMinute` (600).

### Erro 500 no registro

1. **Verifique os logs:** `docker compose logs finance-api` — exceções não tratadas são logadas ali.
2. **URL do Keycloak:** Se `Keycloak:Authority` for `localhost:18080`, o container da API tentará conectar a si mesmo. Use o hostname do serviço Keycloak na rede Docker (ex.: `keycloak:8080`).
3. **Credenciais admin:** Sem `AdminUsername`/`AdminPassword` ou `AdminClientId`/`AdminClientSecret`, o registro retorna 500 com `configuration_error`.
4. **Banco de dados:** Se `CreateTenantForNewUser` falhar (ex.: conexão com Postgres), a API retorna 500. Confira `ConnectionStrings__Database`.

Para ver o erro detalhado no response (útil em debug), defina `ASPNETCORE_ENVIRONMENT=Development` temporariamente. Em produção, não exponha essa variável.

## Troubleshooting

### 403 Forbidden em ledgers, accounts e outros endpoints

**Causa:** O token JWT não contém as roles `tenant-admin` ou `tenant-user` em `realm_access.roles`. A API exige uma dessas roles para os endpoints de negócio.

**Como verificar:** Decodifique o JWT (jwt.io) ou use `GET /api/v1/debug/token` e veja se `realm_access.roles` inclui `tenant-admin` ou `tenant-user`. Se aparecer apenas `default-roles-finance`, `offline_access`, `uma_authorization` ou roles do `resource_access.account`, a role está faltando.

**Solução:** Atribua a role no Keycloak:
1. Acesse o Admin Console: http://localhost:18080
2. Realm **finance** → **Users** → localize o usuário (ex.: pelo email)
3. Aba **Role mapping** → **Assign role**
4. Filtro: **Filter by realm roles**
5. Selecione **tenant-admin** (ou **tenant-user** para acesso limitado)
6. Clique em **Assign**
7. O usuário precisa fazer **logout e login novamente** para obter um novo token com a role.

**Nota:** Usuários que se cadastram via `POST /auth/register` recebem automaticamente `tenant-admin`. A API usa uma das duas formas para obter token de admin no Keycloak:

1. **Recomendado:** `Keycloak:AdminUsername` e `Keycloak:AdminPassword` — credenciais do usuário admin do **master realm** (admin console). A API obtém token via `admin-cli` + password grant e pode criar usuários e atribuir roles sem depender do service account do `finance-api`. Em dev, use as mesmas credenciais do Keycloak (ex.: `admin`/`admin` conforme `KEYCLOAK_ADMIN`/`KEYCLOAK_ADMIN_PASSWORD` no docker-compose).
2. **Alternativo:** `Keycloak:AdminClientId` e `Keycloak:AdminClientSecret` — o service account do client `finance-api` precisa ter a role `tenant-admin` no Keycloak (Keycloak só permite atribuir roles que o executor possui). Garanta esse mapeamento no JSON versionado em `finance-infra/keycloak/import/*.json`. Se o Keycloak foi importado antes da correção, adicione manualmente: **Clients** → **finance-api** → **Service account roles** → **Assign role** → **Filter by realm roles** → **tenant-admin**.

### 403 "Tenant required"

Envie o header `X-Tenant-Id` com o GUID do tenant em todas as requisições (exceto `/api/v1/me/bootstrap`, `/api/v1/tenants` e `/health`).

## Migrations

As migrations são aplicadas automaticamente ao iniciar a API (em todos os ambientes, incluindo Production no deploy).

Para criar novas migrations:

```bash
# Tenants
dotnet ef migrations add NomeDaMigration --project src/Modules/Tenants/Finance.Modules.Tenants.Infrastructure --startup-project src/API/Finance.Api --context TenancyDbContext

# Ledgers
dotnet ef migrations add NomeDaMigration --project src/Modules/Ledgers/Finance.Modules.Ledgers.Infrastructure --startup-project src/API/Finance.Api --context LedgerDbContext --output-dir Database/Migrations

# Analytics
dotnet ef migrations add NomeDaMigration --project src/Modules/Analytics/Finance.Modules.Analytics.Infrastructure --startup-project src/API/Finance.Api --context AnalyticsDbContext
```

## Desenvolvimento local

```bash
# Restaurar dependências
dotnet restore

# Build
dotnet build

# Rodar API localmente (sem Docker)
cd src/API/Finance.Api
dotnet run
```

## Estrutura de Schemas

- **tenancy**: `tenants`, `memberships`, `user_profiles`, `subscriptions`, `webhook_subscriptions`, `webhook_deliveries`, `outbox_messages`
- **ledger**: `ledgers`, `accounts`, `categories`, `transactions`, `bills`, `goals`, `cost_centers`, `ledger_periods`, `reconciliation_discrepancies`, `category_budgets`, `installment_plans`, `outbox_messages`, etc.
- **receivables**: `customers`, `receivables`, `receivable_payments`
- **products**: `products`, `sales`, `sale_items`
- **analytics**: `cash_daily_snapshots`
- **common**: `event_log` (auditoria e trilha LGPD)

Cada módulo tem seu próprio schema e migrations separadas. Consulte [PROJECT_CONTEXT.md](docs/PROJECT_CONTEXT.md) para detalhes.
