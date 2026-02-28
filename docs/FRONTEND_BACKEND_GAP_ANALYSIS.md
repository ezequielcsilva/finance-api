# ROADMAP de Evolução — Finance API

**Documento:** Roadmap técnico de implementação e lançamento da API  
**Versão:** 1.30  
**Data:** 2026-02-26  
**Objetivo:** Guiar a evolução contínua do produto (backend + integração frontend), reduzindo risco de lançamento e acelerando adoção em produção.

---

## 1. Resumo executivo

O frontend (finance-app) possui 18 telas principais, sendo 12 do protótipo base e 6 extras (Clientes, Produtos, Vendas, Parcelas, Orçamentos, Importação). A API (finance-api) cobre bem o fluxo core (auth, ledgers, contas, transações, categorias, bills, metas, transfer plans, receivables). **Na v1.1–v1.10 foram implementados:** CRUD completo de Clientes (`GET`/`PATCH`/`DELETE`), PATCH/DELETE de Ledgers, Accounts, Bills, Transfer Plans e Goals, `DELETE` de Transactions, endpoints de CategoryBudget (orçamentos) e InstallmentPlan (parcelas), **Importação** completa (upload, parser OFX/CSV, mapeamento colunas, categorização padrão), **Módulo Products** (CRUD: SKU, preço, estoque, categoria) e **Módulo Sales** (`POST`/`GET /sales`, baixa estoque, vínculo receivable a prazo). **Fase 4 (v1.10):** Idempotência, versionamento de API (`/api/v1`), auditoria via Domain Events + Outbox, provider HTTP real para Advice, **métricas de negócio** (`GET /api/v1/metrics/usage`) e **rate limiting** por tenant/plano (Free: 150, Pro: 300, Business: 600 req/min). **Próximo passo:** Fase 7 — Lançamento e crescimento do produto.

---

## 2. Matriz de cobertura funcional

> Nota: na matriz abaixo os paths são apresentados sem prefixo por legibilidade.
> Em ambiente real, as rotas são servidas sob `/api/v1`.

| Módulo / Tela | Funcionalidade | Endpoint API | Status |
|---------------|----------------|--------------|--------|
| **Login / Auth** | Login OIDC | Keycloak externo | OK |
| | Bootstrap pós-login | `POST /me/bootstrap` | OK |
| | Multi-tenant header | `X-Tenant-Id` | OK |
| **Cadastro** | Fluxo bootstrap | `POST /me/bootstrap` | OK |
| **Dashboard** | Resumo tenant | `GET /dashboard/summary` | OK (BurnRate/TotalCardEstimate=0) |
| **Contas** | Listar contas | `GET /accounts` | OK |
| | Listar catálogo de bancos | `GET /banks` | OK |
| | Criar conta corrente | `POST /accounts` | OK |
| | Criar cartão | `POST /accounts` (accountType=1) | OK |
| | Editar conta | `PATCH /accounts/{id}` | OK |
| | Excluir conta | `DELETE /accounts/{id}` | OK |
| **Conta Detalhe** | Transações da conta | `GET /accounts/{id}/transactions` | OK |
| **Ledgers** | Listar | `GET /ledgers` | OK |
| | Criar | `POST /ledgers` | OK |
| | Editar | `PATCH /ledgers/{id}` | OK |
| | Excluir | `DELETE /ledgers/{id}` | OK |
| **Lançamentos** | Registrar transação | `POST /transactions` | OK |
| | Reclassificar categoria | `PUT /transactions/{id}/category` | OK |
| | Listar (por conta) | `GET /accounts/{id}/transactions` | OK |
| **Transferência** | PJ → PF | `POST /transfers/pj-to-pf` | OK |
| **Pagamento Cartão** | Pagar cartão | `POST /credit-cards/{id}/payments` | OK |
| **Categorias** | Listar | `GET /categories` | OK |
| | Criar | `POST /categories` | OK |
| | Atualizar | `PATCH /categories/{id}` | OK |
| **Contas a Pagar** | Listar bills | `GET /bills` | OK |
| | Criar bill | `POST /bills` | OK |
| | Editar / Excluir | `PATCH /bills/{id}`, `DELETE /bills/{id}` | OK |
| **Metas** | Listar | `GET /goals` | OK |
| | Criar | `POST /goals` | OK |
| | Atualizar | `PATCH /goals/{id}` | OK |
| | Excluir | `DELETE /goals/{id}` | OK |
| **Planejamento** | Transfer plans | `GET` / `POST /transfer-plans` | OK |
| | Editar / Excluir | `PATCH /transfer-plans/{id}`, `DELETE /transfer-plans/{id}` | OK |
| | Planned transactions | `GET` / `POST .../generate-month` | OK |
| **Alertas** | Listar | `GET /alerts` | OK |
| **Advice (IA)** | Gerar dica | `POST /advice/generate` | OK (stub) |
| **Recebíveis** | Listar | `GET /receivables` | OK |
| | Criar | `POST /receivables` | OK |
| | Cancelar | `POST /receivables/{id}/cancel` | OK |
| | Aplicar pagamento | `POST /receivables/{id}/payments` | OK |
| | Aging | `GET /receivables/aging` | OK |
| **Clientes** | Listar | `GET /customers` | OK |
| | Criar | `POST /customers` | OK |
| | Editar / Excluir | `PATCH /customers/{id}`, `DELETE /customers/{id}` | OK |
| **Produtos** | CRUD completo | `GET`/`POST`/`PATCH`/`DELETE /products` | OK |
| **Vendas** | Registro de vendas | `POST /sales`, `GET /sales` | OK |
| **Parcelas** | Listar parcelas | `GET /installment-plans` (com totalSettledAmount, remainingBalance, settledInstallmentCount) | OK |
| | Editar plano | `PATCH /installment-plans/{id}` — regenera parcelas planejadas automaticamente | OK |
| | Quitar parcela / amortização extraordinária | `POST /installment-plans/{id}/settlements` (installmentNumber opcional) | OK |
| **Orçamentos** | CRUD orçamentos | `GET /category-budgets`, `POST`, `PATCH /category-budgets/{id}` | OK |
| **Importação** | Upload OFX/CSV + processamento inicial | `POST /import/upload` | OK (mapeamento colunas + categorização opcional v1.8) |
| **Admin** | Dashboard admin | `GET /dashboard/admin` | OK (placeholder) |
| | Criar tenant | `POST /tenants` | OK |
| | Criar membership | `POST /memberships` | OK |
| **Métricas** | Uso por plano | `GET /api/v1/metrics/usage` | OK (v1.10) |
| **LGPD** | Anonimização | `POST /api/v1/lgpd/customers/{id}/anonymize`, `POST /api/v1/lgpd/users/{userId}/anonymize-profile` | OK (v1.22) |
| **Exportação** | CSV transações | `GET /api/v1/export/transactions` | OK (v1.13) |
| **Centros de custo** | CRUD cost centers | `GET`/`POST`/`PATCH /api/v1/cost-centers` | OK (v1.14) |
| **Reconciliação** | Listar divergências | `GET /api/v1/reconciliation/discrepancies` | OK (v1.15) |
| **Fechamento** | Close/reopen período | `POST .../periods/{year}/{month}/close`, `/reopen` | OK (v1.13) |
| **Webhooks** | CRUD inscrições + deliveries | `POST`/`GET`/`DELETE /api/v1/webhooks`, `GET /api/v1/webhooks/{id}/deliveries`, `POST .../rotate-secret` | OK (v1.17) |
| **Planos** | Comparação | — | Sem endpoint (configuração) |

