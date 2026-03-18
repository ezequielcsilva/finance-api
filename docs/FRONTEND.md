# Integração Frontend — Finance API

Guia para integração do frontend com a API. Atualizado sempre que houver mudanças em endpoints ou contratos.

---

## 1. Base e autenticação

| Item | Valor |
|------|-------|
| **Base URL** | `{origin}/api/v1` (ex.: `https://finance.dev.contaclara.app/api/v1` ou `http://localhost:5000/api/v1`) |
| **Versionamento** | Todas as rotas sob `/api/v1` |
| **Auth** | Bearer JWT no header `Authorization` |
| **OIDC** | Keycloak; client `finance-web` com audience `finance-api` |

### Endpoints sem autenticação

- `POST /auth/register`
- `POST /auth/login`
- `POST /auth/logout`
- `POST /auth/refresh`
- `POST /auth/forgot-password`
- `GET /health`
- `POST /tenancy/billing/webhooks/stripe` — webhook Stripe (chamado pelo Stripe; **sem auth**; segurança via assinatura `Stripe-Signature`)

### Endpoints sem X-Tenant-Id

- `POST /auth/*`
- `POST /me/bootstrap` — retorna `tenantId`; frontend usa para chamadas subsequentes
- `POST /tenants` (platform-admin)
- `GET /dashboard/admin` (platform-admin)
- `POST /lgpd/users/{userId}/anonymize-profile` (platform-admin)
- `POST /tenancy/billing/webhooks/stripe` — webhook não usa tenant header; tenant vem do payload/metadata do Stripe
- `GET /debug/token` (apenas Development)

---

## 2. Headers obrigatórios

| Header | Quando | Descrição |
|--------|--------|-----------|
| `Authorization` | Sempre (exceto auth público e webhook) | `Bearer {access_token}` |
| `X-Tenant-Id` | Maioria dos endpoints | GUID do tenant (retornado em `POST /me/bootstrap`) |
| `Content-Type` | POST/PATCH/PUT | `application/json` |
| `Accept-Language` | Opcional | `pt-BR` ou `en-US` (localização de categorias) |

---

## 3. Fluxo de inicialização (bootstrap)

1. `POST /auth/login` ou OIDC (Angular/React com PKCE) → obter `access_token`
2. `POST /me/bootstrap` (idempotente) → retorna `tenantId`, `plan`, `featureFlags`
3. Para **limites** e período da assinatura: `GET /tenancy/subscription`
4. Em todas as requisições: `Authorization: Bearer {token}` e `X-Tenant-Id: {tenantId}`

### Bootstrap response (`POST /me/bootstrap`)

```json
{
  "tenantId": "22222222-2222-2222-2222-222222222222",
  "plan": "FREE",
  "featureFlags": {
    "Advice": false,
    "Import": false,
    "Webhooks": false,
    "AdvancedProjection": false,
    "BusinessLedger": false,
    "PjReporting": false,
    "Attachments": false,
    "FullPj": false
  }
}
```

Exemplo **BUSINESS_PLUS** (mais flags habilitadas):

```json
{
  "tenantId": "...",
  "plan": "BUSINESS_PLUS",
  "featureFlags": {
    "Advice": true,
    "Import": true,
    "Webhooks": true,
    "AdvancedProjection": true,
    "BusinessLedger": true,
    "PjReporting": true,
    "Attachments": true,
    "FullPj": true
  }
}
```

### Subscription response (`GET /tenancy/subscription`)

Inclui limites e período. Usar para UI gates mais granulares (ex.: mostrar “3/10 contas”).

```json
{
  "planCode": "FREE",
  "planName": "Free",
  "status": 1,
  "currentPeriodStartUtc": null,
  "currentPeriodEndUtc": null,
  "cancelAtPeriodEnd": false,
  "featureFlags": { "...": false },
  "maxAccounts": 3,
  "maxCards": 1,
  "maxTransactionsPerMonth": 50,
  "maxBusinessLedgers": 0,
  "maxBusinessTransactionsPerMonth": 0
}
```

---

## 4. Endpoints por módulo

