# Plano de Integração Frontend–Backend — Gaps Financeiros

**Documento:** Integração frontend-backend com contratos, rollout e testes  
**Versão:** 1.0  
**Data:** 2026-02-23  
**Objetivo:** Garantir que o frontend opere com o modelo financeiro único (planejar → executar → reconciliar) sem divergências.

> Status 2026-02-25: os fluxos centrais deste plano já estão implementados no backend.
> Use este documento como guia de integração e regressão; para contratos atuais de API, priorize `README.md` e `PROJECT_CONTEXT.md`.
> Convenção: os endpoints abaixo estão sem prefixo por legibilidade; em runtime usar `/api/v1`.

---

## 1. Mapa de fluxo único

```mermaid
flowchart LR
    userAction[UserAction] --> apiRequest[APIRequest]
    apiRequest --> domainRule[DomainRuleValidation]
    domainRule --> plannedOrReal[PlannedOrRealDecision]
    plannedOrReal --> plannedTx[PlannedTransaction]
    plannedOrReal --> realTx[Transaction]
    plannedTx --> executeStep[ExecutePlannedStep]
    executeStep --> realTx
    realTx --> balanceProjection[BalanceAndProjection]
    balanceProjection --> dashboardAndGoals[DashboardAndGoalsUI]
    realTx --> auditTrail[EventLogAndAudit]
```

| Evento usuário | Endpoint | Persistência | Projeção / Feedback |
|----------------|----------|--------------|---------------------|
| Criar meta | `POST /goals` | Goal | `GenerateMonth` (futuro) cria PlannedTransaction |
| Gerar mês planejado | `POST /planned-transactions/generate-month` | PlannedTransaction | Lista planejados |
| Executar planejado | `POST /planned-transactions/{id}/execute` | Transaction + Mark Posted | Saldo, dashboard, metas |
| Quitar parcela | `POST /installment-plans/{id}/settlements` | Settlement + Transaction (futuro) | Saldo, extrato |
| Pagar bill | `POST /bills/{id}/pay` | Transaction (corrente) ou PlannedTransaction (cartão) | Saldo, contas a pagar, fatura/compromisso |
| Registrar transação | `POST /transactions` | Transaction | Saldo, extrato, orçamento |
| Criar orçamento | `POST /category-budgets` | CategoryBudget | Status planejado vs realizado |

---

## 2. Contrato por tela

### 2.1 Metas (Goals)

| Ação | Endpoint | Payload request | Payload response | Erros |
|------|----------|-----------------|------------------|-------|
| Listar metas | `GET /goals` | — | `{ goals: [{ id, ledgerId, name, monthlyContribution, targetAmount, targetDate, isActive, reserveAccountId?, dayOfMonth?, currentAmount }] }` | — |
| Criar meta | `POST /goals` | `{ ledgerId, name, monthlyContribution, targetAmount?, targetDate?, reserveAccountId?, dayOfMonth? }` | `201`, `{ id }` | 400 (validação), 404 (ledger) |
| Aportar em meta | `POST /goals/{goalId}/reserve-transfers` | `{ fromAccountId, amount, occurredAtUtc, description? }` | `201`, `{ transferGroupId, fromTransactionId, toTransactionId }` | 400 (sem reserveAccountId, amount<=0, mesma conta), 404 (meta/conta) |
| Atualizar meta | `PATCH /goals/{id}` | Partial de campos | 204 | 400, 404 |
| Excluir meta | `DELETE /goals/{id}` | — | 204 | 404, 409 (se vinculada) |

**Estados de UI:** loading, empty, list, error (message), conflict (409)

**currentAmount:** valor já economizado na meta. Quando `reserveAccountId` existe e a conta pertence ao mesmo ledger, é o saldo da conta reserva (modelo cofrinho: aportes = transferências para a conta reserva; resgates = transferências de volta para conta corrente). Caso contrário retorna 0. Usar para progresso: `(currentAmount / targetAmount) * 100`.