---

## 3. Lacunas críticas por domínio

### 3.1 Clientes (Receivables) ✅ Implementado v1.1

| Lacuna | Impacto | Status |
|--------|---------|--------|
| `GET /customers` | Tela Clientes; fluxo de criar receivable | OK |
| `PATCH /customers/{id}` | Edição de cliente | OK |
| `DELETE /customers/{id}` | Exclusão (falha se houver receivables) | OK |

### 3.2 Produtos e estoque ✅ Implementado v1.5

| Lacuna | Impacto | Status |
|--------|---------|--------|
| Módulo Products completo | Tela Produtos | OK |
| CRUD produtos (SKU, preço, estoque, categoria) | `GET`/`POST`/`PATCH`/`DELETE /products` | OK |
| Gestão de fornecedores (mock `mockSuppliers`) | Tela Produtos referencia | Pendente |

### 3.3 Vendas ✅ Implementado v1.6

| Lacuna | Impacto | Status |
|--------|---------|--------|
| Módulo Sales completo | Tela Vendas | OK |
| Registro de venda com itens (produtos) | `POST /sales` com items | OK |
| Baixa automática de estoque | Handler reduz stock ao registrar | OK |
| Vínculo com recebíveis (a prazo) | PaymentType=1 cria receivable via CreateReceivableCommand | OK |

### 3.4 Parcelas ✅ Implementado v1.1

| Lacuna | Impacto | Status |
|--------|---------|--------|
| `GET /installment-plans` | Listar planos de parcelamento (com `kind`) | OK |
| `POST /installment-plans` | Criar plano de parcelamento (`CreditCardPurchase`/`DebtFinancing`) | OK |
| `PATCH /installment-plans/{id}` | Atualizar plano (description, categoryId, totalAmount, installmentCount, purchaseDate, firstInstallmentDate) | OK |
| `POST /installment-plans/{id}/settlements` (quitar) | Registrar quitação de parcela | OK |
| `POST /installment-plans/{id}/generate-planned-transactions` | Gerar planned transactions para um plano já existente (ex.: criado antes da geração automática) | OK |

