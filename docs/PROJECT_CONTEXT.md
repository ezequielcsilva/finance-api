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
│   ├── Ledgers/                 # Ledgers, Accounts, Transactions, Bills, Categories, Goals, CategoryBudgets, InstallmentPlans, Alerts, etc.
│   ├── Receivables/             # Customers, Receivables
│   ├── Products/                 # Products (SKU, price, stock, category), Sales (venda com itens, receivable a prazo)
│   └── Analytics/               # Dashboard, CashDailySnapshot
├── Hosts/Finance.AppHost        # Aspire (Postgres, PgAdmin, Seq, API)
└── Worker/Finance.Worker        # DailySnapshotWorker (placeholder)
```

### Módulos — responsabilidades e schemas

| Módulo   | DbContext         | Schema     | Entidades principais                                       |
|----------|-------------------|-----------|------------------------------------------------------------|
| Tenants  | TenancyDbContext  | tenancy   | Tenant, Membership, UserProfile, Subscription, WebhookSubscription, WebhookDelivery, OutboxMessage |
| Ledgers  | LedgerDbContext   | ledger    | Ledger, Account, Transaction, Bill, Category, CostCenter, Goal, CategoryBudget, InstallmentPlan, InstallmentSettlement (settlement_kind, installment_number, transaction_id), LedgerPeriod, ReconciliationDiscrepancy, Alert, OutboxMessage, etc. |
| Receivables | ReceivablesDbContext | receivables | Customer, Receivable, ReceivablePayment                     |
| Products  | ProductsDbContext   | products   | Product (Name, SKU, Price, StockQuantity, Category), Sale, SaleItem          |
| Analytics| AnalyticsDbContext| analytics | CashDailySnapshot                                          |
| Common   | EventLogDbContext | common    | EventLog (auditoria, auth.401/403, lgpd.data_access)      |

### Endpoints — como são mapeados

- Classe `IEndpoint` com `void MapEndpoint(IEndpointRouteBuilder app)`.
- Descoberta por assembly via `AddEndpoints(assembly)` e `MapEndpoints()`.
- Padrão: endpoint recebe Request, `ISender` (MediatR), chama `sender.Send(command/query)`, retorna `result.Match(Results.Ok, ApiResults.Problem)`.
- Todos requerem `.RequireAuthorization()` exceto `/health` e `/swagger`.
- **Versionamento:** todas as rotas sob prefixo `/api/v1` (ex.: `POST /api/v1/transactions`).

**Endpoints principais:**
- Metrics: `GET /api/v1/metrics/usage` (uso por plano: transações/mês, limites, percentual)
- Export: `GET /api/v1/export/transactions` (CSV por período/conta/ledger)
- Reconciliation: `GET /api/v1/reconciliation/discrepancies` (divergências detectadas pelo job)
- Ledger periods: `POST /ledgers/{id}/periods/{year}/{month}/close`, `/reopen` (fechamento mensal)
- Tenants: `POST /tenants` (platform-admin, sem tenant), `PATCH /tenants/{tenantId}/subscription` (platform-admin, upgrade de plano), `POST /memberships` (memberships:manage), `POST /lgpd/users/{userId}/anonymize-profile` (platform-admin)
- Ledgers: `GET`/`POST`/`PATCH`/`DELETE /ledgers`, `GET /banks` (catálogo global), `GET`/`POST`/`PATCH`/`DELETE /accounts` (com `bankId` + `clearBank` no update; response inclui `balance` e `balanceProjected`), `GET /financial-insights/summary` (resumo com totalBalance, monthlyIncome, totalBalanceProjected, etc.), `POST /transactions`, `DELETE /transactions/{id}`, `GET`/`POST`/`PATCH`/`DELETE /bills`, `POST /bills/{id}/pay` (corrente → Transaction; cartão → BillPayment + PlannedTransaction; categoryId obrigatório para cartão), `GET /categories`, `POST /categories`, `PATCH /categories/{id}`, `GET`/`POST`/`PATCH /cost-centers`, `GET`/`POST`/`PATCH`/`DELETE /goals`, `GET`/`POST`/`PATCH`/`DELETE /transfer-plans`, `POST /transfers/pj-to-pf`, `GET /planned-transactions` (com `linkedAmount`, `linkedOccurredAt`, `amountVariance`, `dateVarianceDays` quando Posted), `POST /planned-transactions/generate-month`, `POST /advice/generate`, `POST /import/upload`, `GET`/`POST`/`PATCH /category-budgets`, `GET`/`POST`/`PATCH /installment-plans` (response com `totalSettledAmount`, `remainingBalance`, `settledInstallmentCount`), `POST /installment-plans/{id}/settlements` (payload opcional `installmentNumber` — omitido = amortização extraordinária), `POST /installment-plans/{id}/generate-planned-transactions` (gerar planned transactions para plano já existente), etc.
- Receivables: `GET`/`POST`/`PATCH`/`DELETE /customers`, `POST /lgpd/customers/{id}/anonymize`, `GET`/`POST /receivables`, `POST /receivables/{id}/cancel`, `POST /receivables/{id}/payments`, `GET /receivables/aging`
- Products: `GET`/`POST`/`PATCH`/`DELETE /products`, `POST /sales`, `GET /sales`
- Analytics: `GET /dashboard/summary`, `GET /dashboard/admin`
- API: `GET /events/recent`

## 2. Multi-tenant

- **Header:** `X-Tenant-Id` enviado pelo cliente (ex.: Angular após login/bootstrap).
- **Resolução:** `TenantContextMiddleware` lê o header, valida membership (ou bypass para platform-admin) e seta `IScopedTenantContext`.
- **Extração:** `ICurrentTenant.GetRequiredTenantId()` — obtém do ScopedTenantContext setado pelo middleware.
- **Middleware:** `TenantContextMiddleware` — se endpoint não tem `AllowWithoutTenantAttribute`, exige `X-Tenant-Id` e valida membership; platform-admin pode acessar qualquer tenant.
- **Persistência:** `SaveChangesAsync` em cada DbContext seta `TenantId` em inserts para `ITenantEntity`. **HasQueryFilter** aplicado a todas as entidades `ITenantEntity`.
- **Regra:** Tenant nunca vem do body; sempre do header validado.
- **Categorias:** categorias de sistema são persistidas em português (com acentuação). Há separação explícita de natureza financeira via `type` (`Income`/`Expense`) em `GET/POST/PATCH /categories`, e `displayGroup`/`displayName` localizados por `Accept-Language` (`pt-BR`, `en-US`).
- **Parcelamento (cartão e financiamento):** `installment_plans` possui `kind` (`CreditCardPurchase` | `DebtFinancing`) e metadados (`description`, `categoryId`, `purchaseDate`, `firstInstallmentDate`). **PurchaseDate** e **FirstInstallmentDate** são opcionais: se omitidos, o backend preenche automaticamente (PurchaseDate = hoje; FirstInstallmentDate = para cartão usa ClosingDay/DueDay da conta; para outros, igual à PurchaseDate). Edição via `PATCH /installment-plans/{id}`: a entidade dispara `InstallmentPlanUpdatedDomainEvent`; o outbox/Worker processa e o integration event handler remove parcelas planejadas pendentes e as recria conforme o plano atualizado (reflete alterações em totalAmount, installmentCount, purchaseDate, firstInstallmentDate, etc.). Ao criar um plano, a entidade dispara `InstallmentPlanCreatedDomainEvent`; o outbox/Worker processa e gera as `planned_transactions` de todas as parcelas (`sourceType = InstallmentPlan`), para aparecer em lançamentos, dashboard e limite do cartão. Continua disponível `POST /planned-transactions/generate-month` para gerar por mês (bills, goals, transfer-plans, etc.) e `POST /installment-plans/{id}/generate-planned-transactions` para planos já existentes (reparo).
- **Quitação mista:** `installment_settlements` suporta `settlement_kind` (`ByInstallment` | `Extraordinary`). Por parcela: `installment_number` (1-based) permite quitação parcial ou total na parcela selecionada. Extraordinária: amortização no saldo total sem parcela fixa. `GET /installment-plans` retorna `totalSettledAmount`, `remainingBalance` e `settledInstallmentCount`.
- **Saldo e projeção:** `GET /accounts` retorna `balance` (efetivado) e `balanceProjected` (efetivado + impacto de planejados nos próximos 30 dias por Bills, InstallmentPlans, Goals). Snapshot financeiro expõe `totalBalance` (realizado), `totalBalanceProjected` e `plannedIncomes30d`. **Saldo** = soma acumulada até hoje de todas as transações. **Renda mensal** = todas as entradas (amount > 0, excluindo transferências) do mês corrente. `GET /financial-insights/summary` retorna `totalBalance`, `monthlyIncome` e demais indicadores para dashboard.
- **Planejado x efetivado:** Quando `PlannedTransaction` tem `status = Posted`, a resposta de `GET /planned-transactions` inclui `linkedAmount`, `linkedOccurredAt`, `amountVariance` e `dateVarianceDays` para comparação planejado vs efetivado.

## 3. Autenticação e autorização

- JWT Bearer com config em `Authentication` (Authority via ValidIssuers, Audience).
- Keycloak para OIDC; roles de realm mapeadas via `KeycloakRoleClaimsTransformation`.
- Roles: `platform-admin`, `tenant-admin`, `tenant-user`.
- **Registro:** usuário que se cadastra via `POST /auth/register` recebe automaticamente a role `tenant-admin` no Keycloak (é dono/admin do seu tenant). O registro cria UserProfile (com email), Tenant, Membership (owner) e Subscription (Free) na mesma requisição. O `TenantCreatedIntegrationEvent` dispara a criação do ledger PF (Personal). O `POST /me/bootstrap` continua idempotente para retrocompatibilidade (ex.: usuários antigos sem tenant). Membros adicionados pelo admin via `POST /memberships` têm tipicamente a role `tenant-user` no Membership (o usuário no Keycloak deve já existir e ter a realm role correspondente, ou ser criado via fluxo de convite).
- **RBAC granular:** `Permissions` em `Finance.Common.Application` (ex.: `memberships:manage`, `periods:close`, `periods:reopen`, `lgpd:anonymize`). `tenant-user` não tem `MembershipsManage`, `PeriodsClose`, `PeriodsReopen`; `tenant-admin` e `platform-admin` têm todas as permissões de tenant. Endpoints protegidos por permissão: `CreateMembership`, `CloseLedgerPeriod`, `ReopenLedgerPeriod`, `AnonymizeCustomer`.
- `POST /tenants` exige `platform-admin` e `AllowWithoutTenant`.
- **Ledgers por plano:** Dois tipos de ledger: PF (Personal) e PJ (Business). O PF é criado para todos os planos ao criar o tenant. O PJ é criado apenas para planos pagos (Pro, Business). No registro (plano Free) só o ledger Personal é criado. Ao fazer upgrade via `PATCH /tenants/{tenantId}/subscription` com plano Pro ou Business, o `SubscriptionPlanUpgradedIntegrationEvent` dispara a criação do ledger Business. A criação manual de ledger PJ via `POST /ledgers` exige a feature `BusinessLedger` (planos Pro, Business).

- **Features por plano (matriz):**
  | Feature           | Free | Pro | Business |
  |-------------------|------|-----|----------|
  | Advice            | ❌   | ✅  | ✅       |
  | Import            | ❌   | ❌  | ✅       |
  | Webhooks          | ❌   | ❌  | ✅       |
  | AdvancedProjection| ❌   | ✅  | ✅       |
  | BusinessLedger    | ❌   | ✅  | ✅       |

## 4. Integração entre módulos

- **Integration Events:** contrato em `Tenants.IntegrationEvents` (ex.: `TenantCreatedIntegrationEvent`, `SubscriptionPlanUpgradedIntegrationEvent`) e `Ledgers.IntegrationEvents` (ex.: `TransactionCreatedIntegrationEvent`, `BillCreatedIntegrationEvent`, `LedgerCreatedIntegrationEvent`, `PlannedTransactionScheduledIntegrationEvent`).
- **Publicação:** Integration events são publicados **somente** por `IDomainEventHandler<>`, executados pelo ProcessOutboxJob após persistência no outbox. Command handlers **não** publicam integration events diretamente.
- **Fluxo:** Agregado/entidade levanta `DomainEvent` → SaveChanges → Interceptor grava no outbox → ProcessOutboxJob processa → DomainEventHandler publica `IntegrationEvent` via IEventBus.
- **Tenants** emite `TenantCreatedDomainEvent` (com `Plan` via Subscription); `TenantCreatedDomainEventHandler` publica `TenantCreatedIntegrationEvent`; Ledger consome e cria ledger PF (Personal) sempre, PJ (Business) apenas para planos pagos (Pro, Business).
- **Tenants** emite `SubscriptionPlanUpgradedDomainEvent` ao atualizar plano via `Subscription.UpgradePlan`; `SubscriptionPlanUpgradedDomainEventHandler` publica `SubscriptionPlanUpgradedIntegrationEvent`; Ledger consome e cria ledger PJ (Business) quando o plano passa a ser Pro ou Business.
- **Analytics** alimentado por projeções (schema `analytics`) via Integration Events do Ledger — sem leitura de `ledger.*`.

## 5. Outbox / Inbox

- **Outbox:** domain events levantados por agregados/entidades são persistidos na **mesma transação** via `InsertOutboxMessagesInterceptor` ao chamar SaveChanges. O interceptor persiste `trace_parent` e `trace_state` (W3C) de `Activity.Current` para propagar o trace do request HTTP através do fluxo assíncrono. Command handlers **nunca** publicam integration events; apenas persistem estado e disparam domain events.
- **Propagação de trace:** jobs (`ProcessOutboxJob`, `ProcessTenancyOutboxJob`) restauram o contexto W3C do outbox antes de publicar; MassTransit propaga o trace para o consumer. Mensagens legacy (sem `trace_parent`) são processadas normalmente (fallback seguro).
- **Jobs Quartz:** `ProcessOutboxJob` (Ledger, schema `ledger`) e `ProcessTenancyOutboxJob` (Tenants, schema `tenancy`) leem mensagens não processadas, deserializam o domain event, executam `IDomainEventHandler<>` e marcam como processadas. ActivitySource `Finance.OutboxJobs` gera spans para visualização no Jaeger.
- **DomainEventHandler:** é o **único** ponto que publica integration events (`IEventBus.PublishAsync`). Ex.: `TenantCreatedDomainEventHandler`, `LedgerCreatedDomainEventHandler`, `PlannedTransactionScheduledDomainEventHandler`, `BillCreatedDomainEventHandler`, `TransactionCreatedDomainEventHandler`.
- **Tabelas:** `ledger.outbox_messages` (LedgerDbContext) e `tenancy.outbox_messages` (TenancyDbContext).
- **Auditoria:** domain events auditáveis implementam `IInitiatorDomainEvent` (propriedade `InitiatorUserId`); `AuditDomainEventHandler` persiste em `event_log` (schema `common`). Fluxo: entidade levanta evento → SaveChanges → Interceptor grava no outbox → ProcessOutboxJob despacha → AuditDomainEventHandler grava no EventLog.
- **Trilha de segurança:** `SecurityAuditMiddleware` persiste `auth.401` e `auth.403` em `event_log`. `LgpdDataAccessAuditMiddleware` persiste `lgpd.data_access` para acesso a customers, receivables e `/me` (dados sensíveis).
- **Inbox:** MassTransit consumer grava no Inbox; job `ProcessInboxJob`/`ProcessAnalyticsInboxJob` processa; handlers em `IIntegrationEventHandler<>`.

## 6. Configuração

- `appsettings.json` + `appsettings.Development.json` na API.
- `modules.{tenants|ledger|analytics}.json` e `.Development.json` por módulo.
- Carregados via `AddModuleConfiguration(["tenants","ledger","analytics"])`.

## 7. Observabilidade e execução local

- **Serilog:** logs em `appsettings.json`; em Development sink Seq (URL injetada pelo AppHost ou http://finance.seq:80 no docker-compose).
- **OpenTelemetry:** tracing (ASP.NET Core, HttpClient, EF Core, Npgsql, MassTransit, Finance.OutboxJobs) e métricas; export OTLP para Jaeger quando configurado. Trace do request HTTP propaga até o consumer via outbox (`trace_parent`/`trace_state`).
- **AppHost (Aspire):** `src/Hosts/Finance.AppHost` — Aspire 13 com Aspire.AppHost.Sdk; Postgres, PgAdmin, Seq e API com connection strings injetadas automaticamente (sem workload).

## 8. Pontos de atenção (evolução)

- **Migrations:** Tenants, Ledgers, Analytics e Common têm migrations versionadas. `ApplyMigrations()` roda em Development/IntegrationTest.
- **Boundaries:** Analytics isolado; read-model em schema `analytics` alimentado por Integration Events.
- **Layering:** `ICurrentTenant` e `ICurrentUser` em `Finance.Common.Application`; implementações em Infrastructure.
- **Advice:** `HttpAiAdviceProvider` quando `AiProviderBaseUrl` e `AiProviderApiKey` configurados (OpenAI-compatible API); caso contrário usa `StubAiAdviceProvider`.
- **Idempotência:** header `Idempotency-Key` em `POST /transactions` e `POST /transfers/pj-to-pf`; `IIdempotencyService` (Redis) evita execução duplicada.
- **Rate limiting:** `PartitionedRateLimiter` por tenant (header `X-Tenant-Id`); limites por plano: Free 150, Pro 300, Business 600 req/min; `/health` e `/swagger` excluídos; endpoints sensíveis (import, webhooks, advice, tenants, memberships, transfers) com limites mais restritivos; 429 ao exceder.
- **Webhooks:** `POST`/`GET`/`DELETE /webhooks`, `GET /webhooks/{id}/deliveries`, `POST /webhooks/{id}/rotate-secret`; feature `Webhooks` no plano Business; eventos transaction.created, bill.created, ledger.created, tenant.created, planned_transaction.scheduled; assinatura HMAC-SHA256; retries com backoff exponencial.
- **LGPD:** Job `LgpdRetentionJob` (03:00) purga `event_log` antigo (`Lgpd:EventLogRetentionMonths`, padrão 24). Trilha de acesso a dados sensíveis (`lgpd.data_access`). Anonimização: `POST /lgpd/customers/{id}/anonymize` (lgpd:anonymize), `POST /lgpd/users/{userId}/anonymize-profile` (platform-admin).
- **Testes:** ArchitectureTests (NetArchTest) e IntegrationTests (WebApplicationFactory + Testcontainers) em `tests/`.