### Auth (Finance.Api)
- `POST /auth/register` — registra usuário (cria tenant, membership, subscription FREE, ledger PF)
- `POST /auth/login` — login (email, password)
- `POST /auth/logout` — logout
- `POST /auth/refresh` — renova token
- `POST /auth/forgot-password` — recuperação de senha

### Tenancy
- `POST /me/bootstrap` — bootstrap (retorna tenantId, plan, featureFlags)
- `POST /tenancy/billing/checkout/session` — criar sessão checkout (body: PlanCode, SuccessUrl, CancelUrl, CustomerEmail?). Retorna CheckoutUrl. Preço resolvido no backend (anti-fraude).
- `GET /tenancy/subscription` — plano atual, status, período, limites e feature flags (para UI gates)
- `GET /tenancy/plans` — lista planos ativos para upgrade (FREE, PF_PLUS, BUSINESS, BUSINESS_PLUS)
- `GET /tenants` — listar tenants com paginação (?page=1, ?pageSize=50; platform-admin, sem X-Tenant-Id)
- `GET /tenants/{id}` — detalhe do tenant (id, name, subscription com planCode, status, período; platform-admin)
- `POST /tenants` — criar tenant (platform-admin)
- `PATCH /tenants/{id}` — atualizar nome do tenant (body: `{ "name": "..." }`; platform-admin)
- `PATCH /tenants/{tenantId}/subscription` — upgrade plano (platform-admin); body: `{ "plan": "PF_PLUS" | "BUSINESS" | "BUSINESS_PLUS" }`
- `GET /memberships` — listar membros do tenant (requer memberships:manage)
- `POST /memberships` — adicionar membro ao tenant
- `PATCH /memberships/{id}` — atualizar role do membro (body: `{ "role": "tenant-admin" | "tenant-user" }`; requer memberships:manage). Não permite rebaixar o último administrador.
- `DELETE /memberships/{id}` — remover membro do tenant (requer memberships:manage). Não permite remover o último administrador.
- `GET /tenancy/business-entities` — listar empresas PJ
- `GET /tenancy/business-entities/{id}` — detalhe da empresa PJ (id, name, document, isActive, createdAtUtc, updatedAtUtc)
- `POST /tenancy/business-entities` — criar BusinessEntity (PJ) — cria ledger Business em Cash (requer plano BUSINESS ou BUSINESS_PLUS)
- `PATCH /tenancy/business-entities/{id}` — atualizar BusinessEntity
- `POST /webhooks` — criar subscription de webhook
- `GET /webhooks` — listar webhooks
- `GET /webhooks/{id}/deliveries` — entregas de um webhook
- `POST /webhooks/{id}/rotate-secret` — rotacionar secret
- `DELETE /webhooks/{id}` — desativar inscrição de webhook
- `POST /lgpd/users/{userId}/anonymize-profile` — anonimizar perfil (platform-admin)

#### Platform-admin — Catálogo de planos

- `GET /tenancy/admin/plans` — lista todos os planos (incluindo inativos) com entitlements (platform-admin, sem X-Tenant-Id)
- `POST /tenancy/admin/plans` — cria novo plano com entitlements (platform-admin). Body: `{ "code", "name", "isActive", "sortOrder", "stripeProductId?", "stripePriceId?", "entitlements": { "maxPfLedgers", "maxBusinessLedgers", "maxAccounts", "maxCards", ... } }`
- `PATCH /tenancy/admin/plans/{id}` — atualiza `name`, `isActive`, `stripeProductId?` e `stripePriceId?` do plano (platform-admin). Body: `{ "name", "isActive", "stripeProductId?", "stripePriceId?" }`