**Importante**: PurchaseDate e FirstInstallmentDate são opcionais; o backend preenche automaticamente se omitidos (PurchaseDate = hoje; FirstInstallmentDate para cartão calculada por ClosingDay/DueDay). Ao criar um plano (`POST /installment-plans`), a entidade dispara `InstallmentPlanCreatedDomainEvent`; o outbox/Worker gera as `planned_transactions` de todas as parcelas (`sourceType = InstallmentPlan`). Ao editar um plano (`PATCH /installment-plans/{id}`), a entidade dispara `InstallmentPlanUpdatedDomainEvent`; o outbox/Worker processa e o handler remove parcelas planejadas pendentes e as recria conforme o plano atualizado (alterações em totalAmount, installmentCount, purchaseDate, firstInstallmentDate refletem nas parcelas). Parcelas alimentam lançamentos, dashboard e limite do cartão; podem ser executadas em transações reais.

### 3.5 Orçamentos ✅ Implementado v1.1

| Lacuna | Impacto | Status |
|--------|---------|--------|
| `GET /category-budgets?year=&month=` | Listar orçamentos por período | OK |
| `POST /category-budgets` | Criar orçamento por categoria | OK |
| `PATCH /category-budgets/{id}` | Atualizar valor planejado | OK |

### 3.6 Importação ✅ Implementado v1.8

| Lacuna | Impacto | Status |
|--------|---------|--------|
| `POST /import/upload` (OFX/CSV) | Upload inicial para desbloquear UI | OK |
| Gate por feature flag `Import` | Controle por plano (Business) | OK |
| Parser CSV | Conversão para lançamentos (headers date/amount/description) | OK |
| Parser OFX | OFX 1.x (SGML) e 2.x (XML) — STMTTRN, DTPOSTED, TRNAMT, NAME, MEMO | OK |
| Job assíncrono de importação | Fila in-memory + hosted service | OK |
| Mapeamento colunas | dateColumn, amountColumn, descriptionColumn opcionais no form (CSV) | OK (v1.8) |
| Categorização | categoryId opcional — categoria padrão para todos os lançamentos do import | OK (v1.8) |

### 3.7 CRUD incompleto (recursos existentes) ✅ Implementado v1.1

| Recurso | Falta | Status |
|---------|-------|--------|
| Ledgers | `PATCH`, `DELETE` | OK |
| Accounts | `PATCH`, `DELETE` | OK |
| Bills | `PATCH`, `DELETE` | OK |
| Transfer Plans | `PATCH`, `DELETE` | OK |
| Goals | `DELETE` | OK |
| Transactions | `DELETE` (hard delete, com possibilidade de soft delete futura) | OK |

---

## 4. Features esquecidas / antecipação

Requisitos que normalmente são negligenciados em protótipos e devem ser considerados no backlog:

| Feature | Descrição | Prioridade |
|---------|-----------|------------|
| Auditoria | Trilha de alterações em operações financeiras (quem, quando, o quê) | Alta ✅ v1.9 |
| Idempotência | Chave idempotente em `POST /transactions`, `POST /transfers/pj-to-pf` | Alta ✅ v1.9 |
| Reconciliação | Job de reconciliação de importação vs extrato | Média ✅ v1.15 |
| Métricas de negócio | Contadores por plano (ex.: transações/mês), exposição via API | Média ✅ v1.10 |
| Versionamento de API | `/v1/...` ou header `X-Api-Version` para evolução | Média ✅ v1.9 |
| Rate limiting | Proteção por tenant/plano | Baixa ✅ v1.10 |
| Webhooks | Notificações para integrações (plano Business) | Baixa ✅ v1.17 |

---

## 5. Roadmap priorizado

### Fase 1 — MVP de Integração (encerrar protótipo base)

**Objetivo:** Integrar frontend com o que já existe na API, sem novas features backend.

- [ ] Documentar contratos e diferenças de tipo (DTO vs mock)
- [ ] Ajustar frontend para usar API real (auth, tenant, dashboard, contas, transações, etc.)
- [ ] Tratar lacunas conhecidas no frontend (BurnRate=0, TotalCardEstimate=0)
- [x] Implementar `GET /customers` para desbloquear fluxo de receivables

**Critérios de aceite:** Fluxo Login → Dashboard → Contas → Lançamentos → Transferência funcionando contra API real.

### Fase 2 — Completar CRUD e telas extras core ✅ Implementado v1.1

**Objetivo:** Suportar edição/exclusão e módulos de Clientes/Receivables completos.

- [x] `GET /customers`, `PATCH /customers/{id}`, `DELETE /customers/{id}`
- [x] `PATCH /ledgers/{id}`, `PATCH /accounts/{id}`, `PATCH /bills/{id}`
- [x] `DELETE` em ledgers, accounts, bills, transfer plans, goals (regras de cascata implementadas)
- [x] Endpoints para `CategoryBudget` (orçamentos por categoria)
- [x] Endpoints para `InstallmentPlan` e `InstallmentSettlement` (parcelas)

**Critérios de aceite:** Telas Clientes, Parcelas e Orçamentos integradas.