**Sincronização:** Após criar/atualizar meta, frontend deve chamar `GET /goals` ou invalidar cache; após `GenerateMonth`, planejados incluem metas.

---

### 2.2 Dashboard

| Ação | Endpoint | Payload response | Erros |
|------|----------|-------------------|-------|
| Resumo tenant | `GET /dashboard/summary` | `{ totalBalance, **totalBalanceProjected**?, **plannedIncomes30d**?, projectedFreeCash30d, monthlyCommitment, burnRate?, totalCardEstimate?, alerts? }` | — |
| Resumo financeiro | `GET /financial-insights/summary` | `{ totalBalance, **monthlyIncome**, totalBalanceProjected, plannedIncomes30d, obligations30d, projectedFreeCash30d, monthlyCommitment, ledgerBalances }` | Preferir para dashboard com saldo e renda mensal |

**Saldo e projeção:** `totalBalance` = saldo acumulado até hoje (realizado). `monthlyIncome` = renda mensal = todas as entradas do mês corrente de todas as contas (exclui transferências). `totalBalanceProjected` = realizado + receitas planejadas - obrigações planejadas (30d); `projectedFreeCash30d` já descontava cartões. `plannedIncomes30d` expõe receitas planejadas nos próximos 30 dias separadamente.

**Estados de UI:** loading, summary (saldo principal + projeção secundária), error

---

### 2.3 Parcelas (Installment Plans)

| Ação | Endpoint | Payload request | Payload response | Erros |
|------|----------|-----------------|------------------|-------|
| Listar planos | `GET /installment-plans` | — | `{ items: [{ id, description, totalAmount, **totalSettledAmount**, **remainingBalance**, **settledInstallmentCount**, ... }] }` | — |
| Editar plano | `PATCH /installment-plans/{id}` | `{ description?, categoryId?, totalAmount?, installmentCount?, purchaseDate?, firstInstallmentDate? }` | `204` | 400, 404 — regenera parcelas planejadas automaticamente |
| Quitar parcela | `POST /installment-plans/{id}/settlements` | `{ **accountId**, settledAmount, discountAmount?, occurredAtUtc?, **installmentNumber?** }` | `204` | 400, 404, 409 (plano já quitado) |

**Contrato:** `accountId` obrigatório; `installmentNumber` opcional — se omitido, registra **amortização extraordinária** (reduz saldo sem parcela específica); se informado (1-based), quita parcela parcial ou total.

**Estados de UI:** loading, list (com progresso 3/12 quitadas), quitar (modal: parcela ou extraordinária), success, error, conflict

---

### 2.4 Orçamentos (Category Budgets)

| Ação | Endpoint | Payload request | Payload response | Erros |
|------|----------|-----------------|------------------|-------|
| Listar orçamentos | `GET /category-budgets?year=&month=` | — | `{ items: [{ id, categoryId, amountPlanned, **amountSpent**, **remaining**, **percentageUsed** }] }` | — |
| Criar | `POST /category-budgets` | `{ year, month, categoryId, amountPlanned }` | `201`, `{ id }` | 400, 404 |
| Atualizar | `PATCH /category-budgets/{id}` | Partial | 204 | 400, 404 |

**Mudança:** Response passa a incluir `amountSpent`, `remaining`, `percentageUsed`.

**Estados de UI:** loading, empty, list (com badges de uso), error

---

### 2.5 Planejamento (Planned Transactions)

| Ação | Endpoint | Payload request | Payload response | Erros |
|------|----------|-----------------|------------------|-------|
| Listar planejados | `GET /planned-transactions?from=&to=&ledgerId=` | — | `{ items: [{ id, plannedDate, amount, sourceType, sourceId, status, linkedTransactionId?, **linkedAmount?**, **linkedOccurredAt?**, **amountVariance?**, **dateVarianceDays?** }] }` | from/to opcionais (default: último mês); max 365 dias |
| Gerar mês | `POST /planned-transactions/generate-month` | `{ year, month }` (query) | 201, `{ generatedCount }` | 400 |
| Executar | `POST /planned-transactions/{id}/execute` | — | 201, `{ transactionId }` | 400, 404, 409 (já executado) |
| Pular | `POST /planned-transactions/{id}/skip` | — | 204 | 404, 409 |