### Cash
- `GET /cash/ledgers` — listar ledgers
- `GET /cash/ledgers/{id}` — detalhe do ledger (id, name, type, businessEntityId, createdAtUtc)
- `POST /cash/ledgers` — criar ledger
- `PATCH /cash/ledgers/{id}` — atualizar nome do ledger (body: `{ "name": "..." }`)
- `GET /cash/banks` — catálogo de bancos (retorna `id`, `code`, `name`, `logoUrl`, `logoKey`, `brandColor`, `countryCode`, `displayName`; inclui GENERIC como fallback)
- `GET /cash/accounts` — listar contas (?ledgerId, ?includePockets=false) — por padrão exclui contas tipo Pocket
- `GET /cash/accounts/{id}` — detalhe da conta (id, ledgerId, name, accountNumber, bank, agency, accountType, balance, color, icon, currencyCode, isArchived, createdAtUtc)
- `POST /cash/accounts` — criar conta
- `PATCH /cash/accounts/{id}` — atualizar conta (body: name?, accountNumber?, bankId?, agency?, color?, icon?, currencyCode?)
- `DELETE /cash/accounts/{id}` — arquivar conta (soft delete; excluída da listagem padrão)
- `GET /cash/accounts/{id}/transactions` — transações da conta
- `GET /cash/transactions/{id}` — detalhe da transação (id, accountId, amount, description, occurredAtUtc, categoryId, transferGroupId, transferKind, notes, tagIds)
- `POST /cash/transactions` — criar transação
- `POST /cash/transfers/pj-to-pf` — transferência PJ → PF (origem ledger Business; destino ledger Personal)
- `GET /cash/recurring-rules` — listar regras de recorrência (?accountId, ?creditCardId, ?includeInactive)
- `GET /cash/recurring-rules/{id}` — detalhe da regra (id, accountId, creditCardId, amount, description, frequency, startDateUtc, endDateUtc, dayOfWeek, dayOfMonth, monthOfYear, categoryId, notes, isActive, nextOccurrenceUtc)
- `POST /cash/recurring-rules` — criar regra de recorrência. Suporta header `Idempotency-Key` para evitar duplicatas em retry.
- `PATCH /cash/recurring-rules/{id}` — atualizar regra de recorrência
- `DELETE /cash/recurring-rules/{id}` — desativar regra (soft delete)

#### Recorrência (Recurring Rules)

Regras de recorrência criam transações ou charges automaticamente em intervalos configurados. O job roda diariamente às **06:00 UTC** e processa regras cuja `nextOccurrenceUtc` já passou. Períodos fechados (conta) são ignorados. As recorrências entram no cálculo de saldo previsto (dashboard).

**Destino:** exatamente um de `accountId` ou `creditCardId` é obrigatório. Conta → transação em Cash. Cartão → charge em CreditCards. **Cartão:** recorrência sempre mensal, sem data fim (cancelar via DELETE).

**nextOccurrenceUtc:** ao criar/atualizar, o backend calcula assim: se `startDateUtc` está no futuro e é uma ocorrência válida para a regra (ex: weekly com dayOfWeek que bate com o dia do start), então `nextOccurrenceUtc = startDateUtc`; se o start já passou ou não bate, retorna a primeira ocorrência válida após agora. Tudo em UTC. **Validação:** se `startDateUtc` não é compatível com a regra (ex: weekly sexta mas start cai em quarta), retorna 400 com código `RecurringRule.StartDateIncompatibleWithRule`.

**POST /cash/recurring-rules** — criar regra

| Campo | Tipo | Obrigatório | Descrição |
|-------|------|-------------|-----------|
| accountId | Guid? | Sim* | Conta de destino (*obrigatório para recorrência em conta) |
| creditCardId | Guid? | Sim* | Cartão de destino (*obrigatório para recorrência em cartão) |
| amount | decimal | Sim | Valor da transação (positivo=receita, negativo=despesa) |
| description | string | Sim | Descrição da transação |
| frequency | int | Sim | 0=Daily, 1=Weekly, 2=Monthly, 3=Yearly |
| startDateUtc | DateTime | Sim | Data de início (UTC) |
| endDateUtc | DateTime? | Não | Data fim; se null, sem limite |
| dayOfWeek | int? | Weekly | 0=Domingo … 6=Sábado |
| dayOfMonth | int? | Monthly | 1–31 |
| monthOfYear | int? | Yearly | 1–12 |
| categoryId | Guid? | Não | Categoria da transação |
| notes | string? | Não | Observações |