### Fase 3 — Expansão comercial (Produtos, Vendas, Importação) ✅ Implementado v1.8

**Objetivo:** Ativar telas Produtos, Vendas e Importação.

- [x] Módulo Products (CRUD produto, estoque, categorias de produto)
- [x] Módulo Sales (venda com itens, baixa estoque, vínculo receivable)
- [x] Módulo Import (mapeamento colunas + categorização padrão)
- [x] Feature flag `Import` operacional
- [x] Pipeline de Import (fila assíncrona + parser CSV + parser OFX)

**Critérios de aceite:** Produtos, Vendas e Importação funcionais conforme protótipo.

### Fase 4 — Hardening ✅ v1.10

**Objetivo:** Produção-ready.

- [x] Auditoria em operações financeiras críticas (Domain Events → Outbox → `AuditDomainEventHandler` → EventLog)
- [x] Idempotência em transações e transferências (header `Idempotency-Key`, cache Redis)
- [x] Provider HTTP real para Advice (`HttpAiAdviceProvider` quando `AiProviderBaseUrl`/`AiProviderApiKey` configurados)
- [x] Versionamento de API (prefixo `/api/v1` em todas as rotas)
- [x] Métricas de negócio (`GET /api/v1/metrics/usage` — transações/mês por plano, percentual usado)
- [x] Rate limiting por tenant/plano (Free: 150, Pro: 300, Business: 600 req/min; `/health` e `/swagger` excluídos)

### Fase 5 — Funcionalidades ausentes e importantes (Operação e Escala)

**Objetivo:** Reduzir risco de regressão, melhorar confiabilidade e preparar integrações externas.

- [x] Testes de integração críticos (base: auth fake, seed tenant, health, ledgers autenticado, sem tenant→403) ✅ v1.14
- [x] Testes de contrato de API (validação de paths OpenAPI usados pelo frontend) ✅ v1.16
- [x] Reconciliação financeira (job para comparar importações com lançamentos/contas e sinalizar divergências) ✅ v1.15
- [x] Webhooks para integrações (eventos-chave, retries com backoff, assinatura HMAC, trilha de entrega) ✅ v1.17
- [x] Observabilidade operacional (dashboards/alertas para 5xx, 429, falhas de outbox/inbox e backlog de import) ✅ v1.18
- [x] Segurança operacional (rate limiting por endpoint sensível, auditoria de 401/403, rotação de credenciais) ✅ v1.19

**Critérios de aceite:** pipeline de testes cobrindo fluxos críticos, alertas ativos em produção e integrações externas suportadas por webhooks auditáveis.

### Fase 6 — Governança financeira e escala enterprise

**Objetivo:** elevar maturidade do produto para operação corporativa com rastreabilidade, fechamento contábil e controle granular.

- [x] Fechamento mensal por ledger (lock de período, reabertura controlada e trilha de auditoria) ✅ v1.13
- [x] Conciliação automática assistida (regras de matching + fila de pendências + aprovação manual) ✅ v1.20
- [x] Permissões granulares por recurso/ação (RBAC fino além de `tenant-admin` e `tenant-user`) ✅ v1.21
- [x] Centros de custo e tags (classificação transversal para relatórios e orçamento) ✅ v1.14
- [x] Exportação fiscal/contábil (CSV/Excel padronizado + endpoint para integração ERP) ✅ v1.13
- [x] LGPD e governança de dados (retenção, anonimização e trilha de acesso a dados sensíveis) ✅ v1.22

**Critérios de aceite:** períodos fechados não aceitam mutação sem reabertura auditada, reconciliação cobre casos comuns com revisão humana, e relatórios/exportações suportam operação contábil sem planilhas manuais extras.

### Fase 7 — Lançamento e crescimento (Go-Live + Product-Led Growth)

**Objetivo:** maximizar sucesso de lançamento, reduzir churn inicial e preparar o produto para escalar com previsibilidade.

- [ ] Observabilidade orientada a negócio (funil: bootstrap → primeiro ledger → primeira transação → retenção D7/D30 por tenant/plano)
- [ ] SLOs e operação 24x7 (latência p95, erro 5xx, disponibilidade e runbooks de incidente)
- [ ] Resiliência de dados (política de backup/restore testada com drill periódico e RPO/RTO definidos)
- [ ] Billing e monetização (integração de assinatura/cobrança, upgrade/downgrade, trilha de eventos financeiros de plano)
- [ ] Onboarding guiado por contexto (checklist de ativação por tenant com endpoints de progresso)
- [ ] Segurança de lançamento (threat modeling, hardening de segredos, revisão de permissões e trilha anti-fraude)

**Critérios de aceite:** métricas de adoção ativas em produção, SLOs monitorados com alertas acionáveis, recuperação validada por drill real e fluxo de monetização operando ponta a ponta.

---

## 6. Critérios de aceite e riscos