**Comparação planejado x efetivado:** Quando `status = Posted`, `linkedAmount` e `linkedOccurredAt` trazem a transação efetivada; `amountVariance` e `dateVarianceDays` permitem destacar desvios.

**Estados de UI:** loading, list (filtro por status), execute/skip (ações), badge de desvio quando variance != 0, success, error

---

### 2.6 Contas a Pagar (Bills)

| Ação | Endpoint | Payload request | Payload response | Erros |
|------|----------|-----------------|------------------|-------|
| Listar | `GET /bills` | — | `{ items: [{ id, ledgerId, name, amount, dueDay, ... }] }` | — |
| Pagar bill | `POST /bills/{id}/pay` | `{ amount, accountId, categoryId?, occurredAtUtc? }` | 201, `{ id }` | 400, 404 |

**Comportamento:** Se `accountId` for conta corrente → cria Transaction; se for cartão → cria BillPayment + PlannedTransaction (categoryId obrigatório). Response `{ id }` = transactionId ou plannedTransactionId conforme o caso. Ver `docs/frontend-pay-bill-prompt.md` para detalhes.

**Estados de UI:** loading, list, pay modal (com seletor de categoria obrigatório quando conta cartão), success, error

---

### 2.7 Catálogo de Bancos e Contas

| Ação | Endpoint | Payload request | Payload response | Erros |
|------|----------|-----------------|------------------|-------|
| Listar bancos | `GET /banks` | — | `[{ id, code, name }]` | 401 |
| Listar contas | `GET /accounts?ledgerId=` | — | `[{ id, ledgerId, name, accountNumber, ..., **balance**, **balanceProjected**, ... }]` | — |
| Criar conta | `POST /accounts` | `{ ledgerId, name, accountNumber, bankId?, agency?, initialBalance? }` | `200`, `{ id }` | 400, 404 (`Bank.NotFound`) |
| Criar cartão | `POST /accounts/credit-card` | `{ ledgerId, name, accountNumber, closingDay, dueDay, paymentAccountId, creditLimit?, bankId?, agency? }` | `200`, `{ id }` | 400, 404 |
| Atualizar conta | `PATCH /accounts/{id}` | Partial + `clearBank?` | 204 | 400, 404 |

Notas:
- `balance` = saldo efetivado; `balanceProjected` = saldo + impacto de planejados (Bills, InstallmentPlans, Goals) nos próximos 30 dias.
- `bank` (texto livre) foi substituído por `bankId` (catálogo global).
- Para remover o banco de uma conta existente, enviar `clearBank: true`.

---

## 3. Matriz de sincronização

Quando o backend mudar, o frontend deve atualizar:

| Mudança backend | O que atualizar no frontend |
|-----------------|----------------------------|
| DTOs de Goals com `reserveAccountId`, `dayOfMonth`, `currentAmount` | Tipagem TypeScript, formulários de meta, barra de progresso |
| `GET /category-budgets` com `amountSpent`, `remaining`, `percentageUsed` | Tipo de response, exibição de status (%, barra, badge) |
| `POST /installment-plans/{id}/settlements` exige `accountId`; opcional `installmentNumber` | Modal de quitar: conta obrigatória; seletor parcela vs extraordinária |
| `GET /installment-plans` com `totalSettledAmount`, `remainingBalance`, `settledInstallmentCount` | Lista: barra de progresso (ex.: 3/12 quitadas), saldo restante |
| `GET /accounts` com `balance`, `balanceProjected` | Contas: saldo principal (efetivado) + projeção em destaque secundário |
| `GET /planned-transactions` com `linkedAmount`, `amountVariance`, `dateVarianceDays` | Lista planejados: badge de desvio quando Posted e variance != 0 |
| Novo `POST /planned-transactions/{id}/execute` | Botão/ação "Executar" na lista de planejados |
| Novo `POST /planned-transactions/{id}/skip` | Botão "Pular" na lista de planejados |
| `POST /bills/{id}/pay` com categoryId; cartão → BillPayment + PlannedTransaction | Botão "Pagar" na tela de contas a pagar; modal com categoria obrigatória para conta cartão. Ver `docs/frontend-pay-bill-prompt.md` |
| `projectedFreeCash30d` descontando metas; `totalBalanceProjected`, `plannedIncomes30d` | Dashboard: separação visual saldo x projeção |

