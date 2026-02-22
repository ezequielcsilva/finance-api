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
- **Modules**: Módulos independentes (Tenants, Ledgers, Analytics)
  - Cada módulo tem: Domain, Application, Infrastructure, Presentation
  - Cada módulo tem seu próprio schema no Postgres
  - Comunicação entre módulos via Integration Events (read-model do Analytics em schema `analytics`)

## Documentação

- [Contexto do projeto](docs/PROJECT_CONTEXT.md) — estrutura, módulos, multi-tenant, integração (fonte única de verdade para prompts).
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

O realm `finance` é importado automaticamente ao subir o Keycloak via `--import-realm` e o arquivo `.files/finance-realm-export.json`.

### Credenciais padrão

- **Admin Console**: http://localhost:18080
  - Username: `admin`
  - Password: `admin`

### Usuários de teste

1. **admin** (platform-admin)
   - Username: `admin`
   - Password: `admin123`
   - Role: `platform-admin`

2. **tenant-admin** (tenant-admin)
   - Username: `tenant-admin`
   - Password: `tenant-admin123`
   - Role: `tenant-admin`

3. **tenant-user** (tenant-user)
   - Username: `tenant-user`
   - Password: `tenant-user123`
   - Role: `tenant-user`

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

# Token para tenant-admin
curl -X POST "http://localhost:18080/realms/finance/protocol/openid-connect/token" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "client_id=finance-api" \
  -d "client_secret=finance-api-secret" \
  -d "grant_type=password" \
  -d "username=tenant-admin" \
  -d "password=tenant-admin123"
```

O token retornado terá o formato:
```json
{
  "access_token": "eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expires_in": 1800,
  "token_type": "Bearer"
}
```

### Debug token (Development)

Para diagnosticar 401 ou claims, use o endpoint `GET /debug/token` (disponível apenas em Development/IntegrationTest):

```bash
TOKEN="eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9..."  # cole o access_token do Keycloak

curl -X GET "http://localhost:5000/debug/token" \
  -H "Authorization: Bearer $TOKEN"
```

Retorna: `user.Identity.Name`, `iss`, `aud`, `azp`, `sub`, roles extraídas e claims brutas (`realm_access`, `resource_access`).

**Importante**: Para usar os endpoints que requerem tenant, você precisa:
1. Criar um tenant primeiro (POST /tenants - requer role platform-admin)
2. Criar uma membership vinculando o user ao tenant (POST /memberships)
3. Atualizar o atributo `tenant_id` do usuário no Keycloak (via admin console ou API)
4. Obter um novo token (o claim `tenant_id` virá no token)

## Endpoints

### Autenticação

Todos os endpoints (exceto `/health` e `/swagger`) requerem autenticação via Bearer token.

### 1. Criar Tenant (Bootstrap)

**POST** `/tenants`

Requires: `platform-admin` role (não requer tenant_id no token)

```bash
TOKEN="seu_token_aqui"

curl -X POST "http://localhost:5000/tenants" \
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

### 2. Criar Membership

**POST** `/memberships`

Vincula um usuário (sub) a um tenant. Idempotente. O tenant_id é obtido do token.

```bash
curl -X POST "http://localhost:5000/memberships" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "guid-do-user-sub",
    "role": "tenant-admin"
  }'
```

**Nota**: Após criar a membership, você precisa atualizar o atributo `tenant_id` do usuário no Keycloak para que o claim apareça no token.

### 3. Criar Ledger

**POST** `/ledgers`

Requires: tenant_id no token (obtido automaticamente do token)

```bash
curl -X POST "http://localhost:5000/ledgers" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "type": 0,
    "name": "Ledger PJ"
  }'
```

Tipos:
- `0` = PJ
- `1` = PF

### 4. Criar Account

**POST** `/accounts`

Requires: tenant_id no token

```bash
curl -X POST "http://localhost:5000/accounts" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "ledgerId": "guid-do-ledger",
    "name": "Conta Corrente",
    "accountNumber": "12345-6"
  }'
```

### 5. Categorias

As categorias são **por tenant**. No primeiro `GET /categories`, o sistema faz um **seed lazy** das categorias default (boas práticas de educação financeira). Você pode criar categorias custom e editar/arquivar apenas as que não são de sistema.

**GET** `/categories`

Garante seed lazy e retorna categorias do tenant. Por padrão exclui arquivadas. Use `?includeArchived=true` para incluí-las.

```bash
curl -X GET "http://localhost:5000/categories" \
  -H "Authorization: Bearer $TOKEN"

# Incluir categorias arquivadas
curl -X GET "http://localhost:5000/categories?includeArchived=true" \
  -H "Authorization: Bearer $TOKEN"
```

Response (exemplo):
```json
[
  {
    "id": "guid-da-categoria",
    "group": "Income",
    "name": "Salary",
    "isSystem": true,
    "isArchived": false
  },
  ...
]
```

**POST** `/categories` – criar categoria custom

```bash
curl -X POST "http://localhost:5000/categories" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "group": "Food",
    "name": "Delivery"
  }'
```

**PATCH** `/categories/{id}` – editar ou arquivar categoria (apenas se `isSystem: false`)

```bash
curl -X PATCH "http://localhost:5000/categories/guid-da-categoria" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "group": "Food",
    "name": "Delivery Mensal",
    "isArchived": false
  }'
```

### 6. Criar Transaction

**POST** `/transactions`

Requires: tenant_id no token. Opcionalmente, informe `categoryId` para classificar a transação.

```bash
curl -X POST "http://localhost:5000/transactions" \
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

### 7. Reclassificar Transaction

**PUT** `/transactions/{id}/category`

Permite alterar a categoria de uma transação **normal**. Transações de transferência são categorizadas automaticamente e **não podem** ser reclassificadas.

```bash
curl -X PUT "http://localhost:5000/transactions/guid-da-transacao/category" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "categoryId": "guid-de-outra-categoria"
  }'
```

Para remover a categoria: `"categoryId": null`.

### 8. Criar Transfer PJ -> PF

**POST** `/transfers/pj-to-pf`

Cria 2 transações ligadas (saída PJ, entrada PF) com TransferGroupId. As transações são **categorizadas automaticamente** com `Transfers/<TransferKind>` e **não podem** ser reclassificadas posteriormente.

Requires: tenant_id no token

```bash
curl -X POST "http://localhost:5000/transfers/pj-to-pf" \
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

### 9. Dashboard Summary

**GET** `/dashboard/summary`

Requires: tenant_id no token (obtido automaticamente do token)

```bash
curl -X GET "http://localhost:5000/dashboard/summary" \
  -H "Authorization: Bearer $TOKEN"
```

Response (placeholder):
```json
{
  "balance": 0.0,
  "burnRate": 0.0
}
```

## Multi-tenancy

- **TenantId obrigatório**: Todas as entidades (exceto `Tenant`) têm `TenantId` obrigatório
- **Isolamento**: `HasQueryFilter` em entidades `ITenantEntity`; `SaveChangesAsync` seta `TenantId` em inserts
- **Middleware**: Endpoints que requerem tenant retornam 403 se não houver `tenant_id` no token
- **Exceção**: `POST /tenants` não requer tenant_id (bootstrap)

## Migrations

As migrations são aplicadas automaticamente em Development ao iniciar a API.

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

- **tenancy**: `tenants`, `memberships`
- **ledger**: `ledgers`, `accounts`, `categories`, `transactions`
- **analytics**: `cash_daily_snapshots`

Cada módulo tem seu próprio schema e migrations separadas.