| Item | Critérios de aceite | Riscos técnicos | Status |
|------|---------------------|-----------------|--------|
| GET /customers | Retorna lista de clientes do tenant | Baixo | OK |
| CategoryBudget endpoints | CRUD por tenant/category/year/month | Conflito com Goals (conceito similar) | OK |
| InstallmentPlan endpoints | Integração com Transaction (baixa automática) | Regras de quitação antecipada e desconto | OK (CRUD; quitação cria Transaction; por parcela + extraordinária) |
| Import | Upload, parser OFX/CSV, mapeamento colunas, categorização | Formato OFX varia por banco | OK |
| Products/Sales | CRUD Products e Sales OK | Transações atômicas complexas | OK |

---

## 7. Changelog de implementação

### v1.30 (2026-02-26)
- **Alinhamento saldo, planejado e parcelamentos:**
  - **Saldo e projeção:** `GET /accounts` retorna `balance` (efetivado) e `balanceProjected` (efetivado + impacto de planejados em 30d). Snapshot financeiro expõe `totalBalance`, `totalBalanceProjected` e `plannedIncomes30d`.
  - **Quitação mista:** `POST /installment-plans/{id}/settlements` aceita `installmentNumber` opcional — omitido = amortização extraordinária; informado = quitação por parcela (parcial ou total). Entidade `InstallmentSettlement` com `settlement_kind` (ByInstallment, Extraordinary) e `installment_number`.
  - **Progresso de parcelas:** `GET /installment-plans` retorna `totalSettledAmount`, `remainingBalance` e `settledInstallmentCount`.
  - **Planejado x efetivado:** `GET /planned-transactions` inclui `linkedAmount`, `linkedOccurredAt`, `amountVariance` e `dateVarianceDays` quando status = Posted.
  - **GenerateMonth:** considera planos quitados e saldo remanescente; não gera planejados para planos totalmente quitados.

### v1.23 (2026-02-23)
- **Roadmap:** documento reposicionado como roadmap oficial do produto.
- **Nova fase adicionada:** **Fase 7 — Lançamento e crescimento (Go-Live + Product-Led Growth)** com foco em adoção, SLOs, resiliência, monetização, onboarding e segurança de lançamento.

### v1.22 (2026-02-23)
- **Fase 6 — LGPD e governança de dados:**
  - **Retenção:** Job Quartz diário (03:00) purga `event_log` com mais de X meses. Configurável via `Lgpd:EventLogRetentionMonths` (padrão 24).
  - **Trilha de acesso:** `LgpdDataAccessAuditMiddleware` registra em `event_log` (event_type `lgpd.data_access`) quando há acesso bem-sucedido a dados sensíveis: `/api/v1/customers`, `/api/v1/receivables` e `/api/v1/me`.
  - **Anonimização:** `POST /api/v1/lgpd/customers/{id}/anonymize` (Customer.Name → "Cliente anonimizado"; requer `lgpd:anonymize`). `POST /api/v1/lgpd/users/{userId}/anonymize-profile` (UserProfile.Email → null; platform-admin).
  - **Permissão:** `lgpd:anonymize` em tenant-admin e platform-admin.

### v1.21 (2026-02-23)
- **Fase 6 — Permissões granulares (RBAC):**
  - **Modelo de permissões:** `Permissions` em `Finance.Common.Application` (ex.: `ledgers:read`, `ledgers:create`, `memberships:manage`, `periods:close`, `periods:reopen`). `TenantUserPermissions` exclui `MembershipsManage`, `PeriodsClose`, `PeriodsReopen` do tenant-user.
  - **Infraestrutura:** `IPermissionChecker`, `PermissionChecker`, `PermissionRequirement` e `PermissionAuthorizationHandler` para policies baseadas em permissão. Políticas registradas em `AuthenticationExtensions`.
  - **Endpoints migrados:** `CreateMembership` → `memberships:manage`, `CloseLedgerPeriod` e `ReopenLedgerPeriod` → `periods:close` e `periods:reopen`.
  - **Fluxo:** platform-admin e tenant-admin têm todas as permissões; tenant-user apenas operacionais.

### v1.20 (2026-02-23)
- **Fase 6 — Conciliação automática assistida:**
  - **Regras de matching no import:** Antes de criar cada transação, verifica se já existe com mesma conta, data, valor e descrição. Evita duplicatas ao reimportar o mesmo extrato. Logs incluem Created e Skipped (duplicate).
  - **Método:** `ITransactionRepository.ExistsMatchingAsync` — exclui transferências e estornos.
  - **Aprovação manual:** `PATCH /api/v1/reconciliation/discrepancies/{id}` com body `{ "status": "Reviewed" | "Resolved" }` — permite marcar discrepâncias após revisão humana. Apenas Pending pode ser atualizado.