---

## 4. Estratégia de rollout em fases

### Fase 1 — Feature flags
- Flag `FinancialGapGoalsToPlanned`: ativa geração de planejados para metas
- Flag `FinancialGapSettlementCreatesTransaction`: quitação de parcela gera transação
- Flag `FinancialGapExecutePlanned`: endpoints execute/skip de planejados
- Flag `FinancialGapBillPay`: endpoint de pagar bill
- Flag `FinancialGapBudgetSpent`: orçamentos com amountSpent/remaining

### Fase 2 — Compatibilidade retroativa
- `accountId` em settlements: obrigatório no backend; frontend envia sempre (ou backend rejeita 400 informando)
- Novos campos em DTOs: adicionar como opcionais primeiro; depois tornar obrigatórios onde fizer sentido

### Fase 3 — Migração progressiva de mocks
- Ordem sugerida: Goals → Parcelas → Planejamento → Bills → Orçamentos
- Por tela: substituir mock → chamar API real → validar fluxo E2E

---

## 5. Plano de testes de integração

### 5.1 API (testes de integração)

| Cenário | Endpoints | Critérios |
|---------|-----------|-----------|
| Criar meta → gerar mês → planejado inclui meta | `POST /goals`, `POST /planned-transactions/generate-month`, `GET /planned-transactions` | `sourceType=Goal` presente |
| Executar planejado → transação criada | `POST /planned-transactions/{id}/execute`, `GET /accounts/{id}/transactions` | Transaction com valor esperado; PlannedTransaction status Posted |
| Quitar parcela → transação criada | `POST /installment-plans/{id}/settlements` (com accountId), `GET /accounts/{id}/transactions` | Transaction negativa na conta |
| Pagar bill (corrente) → transação criada | `POST /bills/{id}/pay` (accountId = corrente), `GET /accounts/{id}/transactions` | Transaction negativa |
| Pagar bill (cartão) → compromisso criado | `POST /bills/{id}/pay` (accountId = cartão, categoryId obrigatório), `GET /planned-transactions` | BillPayment planejado; currentBill atualizado |
| Orçamento com gasto real | `POST /transactions`, `GET /category-budgets?year=&month=` | `amountSpent` reflete soma de transações da categoria |
| Projeção considera metas | Goals ativas, `GET /dashboard/summary` | `projectedFreeCash30d` menor quando metas com contribuição |

### 5.2 UI (fluxos manuais)

| Tela | Fluxo | Validação |
|------|-------|-----------|
| Metas | Criar meta → ir em Planejamento → gerar mês → ver planejado da meta | Planejado com descrição da meta |
| Dashboard | Após executar planejado, saldo e projeção mudam | Valores condizentes |
| Parcelas | Quitar parcela com conta → ver extrato da conta | Lançamento aparece |
| Orçamentos | Gastar em categoria com orçamento → ver status | Barra/porcentagem atualiza |

### 5.3 E2E (Playwright/Cypress)

| Caso | Etapas | Assertion |
|------|--------|-----------|
| Ciclo meta → planejado → executar | Login → Metas → Criar meta → Planejamento → Gerar mês → Executar → Dashboard | Saldo reduzido, meta com progresso |
| Ciclo parcela → quitar | Login → Parcelas → Quitar parcela (selecionar conta) → Conta → Transações | Transação de quitação visível |
| Ciclo bill → pagar | Login → Contas a pagar → Pagar (conta) → Conta → Transações | Transação de pagamento visível |
| Orçamento estouro | Login → Orçamentos (definir valor baixo) → Registrar transação na categoria → Orçamentos | Badge/indicador de estouro |