Exemplo conta (mensal, dia 10):

```json
{
  "accountId": "11111111-1111-1111-1111-111111111111",
  "amount": -150.00,
  "description": "Aluguel",
  "frequency": 2,
  "startDateUtc": "2025-03-01T00:00:00Z",
  "endDateUtc": null,
  "dayOfMonth": 10,
  "categoryId": "22222222-2222-2222-2222-222222222222",
  "notes": "Pagamento mensal"
}
```

Exemplo cartão de crédito (mensal, dia 5; `frequency` e `endDateUtc` ignorados para cartão):

```json
{
  "creditCardId": "33333333-3333-3333-3333-333333333333",
  "amount": -99.90,
  "description": "Streaming",
  "frequency": 2,
  "startDateUtc": "2025-03-01T00:00:00Z",
  "dayOfMonth": 5,
  "categoryId": "22222222-2222-2222-2222-222222222222"
}
```

**GET /cash/recurring-rules** — lista regras

Query params: `?accountId={guid}` ou `?creditCardId={guid}` filtra por conta ou cartão; `?includeInactive=true` inclui regras desativadas. Response: array de `RecurringRuleDto` com `id`, `accountId`, `creditCardId`, `amount`, `description`, `frequency`, `startDateUtc`, `endDateUtc`, `dayOfWeek`, `dayOfMonth`, `monthOfYear`, `categoryId`, `notes`, `isActive`, `nextOccurrenceUtc`.

**PATCH /cash/recurring-rules/{id}** — atualizar regra (todos os campos opcionais)

**DELETE /cash/recurring-rules/{id}** — desativa a regra (`isActive=false`); não gera mais transações.

### Taxonomy
- `GET /taxonomy/categories` — listar categorias. **Query `type` obrigatório:** `?type=Income|Expense`. Categorias de saída (Expense) são compartilhadas entre conta e cartão de crédito. Opcional: `?includeArchived=true`. Sem `type` retorna 400.
- `GET /taxonomy/categories/{id}` — detalhe da categoria (id, group, name, type, displayGroup, displayName, isSystem, isArchived)
- `POST /taxonomy/categories` — criar categoria (group, name, type obrigatório: 0=Expense, 1=Income)
- `PATCH /taxonomy/categories/{id}` — atualizar categoria
- `GET /taxonomy/tags` — listar tags
- `GET /taxonomy/tags/{id}` — detalhe da tag (id, name)
- `POST /taxonomy/tags` — criar tag

### Pockets
- `GET /pockets` — listar pockets (?ledgerId)
- `GET /pockets/{id}` — detalhe do pocket (id, ledgerId, accountId, name, description, color, icon, targetAmount, targetDate, isActive, isArchived, balance, createdAtUtc)
- `POST /pockets` — criar pocket
- `GET /pockets/{id}/transactions` — transações do pocket (?from, ?to, ?page, ?pageSize) — mesmo shape que `GET /cash/accounts/{id}/transactions`
- `PATCH /pockets/{id}` — atualizar pocket (name?, description?, color?, icon?, targetAmount?, targetDate?)
- `DELETE /pockets/{id}` — arquivar pocket (soft delete; excluídos da listagem padrão)
- `POST /pockets/{id}/deposit` — depositar no pocket
- `POST /pockets/{id}/withdraw` — sacar do pocket