### v1.19 (2026-02-23)
- **Fase 5 — Segurança operacional:**
  - **Rate limiting por endpoint sensível:** Limites mais restritivos (5 req/min anônimos, 10 req/min autenticados) para import/upload, webhooks (POST/PATCH), advice/generate, tenants, memberships, transfers/pj-to-pf.
  - **Auditoria de 401/403:** `SecurityAuditMiddleware` persiste em `event_log` (event_types `auth.401`, `auth.403`) com Path, Method, IpAddress, UserId, TenantId; logging estruturado para SIEM.
  - **Rotação de credenciais:** `POST /api/v1/webhooks/{id}/rotate-secret` — gera novo segredo HMAC e invalida o anterior; requer feature Webhooks; retorna `{ NewSecret }` no corpo.

### v1.29 (2026-02-25)
- **Parcelamento profissional (cartão e financiamento):**
  - `InstallmentPlan` passou a ter `kind` (`CreditCardPurchase`, `DebtFinancing`) com validação por tipo de conta.
  - `POST /installment-plans` agora recebe metadados de agenda (`purchaseDate`, `firstInstallmentDate`) e contexto (`description`, `categoryId`).
  - `GenerateMonth` inclui parcelas em `planned-transactions` (`sourceType = InstallmentPlan`) com idempotência por mês.
  - `ExecutePlannedTransaction` passou a executar parcelas com descrição/categoria adequadas ao plano.

### v1.28 (2026-02-25)
- **Categorias com separação Entrada/Saída:**
  - Novo campo persistido `type` em `ledger.categories` com valores `Income` e `Expense`.
  - `GET /categories` passa a retornar `type`; `POST /categories` aceita `type`; `PATCH /categories/{id}` permite atualizar `type` em categorias custom.
  - Migration de dados classifica categorias de sistema existentes: grupo `Receitas`/`Income` como `Income`, demais como `Expense`.

### v1.27 (2026-02-25)
- **Categorias com acentuação no dado-base:**
  - Seed/default de categorias de sistema ajustado para português com acentos (ex.: `Salário`, `Saúde`, `Dívidas`).
  - Migration de dados converte categorias legadas (inglês e variantes sem acento) para os valores acentuados.
  - Localização `pt-BR`/`en-US` mantida via `displayGroup`/`displayName` por `Accept-Language`.

### v1.26 (2026-02-25)
- **Catálogo global de bancos (Ledgers):**
  - Novo endpoint `GET /api/v1/banks` para listar bancos ativos (`id`, `code`, `name`).
  - `Account` e `CreditCardAccount` agora usam `bankId` (referência ao catálogo) em vez de texto livre `bank`.
  - `PATCH /api/v1/accounts/{id}` suporta `bankId` e `clearBank` para desvincular banco.
  - Seeds ampliados com a maioria dos bancos brasileiros (códigos COMPE mais comuns), via migrations.
- **Documentação viva atualizada:** README, PROJECT_CONTEXT e FIGMA_PROTOTYPE_BASE alinhados com os novos contratos (`bankId`) e endpoint `/banks`.

### v1.25 (2026-02-24)
- **Registro e roles:**
  - Usuário que se cadastra via `POST /auth/register` recebe automaticamente a role `tenant-admin` no Keycloak (é dono/admin do seu tenant).
  - Membros adicionados pelo admin via `POST /memberships` são tipicamente `tenant-user` no Membership.
  - Documentação atualizada em PROJECT_CONTEXT.md, README.md e FIGMA_PROTOTYPE_BASE.md.

### v1.24 (2026-02-24)
- **Refatoração — Publicação de Integration Events via Outbox:**
  - Command handlers **não** publicam integration events diretamente. Fluxo: agregado/entidade levanta DomainEvent → SaveChanges → InsertOutboxMessagesInterceptor persiste no outbox → ProcessOutboxJob/ProcessTenancyOutboxJob processa → IDomainEventHandler publica IntegrationEvent via IEventBus.
  - **Tenants:** `TenantCreatedDomainEvent` + `TenantCreatedDomainEventHandler`; outbox em `tenancy.outbox_messages`; job `ProcessTenancyOutboxJob`.
  - **Ledgers:** `LedgerCreatedDomainEvent` + `PlannedTransactionScheduledDomainEvent`; handlers correspondentes; CreateTenantHandler, CreateLedgerHandler e GenerateMonthHandler não usam mais IEventBus.
  - Documentação atualizada em PROJECT_CONTEXT.md, REFERENCE_ARCHITECTURE.md e README.md.

### v1.18 (2026-02-23)
- **Fase 5 — Observabilidade operacional:**
  - **Health checks:** `OutboxHealthCheck`, `LedgerInboxHealthCheck`, `AnalyticsInboxHealthCheck`, `ImportQueueHealthCheck` — expostos em `GET /health` com tags `infrastructure`, `messaging`, `import`.
  - **Thresholds:** Degraded quando backlog ≥ 50 (ou mensagem mais antiga ≥ 30 min); Unhealthy quando ≥ 200 (ou ≥ 2 h).
  - **Métricas OpenTelemetry:** `finance_api_outbox_pending`, `finance_api_inbox_pending`, `finance_api_analytics_inbox_pending`, `finance_api_import_queue_backlog` — ObservableGauges via `OperacionalMetricsReporter` (Meter `Finance.Operacional`).
  - **Métricas 5xx/429:** cobertas pela instrumentação ASP.NET Core já existente (AddAspNetCoreInstrumentation).