---

## 6. Matriz de testes integrada (API + UI + E2E)

| ID | Cenário | API | UI | E2E | Prioridade |
|----|---------|-----|----|----|------------|
| T1 | Criar meta gera planejado | ✓ | ✓ | ✓ | Alta |
| T2 | Executar planejado cria transação | ✓ | ✓ | ✓ | Alta |
| T3 | Projeção desconta reservas de metas | ✓ | ✓ | — | Alta |
| T4 | Quitar parcela cria transação | ✓ | ✓ | ✓ | Alta |
| T5 | Pagar bill cria transação | ✓ | ✓ | ✓ | Média |
| T6 | Orçamento mostra realizado vs planejado | ✓ | ✓ | ✓ | Média |
| T7 | Pular planejado marca como Skipped | ✓ | ✓ | — | Média |
| T8 | Idempotência em execute (já Posted) | ✓ | — | — | Baixa |

---

## 7. Sequência de execução (roadmap)

```mermaid
flowchart TD
    subgraph Fase1[Fase 1 - Backend Core]
        A1[Trilha A: Goals]
        A2[Trilha B: Parcelas]
        A3[Trilha B: Bills Pay]
        A4[Trilha D: Budget]
    end
    
    subgraph Fase2[Fase 2 - Execução]
        B1[Trilha C: ExecutePlanned]
    end
    
    subgraph Fase3[Fase 3 - Integração]
        C1[Contrato API estável]
        C2[Frontend Goals + Planejamento]
        C3[Frontend Parcelas + Bills]
        C4[Frontend Orçamentos]
    end
    
    subgraph Fase4[Fase 4 - Validação]
        D1[Testes E2E críticos]
        D2[Desligar mocks]
    end
    
    A1 --> B1
    A2 --> C3
    A3 --> C3
    A4 --> C4
    B1 --> C2
    C1 --> C2
    C1 --> C3
    C1 --> C4
    C2 --> D1
    C3 --> D1
    C4 --> D1
    D1 --> D2
```

### Ordem recomendada

1. **Backend — Trilha A (Goals)**  
   Goals geram PlannedTransaction; ProjectedFreeCash descontando reservas.

2. **Backend — Trilha B (Parcelas)**  
   Quitação de parcela cria Transaction (com `accountId` obrigatório).

3. **Backend — Trilha B (Bills)**
   `POST /bills/{id}/pay` cria Transaction (corrente) ou BillPayment + PlannedTransaction (cartão). Ver `docs/frontend-pay-bill-prompt.md`.

4. **Backend — Trilha D (Budget)**  
   `GetCategoryBudgets` retorna `amountSpent`, `remaining`, `percentageUsed`.

5. **Backend — Trilha C (Execução)**  
   `POST /planned-transactions/{id}/execute` e `/skip` operacionais.

6. **Integração — Contrato API**  
   Documentar OpenAPI; validar tipos frontend.

7. **Frontend — Por fluxo**  
   Goals, Planejamento, Parcelas, Bills, Orçamentos — substituir mocks e validar UI.

8. **Validação**  
   Rodar matriz de testes API + UI + E2E; desligar mocks remanescentes.

---

## 8. Observabilidade

- **Métricas:** Contadores de `PlannedTransaction` executados/skipped por dia; falhas em `ExecutePlannedTransaction`.
- **Logs:** Operações de quitação, pagamento de bill e execução de planejado com IDs e valores.
- **Alertas:** Taxa de falha > X% em execução de planejados; discrepância entre saldo projetado e saldo real em amostragem.

---

## 9. Referências

- [FRONTEND_BACKEND_GAP_ANALYSIS.md](./FRONTEND_BACKEND_GAP_ANALYSIS.md) — Roadmap geral
- [PROJECT_CONTEXT.md](./PROJECT_CONTEXT.md) — Estrutura da API