### CreditCards
- `GET /credit-cards` — listar cartões (?ledgerId). Response inclui `usedBalance` (saldo utilizado) e `availableLimit` (limite − utilizado; null se cartão sem limite).
- `POST /credit-cards` — criar cartão (ledgerId, name, closingDay, dueDay, color?, last4?, network?, currencyCode?, bankId?)
- `GET /credit-cards/{id}` — obter cartão (com `usedBalance` e `availableLimit`)
- `PATCH /credit-cards/{id}` — atualizar cartão
- `POST /credit-cards/{id}/charges` — criar charge (à vista). Valida limite: se o cartão tem `creditLimit`, a compra é recusada quando exceder o limite disponível.
- `POST /credit-cards/{id}/charges/parceled` — criar compra parcelada (totalAmount, installmentCount, description, firstOccurredAtUtc, categoryId?, notes?). Response: `{ installmentGroupId, chargeIds }`. Valida limite disponível antes de criar. Cada parcela entra na fatura do mês correspondente.
- `GET /credit-cards/{id}/statements` — listar faturas com charges
- `GET /credit-cards/{id}/payments` — listar pagamentos do cartão (?from, ?to, ?statementId; default último 2 anos)
- `POST /credit-cards/{id}/payments` — pagar fatura. Body: `{ paymentAccountId, amount, occurredAtUtc, description? }`. O statement (fatura) pago é a **fatura mais antiga em aberto** (saldo `totalCharges - totalPayments > 0`). **Importante:** `amount` deve ser ≤ saldo da fatura (`totalCharges - totalPayments`). Pagamento pode ser parcial: cada `charge` traz `paidAtUtc` (null = em aberto; preenchido quando a fatura tiver pagamento suficiente para cobrir aquele lançamento/parcela). Retorna 202 com `{ eventId }` ou 400 se amount exceder o saldo. Após 202, refaça `GET /credit-cards/{id}/statements` para ver `totalPayments`, `status` da fatura (passa a "Paid" quando totalmente paga) e `paidAtUtc` por charge.

### Imports
- `POST /import/upload` — upload CSV (multipart: file, sourceKey, accountId ou cardId, mappingId?)
- `GET /import/mappings` — listar mapeamentos
- `GET /import/mappings/{id}` — detalhe do mapeamento (id, sourceKey, dateColumn, amountColumn, descriptionColumn, createdAtUtc)
- `POST /import/mappings` — criar mapeamento
- `PATCH /import/mappings/{id}` — atualizar mapeamento
- `GET /import/{jobId}/preview` — prévia do job
- `POST /import/{jobId}/confirm` — confirmar importação

### Attachments
- `POST /cash/transactions/{id}/attachments` — upload anexo em transação (multipart/form-data, campo `file`)
- `GET /cash/transactions/{id}/attachments` — listar anexos da transação
- `POST /credit-cards/charges/{id}/attachments` — upload anexo em charge
- `GET /credit-cards/charges/{id}/attachments` — listar anexos da charge
- `GET /attachments/{id}/download` — download do anexo
- `DELETE /attachments/{id}` — remover anexo

### Reminders
- `POST /cash/transactions/{id}/reminders` — criar lembrete para transação
- `GET /cash/transactions/{id}/reminders` — listar lembretes da transação
- `POST /credit-cards/charges/{id}/reminders` — criar lembrete para charge
- `GET /credit-cards/charges/{id}/reminders` — listar lembretes da charge
- `DELETE /reminders/{id}` — remover lembrete

### Budgets
- `GET /budgets/category-budgets` — orçamentos por categoria de um mês (?year, ?month, ?ledgerId)
- `POST /budgets/category-budgets` — criar orçamento (ledgerId?, categoryId, year, month, amount, currencyCode?, notes?, replicate?)
- `PATCH /budgets/category-budgets/{id}` — atualizar orçamento
- `DELETE /budgets/category-budgets/{id}` — remover orçamento
- `GET /budgets/templates` — listar templates (?ledgerId, ?active)
- `GET /budgets/templates/{id}` — detalhe do template (id, ledgerId, categoryId, amount, currencyCode, recurrenceType, startYear, startMonth, endYear, endMonth, isActive)
- `POST /budgets/templates` — criar template (ledgerId?, categoryId, amount, currencyCode?, recurrenceType, startYear, startMonth, endYear?, endMonth?, isActive?)
- `POST /budgets/templates/{id}/apply` — aplicar template para um ou mais meses
- `POST /budgets/templates/{id}/activate` — ativar template
- `POST /budgets/templates/{id}/deactivate` — desativar template