### v1.17 (2026-02-23)
- **Fase 5 — Webhooks:**
  - **Endpoints:** `POST /api/v1/webhooks` (criar inscrição), `GET /api/v1/webhooks` (listar), `DELETE /api/v1/webhooks/{id}` (desativar), `GET /api/v1/webhooks/{id}/deliveries` (trilha de entrega).
  - **Feature:** `Webhooks` disponível apenas no plano Business.
  - **Eventos:** transaction.created, bill.created, ledger.created, tenant.created, planned_transaction.scheduled.
  - **Assinatura HMAC-SHA256:** header `X-Webhook-Signature: sha256=<hex>` em todas as entregas.
  - **Retries:** backoff exponencial (1min, 5min, 30min, 2h, 6h); máx 5 tentativas.
  - **Job Quartz:** `ProcessWebhookDeliveriesJob` (intervalo configurável via `Webhooks:DeliveryJobIntervalSeconds`, default 60s).
  - **Consumers MassTransit:** enfileira entregas ao receber integration events; `IWebhookEnqueueService` enfileira por tenant e tipo de evento.

### v1.16 (2026-02-23)
- **Fase 5 — Testes de contrato OpenAPI:**
  - **OpenApiContractTests:** testes de integração que fazem `GET /swagger/v1/swagger.json` e validam que o documento expõe os paths esperados pelo frontend (ledgers, accounts, transactions, bills, categories, goals, transfer-plans, customers, receivables, category-budgets, installment-plans, cost-centers, reconciliation/discrepancies, export/transactions, metrics/usage).
  - **Validação de info:** título "Finance API" e versão "v1".
  - `/swagger` permitido sem header `X-Tenant-Id` no middleware de tenant; Swagger ativo em ambiente IntegrationTest.

### v1.15 (2026-02-23)
- **Fase 5 — Reconciliação financeira:**
  - **Job de reconciliação:** Quartz job diário (02:00) detecta transações potencialmente duplicadas (mesma conta, data, valor, descrição); exclui transferências e estornos; persiste em `reconciliation_discrepancies`.
  - **Endpoint:** `GET /api/v1/reconciliation/discrepancies?status=&accountId=` — lista divergências com filtros.
  - **Entidade:** `ReconciliationDiscrepancy` (TenantId, AccountId, DiscrepancyType, TransactionIdsJson, Amount, OccurredDate, Description, Status: Pending/Reviewed/Resolved).

### v1.14 (2026-02-23)
- **Fase 6 — Centros de custo e tags:**
  - **Cost centers:** entidade `CostCenter` (Name, Code único por tenant); `GET /api/v1/cost-centers`, `POST /api/v1/cost-centers`, `PATCH /api/v1/cost-centers/{id}`.
  - **Transaction:** campos `CostCenterId` (opcional) e `Tags` (string até 200 caracteres) em `POST /transactions`; validação de centro de custo existente.
  - **Exportação:** CSV de transações inclui colunas Centro de Custo, Código CC e Tags.
- **Fase 5 — Testes de integração (base):**
  - **TestAuthHandler:** autenticação fake para testes; seed de Tenant + Membership + Subscription.
  - **Testes:** `Health_ReturnsHealthy`, `GetLedgers_WhenAuthenticated_Returns200`, `GetLedgers_WithoutTenantHeader_Returns403`.
  - **Infraestrutura:** `[Collection("Integration")]` evita conflito Quartz; `/health` permitido sem tenant.

### v1.13 (2026-02-23)
- **Fase 6 — Governança (parcial):**
  - **Exportação fiscal/contábil:** `GET /api/v1/export/transactions?from=&to=&accountId=&ledgerId=&format=csv` — CSV com colunas Data, Conta, Número, Valor, Descrição, Categoria, Grupo; filtros por conta ou ledger; período máximo 365 dias.
  - **Fechamento mensal por ledger:** `POST /api/v1/ledgers/{id}/periods/{year}/{month}/close` e `/reopen` — lock de período bloqueia novas transações; CreateTransaction valida período fechado; requere TenantAdmin para close/reopen; tabela `ledger.ledger_periods` com IsClosed, ClosedAtUtc, ClosedByUserId.

### v1.12 (2026-02-23)
- **Roadmap:** adição da **Fase 6 — Governança financeira e escala enterprise** com foco em fechamento mensal, conciliação automática assistida, RBAC granular, centros de custo/tags, exportação fiscal/contábil e LGPD.

### v1.11 (2026-02-23)
- **Roadmap:** adição da **Fase 5 — Funcionalidades ausentes e importantes (Operação e Escala)** com foco em testes críticos, contratos de API, reconciliação, webhooks, observabilidade e segurança operacional.

