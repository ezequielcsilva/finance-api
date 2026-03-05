# Arquitetura e Operação — Finance API

Documento unificado: arquitetura modular, decisões, deploy e runbook.

---

## 1. Visão geral

- **Stack:** .NET 10, C#, ASP.NET Core, PostgreSQL, Redis, Keycloak, MassTransit, Quartz, Serilog, OpenTelemetry
- **Arquitetura:** Modular Monolith com Vertical Slice por módulo (referência Evently)
- **Padrões:** CQRS (MediatR), Domain Events, Integration Events, Outbox/Inbox, Result

---

## 2. Módulos e boundaries

| Módulo | Propósito | Schemas | APIs principais |
|--------|-----------|---------|-----------------|
| Tenancy | Workspace, membership, subscription, plans, billing, BusinessEntity (PJ) | tenancy.* | /auth/*, /me/bootstrap, /tenancy/subscription, /tenancy/plans, /tenancy/admin/plans, /tenancy/billing/checkout/session, /tenancy/billing/webhooks/stripe, /tenants, /memberships, /tenancy/business-entities |
| Cash | Ledger PF/PJ, contas, transações, recorrência | cash.* | /cash/ledgers, /cash/accounts, /cash/transactions, /cash/recurring-rules, /cash/transfers/pj-to-pf |
| Taxonomy | Categorias e tags (por tipo: Income/Expense — Expense compartilhado entre conta e cartão) | taxonomy.* | /taxonomy/categories, /taxonomy/tags |
| Pockets | Cofrinhos (metadata + idempotência) | pockets.* | /pockets, deposit, withdraw |
| CreditCards | Cartões, faturas, charges, payments, compra parcelada. Cartão expõe usedBalance e availableLimit. | credit_cards.* | /credit-cards/*, /credit-cards/{id}/charges/parceled |
| Imports | Jobs, staging, mapping, dedup | imports.* | /import/upload, /import/mappings (GET/POST/PATCH), /import/{id}/preview, /import/{id}/confirm |
| Attachments | Anexos de transações/charges | attachments.* | /cash/transactions/{id}/attachments, /credit-cards/charges/{id}/attachments, /attachments/{id}/download |
| Reminders | Lembretes | reminders.* | /cash/transactions/{id}/reminders, /credit-cards/charges/{id}/reminders, DELETE /reminders/{id} |
| Budgets | Metas por categoria, recorrência mensal/anual | budgets.* | /budgets/category-budgets, /budgets/templates |
| Reporting | Read models, projeções, budget vs actual, timeline de transações | reporting.* | /dashboard/* |

**Regras:** DbContext próprio por módulo; schema próprio; sem FK física entre schemas; integração por IDs + eventos.

**Budgets (metas por categoria):** Referencia `category_id` (taxonomy) e `ledger_id` (cash) apenas por UUID lógico, via ACL (ICategoryExistenceValidator, ILedgerExistenceValidator).

**Categorias padrão:** Cash usa IDefaultCategoryResolver (ACL implementada por Taxonomy) para associar transações de aporte/resgate de cofrinho e pagamento de fatura às categorias padrão (Aporte em Cofrinho, Resgate de Cofrinho, Pagamento Fatura Cartão). `category_budgets` materializa metas por período (year/month); `budget_templates` define recorrência Monthly/Yearly para replicação. O relatório **meta vs realizado** (`GET /dashboard/budget-vs-actual`) cruza budgets (schema budgets) com transações de despesa (cash) no módulo Reporting; leitura cross-schema permitida.

### Decisões irreversíveis

1. Cartão de crédito não é conta de caixa.
2. Parcelamento vive em CreditCards.Charge. Compras parceladas: `POST /credit-cards/{id}/charges/parceled` cria N charges em uma chamada, com InstallmentGroupId compartilhado; cada parcela entra na fatura do mês correspondente.
3. Dedup de import: SHA-256 determinístico sem tolerância de valor.
4. Pocket só via POST /pockets.
5. Saldo em Cash: on-the-fly (SUM(transactions)).
6. Dashboard: faturas de cartão com vencimento nos próximos 30 dias entram em `TotalCardEstimateNext30Days` e em `ProjectedFreeCash`.

### Fluxos cross-module

- `CreditCards.PaymentCreated`: Handler persiste Payment e atualiza Statement.TotalPayments; em seguida publica integration event; Cash cria débito em paymentAccountId
- `Pockets.DepositRequested` / `WithdrawRequested` → Cash cria par de transações (transferGroupId)
- `Imports.Confirmed` → Cash ou CreditCards conforme destino
- **Billing:** Webhook Stripe → Tenancy atualiza subscription (stripe_customer_id, stripe_subscription_id, períodos, plan_id, status)
- **Upgrade:** Frontend chama checkout → Stripe → webhook checkout.session.completed → subscription atualizada → bootstrap/subscription refletem novo plano

---

## 3. Estrutura e camadas

```
src/
  API/Finance.Api              # Host único
  Common/                      # Domain, Application, Infrastructure, Presentation
  Modules/
    Tenancy/
    Cash/
    Taxonomy/
    Pockets/
    CreditCards/
    ...
```

- **Domain:** entidades, domain events; zero dependência de outros projetos.
- **Application:** Vertical slices por feature (ex.: `Tenants/CreateTenant`, `Ledgers/CreateLedger`). Cada slice contém Command/Query, Handler, DTOs e o DomainEventHandler da feature (ex.: `TenantCreatedDomainEventHandler` em `Tenants/CreateTenant`). Interfaces compartilhadas em `Abstractions/Data`, `Abstractions/Webhooks` etc.; não depende de Infrastructure.
- **Domain (Tenancy):** Organizado em vertical slice por agregado: `Tenants/`, `Memberships/`, `Subscriptions/`, `Plans/`, `BusinessEntities/`, `Webhooks/`, `UserProfiles/`, `Billing/`. Cada pasta contém entidade, domain events e value objects daquele agregado.
- **Infrastructure:** DbContext, jobs Outbox/Inbox, Add{Nome}Module.
- **Presentation:** IEndpoint, IIntegrationEventHandler.
- **IntegrationEvents:** contratos DTO; comunicação entre módulos via eventos.

---

## 4. Outbox e Inbox

- **Outbox:** domain events persistem na mesma transação; ProcessOutboxJob despacha para IDomainEventHandler; handler publica IntegrationEvent quando cruza módulo.
- **Inbox:** MassTransit → consumer grava no Inbox; ProcessInboxJob processa IIntegrationEventHandler.
- **Recorrência (Cash + CreditCards):** ProcessRecurringRulesJob roda diariamente às 06:00 UTC; processa regras vencidas (nextOccurrenceUtc ≤ now). Regras de conta criam transações (Cash); regras de cartão criam charges (CreditCards). Períodos fechados são ignorados. As recorrências (conta e cartão) entram no cálculo de saldo previsto (dashboard). Exatamente um de accountId ou creditCardId é obrigatório por regra. **nextOccurrenceUtc** respeita startDateUtc quando start está no futuro e é ocorrência válida; caso contrário usa primeira ocorrência válida após now. POST recurring suporta header Idempotency-Key (Redis) para evitar duplicatas em retry.
- **Timeline de transações (Reporting):** `GET /dashboard/transactions` retorna transações reais (Cash) ou charges + pagamentos do cartão (quando `creditCardId` informado sem `accountId`) + planejadas (recorrências e faturas). Filtro por cartão: `from`/`to` representam o **ciclo da fatura** (periodStart–periodEnd). Comunicação via contratos em Cash.IntegrationEvents e CreditCards.IntegrationEvents (ex.: `ICreditCardChargeReader`). **Anti-duplicação:** ocorrências planejadas de recorrência só entram quando `occurrence >= rule.NextOccurrenceUtc`; ao processar uma data, o job chama `AdvanceNextOccurrence()` e a data deixa de aparecer como planejada.
- **Regra:** Command handlers nunca publicam integration events; apenas DomainEventHandlers.
- **Vertical slice:** DomainEventHandlers ficam na mesma feature que dispara o evento (ex.: `TenantCreatedDomainEventHandler` em `Tenants/CreateTenant`, `LedgerCreatedDomainEventHandler` em `Ledgers/CreateLedger`). Interfaces compartilhadas em `Abstractions/` (Data, Webhooks).

---

## 5. Multi-tenancy, auth e RBAC

### Header e roles

- **Header:** X-Tenant-Id obrigatório na maioria dos endpoints (exceto auth, health, bootstrap, billing webhook, platform-admin).
- **Roles:** `platform-admin`, `tenant-admin`, `tenant-user`.
- **RBAC:** Permissions (memberships:manage, periods:close, lgpd:anonymize).

### RBAC detalhado

| Role | Escopo | Onde é exigido |
|------|--------|----------------|
| **platform-admin** | Global, sem tenant | `GET /tenants`, `POST /tenants`, `PATCH /tenants/{id}/subscription`, `GET /dashboard/admin`, `POST /lgpd/users/{userId}/anonymize-profile`. Bypass de feature flags e limites. |
| **tenant-admin** | Dentro do tenant | Gestão de memberships, períodos, configurações do workspace. |
| **tenant-user** | Dentro do tenant | Acesso operacional (ledgers, contas, transações, etc.). |

- **Platform-admin:** Criação de tenants, upgrade manual de assinatura (PATCH subscription), dashboard admin, LGPD, gestão de planos (`GET/POST/PATCH /tenancy/admin/plans`).
- **Tenant-user:** Pode listar planos ativos (`GET /tenancy/plans`), iniciar checkout Stripe (`POST /tenancy/billing/checkout/session`), obter subscription e bootstrap.

### Planos e entitlements

- **Planos:** FREE, PF_PLUS, BUSINESS, BUSINESS_PLUS (tabelas `tenancy.plans`, `tenancy.plan_entitlements`).
- **Fonte da verdade da assinatura:** Webhook Stripe. Mudança efetiva vem do Stripe; PATCH manual é para cenários platform-admin (ex.: concessão, testes).
- **Cadastro:** usuário entra automaticamente no FREE e recebe ledger PF default.
- **IEntitlementsProvider:** fornece limites e feature flags a partir do plano. Módulos aplicam enforcement ao criar account, card, ledger, transaction, etc.
- **Erro de limite:** 403 com `ProblemDetails`; code padronizado `plan_limit_exceeded` (ou equivalente) quando o plano exceder limite (ex.: max_accounts, max_cards, max_pf_ledgers).

### Billing

- **Abstrações:** `IBillingCheckoutService` + `IBillingWebhookHandler` (implementação Stripe; fácil trocar por Mercado Pago etc. no DI).
- **Checkout:** backend resolve preço via `planCode -> stripePriceId` (anti-fraude). Frontend nunca envia preço.
- Keycloak OIDC; registro cria Tenant, Membership, Subscription (Free) e ledger Personal (PF). Ledgers PJ são criados via BusinessEntity (planos BUSINESS/BUSINESS_PLUS).

---

## 6. Deploy e operação

### Deploy na VM

```bash
cp deploy/env/apps.env.example deploy/env/apps.env
vi deploy/env/apps.env
./deploy/scripts/vm-up-apps.sh
```

Entrada: `https://finance.dev.contaclara.app/api`. Para expor porta na LAN: `PUBLISH_API_PORT=true ./deploy/scripts/vm-up-apps.sh`.

### Operação básica

```bash
./deploy/scripts/vm-up-apps.sh
./deploy/scripts/vm-logs.sh finance-api
./deploy/scripts/vm-logs.sh finance-worker
./deploy/scripts/vm-down-apps.sh
```

### Rollback

Edite `deploy/env/apps.env`, ajuste `GHCR_API_IMAGE` e `GHCR_WORKER_IMAGE` para tag anterior; rode `./deploy/scripts/vm-pull-and-restart.sh`.

### Debug local contra infra

```bash
INFRA_HOST=192.168.1.32 ./deploy/scripts/local-run-against-infra-vm.sh
```

Ou crie `.env.local-infra`, exporte e rode a API.

### Testes e validação de DDL

- **Testes:** `tests/Finance.ArchitectureTests`, `tests/Finance.IntegrationTests`, `src/Modules/*/Finance.Modules.*.UnitTests`
- **DDL esperado:** `docs/DDL_EXPECTED.sql` — baseline de referência para validação de schema
- **Relatórios:** `docs/DDL_DIFF_REPORT.md` (gerado por `DdlComparisonTests`), `docs/TEST_GAPS_REPORT.md`
- **Validações:** sem FK cross-schema; schemas por módulo; constraints conforme plano

### Pockets deposit/withdraw em testes

Deposit e withdraw retornam 202 Accepted (assíncrono via Inbox). Em integração, o `BaseIntegrationTest.ProcessCashInboxAsync()` processa o inbox do Cash de forma síncrona, permitindo validar o fluxo end-to-end (saldo das contas após transferência).

### Cloudflare Tunnel (exposição pública sem abrir portas)

O app pode ser exposto via **Cloudflare Tunnel** (cloudflared), sem abrir portas 80/443 no roteador. Fluxo: Internet → Cloudflare → cloudflared (Docker) → Caddy → app.

- **Compose:** `deploy/compose/docker-compose.cloudflared.yml`
- **Guia completo:** `deploy/docs/CLOUDFLARE_TUNNEL.md`
- **Subir:** `./deploy/scripts/vm-up-cloudflared.sh` (com `CLOUDFLARE_TUNNEL_TOKEN` em `apps.env`)

### Troubleshooting rápido

- **API não sobe:** validar `ConnectionStrings__Database`
- **Erro auth:** validar `Authentication__MetadataAddress`, `Authentication__JwksUriOverride` (se Keycloak na infra-vm) e `Keycloak__Authority`
- **502/401 persistente (Caddy + Keycloak):** ver `deploy/docs/TROUBLESHOOTING_502_401.md`
- **CORS (frontend local):** adicione `Cors__AllowedOrigins__1=http://localhost:5173` em apps.env
- **API não responde pela URL:** verificar containers, UFW (80/443), Caddy/proxy, cloudflared (se usar Tunnel)
- **Jaeger sem traces:** `OTEL_EXPORTER_OTLP_ENDPOINT` com IP explícito; Jaeger com `COLLECTOR_OTLP_ENABLED=true` e porta 4317