### Reporting
- `GET /dashboard/summary` — resumo do dashboard
- `GET /dashboard/monthly-summary` — resumo mensal
- `GET /dashboard/by-category` — por categoria (year?, month?, ledgerId?, type=expense|income)
- `GET /dashboard/budget-vs-actual` — orçado vs realizado por categoria (year, month, ledgerId?)
- `GET /dashboard/transactions` — timeline de transações (reais + planejadas). Query: `?accountId`, `?creditCardId`, `?from`, `?to`, `?type=Income|Outcome` (tipo de lançamento), `?categoryId` (filtro por categoria), `?page`, `?pageSize`, `?includePlanned` (default true). Response: `{ items, totalCount, page, pageSize }`; cada item tem `type` (Actual \| CreditCardCharge \| CreditCardPayment \| PlannedRecurring \| PlannedCreditCardBill), `id?`, `occurredAtUtc`, `amount`, `description`, `accountId?`, `creditCardId?`, `sourceRecurringRuleId?`, `categoryId?`, `notes?`, `tagIds`, `transferGroupId?`, `transferKind?` (relevantes quando `type == Actual`, ex.: transferências PJ→PF com "ProLabore"). **Cartão de crédito:** quando `creditCardId` é informado (e `accountId` não), o timeline retorna charges reais, **pagamentos de fatura** (`CreditCardPayment`, amount negativo) e itens planejados (fatura, recorrências). Use `from`/`to` como **ciclo do cartão** (periodStart–periodEnd).
- `GET /dashboard/admin` — dashboard admin (platform-admin)

### Outros
- `GET /metrics/usage` — uso por plano
- `GET /events/recent` — eventos recentes
- `GET /debug/token` — debug de token (Development)

---

## 5. Gating por plano

### UI gates

- **featureFlags:** habilitar/desabilitar seções da UI (ex.: menu Import, Webhooks, Ledger PJ).
- **limits:** mostrar contadores (ex.: "3/10 contas") e desabilitar ações quando limite atingido.
- **Fallback 403:** se o backend retornar 403 com code `plan_limit_exceeded` (ou similar), exibir mensagem de upgrade.

### Features bloqueadas por plano (exemplos)

| Plano | Bloqueios típicos |
|-------|-------------------|
| **FREE** | Import, Webhooks, Ledger PJ, Attachments, projeção avançada, relatórios PJ |
| **PF_PLUS** | Ledger PJ, Full PJ |
| **BUSINESS** | PJ completo (algumas features PJ parcialmente disponíveis) |
| **BUSINESS_PLUS** | Nenhum |

### Fluxo de upgrade

1. Frontend chama `GET /tenancy/plans` → lista planos ativos
2. Usuário escolhe plano → `POST /tenancy/billing/checkout/session` com `PlanCode`, `SuccessUrl`, `CancelUrl`
3. Backend retorna `CheckoutUrl` → redirecionar usuário para Stripe
4. Stripe processa pagamento → webhook `checkout.session.completed` → backend atualiza subscription
5. Frontend redirecionado para SuccessUrl → chamar `POST /me/bootstrap` ou `GET /tenancy/subscription` para obter novo plano e flags

---

## 6. CORS e ambiente

- **Origens permitidas:** `http://localhost:5173`, `http://localhost:3000` (dev); `https://finance.dev.contaclara.app` (prod)
- **Credenciais:** `AllowCredentials` habilitado (cookies/auth stateful)
- Para frontend local contra API remota: configurar `Cors__AllowedOrigins__1=http://localhost:5173` no servidor

---

## 7. Rate limiting

- Free: 150 req/min; PF_PLUS (Pro): 300; Business/BusinessPlus: 600
- Endpoints sensíveis (login, register, import, webhooks, tenants, memberships): limite reduzido
- Resposta 429 ao exceder; cabeçalho `Retry-After` pode ser retornado

---

## 8. OpenAPI / Scalar / Swagger

- Especificação: `GET /openapi/v1.json` (ou `GET /api/openapi/v1.json` em produção quando PathBase=api)
- Scalar API Reference: `GET /scalar` (ou `GET /api/scalar` em produção). Variável `PathBase` na config do deploy define o prefixo.
- Swagger: `GET /swagger` (ou `GET /api/swagger`) redireciona para o Scalar.