### v1.10 (2026-02-23)
- **Fase 4 — Hardening (conclusão):**
  - **Métricas de negócio:** `GET /api/v1/metrics/usage` retorna `plan`, `year`, `month`, `transactionsThisMonth`, `transactionsLimit`, `percentUsed`; limites por plano (Free: 50, Pro: 500, Business: 10.000 transações/mês).
  - **Rate limiting:** `PartitionedRateLimiter` por tenant (header `X-Tenant-Id`); limites por plano: Free 150, Pro 300, Business 600 req/min; janela fixa de 1 minuto; rotas `/health` e `/swagger` excluídas; resposta 429 ao exceder.

### v1.9 (2026-02-23)
- **Fase 4 — Hardening (parcial):**
  - **Auditoria:** Fluxo Domain Event → SaveChanges → Outbox → `ProcessOutboxJob` → `AuditDomainEventHandler` grava em `event_log`. Domain events para Transaction, Bill, Account, Ledger, TransferPlan, Goal (created, updated, deleted). Interface `IInitiatorDomainEvent` com `InitiatorUserId` em `DomainEvent.cs`.
  - **Idempotência:** Header `Idempotency-Key` em `POST /transactions` e `POST /transfers/pj-to-pf`; cache Redis `IIdempotencyService` para evitar duplicação.
  - **Versionamento:** Rotas sob prefixo `/api/v1` (ex.: `/api/v1/transactions`).
  - **Advice:** `HttpAiAdviceProvider` chama API OpenAI-like (`/v1/chat/completions`) quando `AiProviderBaseUrl` e `AiProviderApiKey` configurados; caso contrário usa `StubAiAdviceProvider`.

### v1.8 (2026-02-23)
- **Import:** Mapeamento de colunas CSV — form fields opcionais `dateColumn`, `amountColumn`, `descriptionColumn` para customizar headers por banco/arquivo
- **Import:** Categorização — form field opcional `categoryId` aplica categoria padrão a todos os lançamentos do import

### v1.7 (2026-02-23)
- **Import:** Parser OFX — suporte a OFX 1.x (SGML) e 2.x (XML); extração de STMTTRN (DTPOSTED, TRNAMT, NAME, MEMO); conversão para lançamentos no job assíncrono

### v1.6 (2026-02-23)
- **Sales:** `POST /sales`, `GET /sales` — registro de venda com itens (produtos), baixa automática de estoque, vínculo com recebíveis (a prazo, PaymentType=1); schema `products.sales` e `products.sale_items`

### v1.5 (2026-02-23)
- **Products:** Módulo completo — `GET /products`, `POST /products`, `PATCH /products/{id}`, `DELETE /products/{id}` — entidade com Name, SKU, Price, StockQuantity, Category; schema `products`; validação SKU único por tenant

### v1.4 (2026-02-23)
- **Import:** pipeline inicial assíncrono — fila in-memory + background worker + parser CSV básico (colunas `date`/`amount`/`description` e variações)
- **Import:** `POST /import/upload` agora exige `accountId` no formulário e enfileira processamento por tenant

### v1.3 (2026-02-23)
- **Import:** `POST /import/upload` — upload `multipart/form-data` (`.ofx` e `.csv`) com controle por `FeatureNames.Import` (403 quando indisponível)

### v1.2 (2026-02-23)
- **Transactions:** `DELETE /transactions/{id}` — exclusão de transação por tenant

### v1.1 (2026-02-23)
- **Clientes:** `GET /customers`, `PATCH /customers/{id}`, `DELETE /customers/{id}` — exclusão bloqueada se existirem receivables
- **Ledgers:** `PATCH /ledgers/{id}`, `DELETE /ledgers/{id}` — exclusão bloqueada se existirem contas
- **Accounts:** `PATCH /accounts/{id}`, `DELETE /accounts/{id}` — validações de dependências (transações, bills, cartões)
- **Bills:** `PATCH /bills/{id}`, `DELETE /bills/{id}`
- **Transfer Plans:** `PATCH /transfer-plans/{id}`, `DELETE /transfer-plans/{id}`
- **Goals:** `DELETE /goals/{id}`
- **CategoryBudget:** `GET /category-budgets?year=&month=`, `POST /category-budgets`, `PATCH /category-budgets/{id}`
- **InstallmentPlan:** `GET /installment-plans`, `POST /installment-plans`, `PATCH /installment-plans/{id}`, `POST /installment-plans/{id}/settlements`

---

## 8. Referências

- [PROJECT_CONTEXT.md](./PROJECT_CONTEXT.md) — Estrutura e módulos da API
- [FIGMA_PROTOTYPE_BASE.md](../../finance-app/FIGMA_PROTOTYPE_BASE.md) — Especificação do protótipo
- Swagger: `https://localhost:5001/swagger/index.html`
- Frontend: `http://localhost:5173`
