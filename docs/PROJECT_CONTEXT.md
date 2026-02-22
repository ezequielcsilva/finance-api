# Contexto do Projeto Finance API

Documento de referência para prompts de novas funcionalidades e evolução do projeto. Use como fonte única de verdade do que existe hoje.

## 1. Estrutura e módulos

### Árvore `src/`

```
src/
├── API/Finance.Api              # Host único, compõe módulos, auth, health, swagger
├── Common/                      # Cross-cutting
│   ├── Finance.Common.Domain    # Entity, DomainEvent, Result, ITenantEntity
│   ├── Finance.Common.Application  # MediatR, IEventBus, IEventLog*, IDbConnectionFactory, Shared/LedgerBalanceDto
│   ├── Finance.Common.Infrastructure # Auth (JWT/Keycloak), Cache, EventBus, EventLog schema common
│   ├── Finance.Common.Presentation   # IEndpoint, AddEndpoints/MapEndpoints, AllowWithoutTenantAttribute
│   └── Finance.Common.Resources
├── Modules/
│   ├── Tenants/                 # Tenants, Memberships
│   ├── Ledgers/                 # Ledgers, Accounts, Transactions, Bills, Categories, Goals, Alerts, etc.
│   └── Analytics/               # Dashboard, CashDailySnapshot
├── Hosts/Finance.AppHost        # Aspire (Postgres, PgAdmin, Seq, API)
└── Worker/Finance.Worker        # DailySnapshotWorker (placeholder)
```

### Módulos — responsabilidades e schemas

| Módulo   | DbContext      | Schema    | Entidades principais                                       |
|----------|----------------|----------|------------------------------------------------------------|
| Tenants  | TenancyDbContext | tenancy  | Tenant, Membership                                         |
| Ledgers  | LedgerDbContext  | ledger   | Ledger, Account, Transaction, Bill, Category, Goal, Alert, etc. |
| Analytics| AnalyticsDbContext| analytics| CashDailySnapshot                                          |
| Common   | EventLogDbContext | common   | EventLog (auditoria)                                       |

### Endpoints — como são mapeados

- Classe `IEndpoint` com `void MapEndpoint(IEndpointRouteBuilder app)`.
- Descoberta por assembly via `AddEndpoints(assembly)` e `MapEndpoints()`.
- Padrão: endpoint recebe Request, `ISender` (MediatR), chama `sender.Send(command/query)`, retorna `result.Match(Results.Ok, ApiResults.Problem)`.
- Todos requerem `.RequireAuthorization()` exceto `/health` e `/swagger`.

**Endpoints principais:**
- Tenants: `POST /tenants` (platform-admin, sem tenant), `POST /memberships`
- Ledgers: `POST /ledgers`, `POST /accounts`, `POST /transactions`, `POST /bills`, `GET /categories`, `POST /categories`, `PATCH /categories/{id}`, `POST /goals`, `GET /goals`, `PATCH /goals/{id}`, `POST /transfers/pj-to-pf`, `GET /planned-transactions`, `POST /advice/generate`, etc.
- Analytics: `GET /dashboard/summary`
- API: `GET /events/recent`

## 2. Multi-tenant

- **Header:** `X-Tenant-Id` enviado pelo cliente (ex.: Angular após login/bootstrap).
- **Resolução:** `TenantContextMiddleware` lê o header, valida membership (ou bypass para platform-admin) e seta `IScopedTenantContext`.
- **Extração:** `ICurrentTenant.GetRequiredTenantId()` — obtém do ScopedTenantContext setado pelo middleware.
- **Middleware:** `TenantContextMiddleware` — se endpoint não tem `AllowWithoutTenantAttribute`, exige `X-Tenant-Id` e valida membership; platform-admin pode acessar qualquer tenant.
- **Persistência:** `SaveChangesAsync` em cada DbContext seta `TenantId` em inserts para `ITenantEntity`. **HasQueryFilter** aplicado a todas as entidades `ITenantEntity`.
- **Regra:** Tenant nunca vem do body; sempre do header validado.

## 3. Autenticação e autorização

- JWT Bearer com config em `Authentication` (Authority via ValidIssuers, Audience).
- Keycloak para OIDC; roles de realm mapeadas via `KeycloakRoleClaimsTransformation`.
- Roles: `platform-admin`, `tenant-admin`, `tenant-user`.
- `POST /tenants` exige `platform-admin` e `AllowWithoutTenant`.

## 4. Integração entre módulos

- **Integration Events:** contrato em `Tenants.IntegrationEvents` (ex.: `TenantCreatedIntegrationEvent`) e `Ledgers.IntegrationEvents` (ex.: `TransactionCreatedIntegrationEvent`, `BillCreatedIntegrationEvent`).
- **Tenants publica** `TenantCreatedIntegrationEvent` ao criar tenant; Ledger consome e cria ledger default.
- **Analytics** alimentado por projeções (schema `analytics`) via Integration Events do Ledger — sem leitura de `ledger.*`.

## 5. Outbox / Inbox

- **Outbox:** domain events persistidos via `InsertOutboxMessagesInterceptor`; job Quartz `ProcessOutboxJob` no Ledger; handlers em `IDomainEventHandler<>` publicam integration events.
- **Inbox:** MassTransit consumer grava no Inbox; job `ProcessInboxJob`/`ProcessAnalyticsInboxJob` processa; handlers em `IIntegrationEventHandler<>`.

## 6. Configuração

- `appsettings.json` + `appsettings.Development.json` na API.
- `modules.{tenants|ledger|analytics}.json` e `.Development.json` por módulo.
- Carregados via `AddModuleConfiguration(["tenants","ledger","analytics"])`.

## 7. Observabilidade e execução local

- **Serilog:** logs em `appsettings.json`; em Development sink Seq (URL injetada pelo AppHost ou http://finance.seq:80 no docker-compose).
- **OpenTelemetry:** tracing (ASP.NET Core, HttpClient, EF Core, Npgsql, MassTransit) e métricas; export OTLP para Jaeger quando configurado.
- **AppHost (Aspire):** `src/Hosts/Finance.AppHost` — Aspire 13 com Aspire.AppHost.Sdk; Postgres, PgAdmin, Seq e API com connection strings injetadas automaticamente (sem workload).

## 8. Pontos de atenção (evolução)

- **Migrations:** Tenants, Ledgers, Analytics e Common têm migrations versionadas. `ApplyMigrations()` roda em Development/IntegrationTest.
- **Boundaries:** Analytics isolado; read-model em schema `analytics` alimentado por Integration Events.
- **Layering:** `ICurrentTenant` e `ICurrentUser` em `Finance.Common.Application`; implementações em Infrastructure.
- **Stub AI:** `StubAiAdviceProvider` em uso; produção exige provedor HTTP (TODO explícito no código).
- **Testes:** ArchitectureTests (NetArchTest) e IntegrationTests (WebApplicationFactory + Testcontainers) em `tests/`.
