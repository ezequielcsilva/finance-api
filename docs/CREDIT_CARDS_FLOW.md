# Fluxo de Cartões de Crédito — Arquitetura e Requisitos

Documento de análise do fluxo completo de cartões de crédito: fechamento, vencimento, compras, pagamentos e reflexo em conta, fatura, cartão e limite.

---

## 1. Modelo de dados atual

### Card (cartão)
- **closing_day** (1–31): dia de fechamento
- **due_day** (1–31): dia de vencimento
- **credit_limit** (opcional): limite total
- **ledger_id**: ledger (PF/PJ) ao qual pertence

### Statement (fatura)
- **year, month**: período de referência
- **due_date**: data de vencimento (computada a partir de year, month, due_day)
- **period_start_at_utc, period_end_at_utc**: intervalo do ciclo (ex.: 14/01–13/02)
- **total_charges**: soma dos lançamentos do período
- **total_payments**: soma dos pagamentos
- **status**: "Open" | "Paid" (atualizado ao pagar totalmente)

### Charge (lançamento)
- **amount** ≤ 0 (despesa)
- **statement_id**: fatura em que entra
- **installment_group_id**, **installment_index**, **installment_count** (opcional): compra parcelada

### Payment (pagamento)
- **statement_id**: fatura paga
- **amount** > 0
- **occurred_at_utc**: data do pagamento (antes, no ou depois do vencimento)

---

## 2. Regras de fechamento e vencimento

### Qual fatura recebe a compra?
`StatementResolver`: se `day(occurredAtUtc) <= closing_day` → fatura (year, month) de occurredAtUtc; senão → próximo mês.

Ex.: fechamento dia 13, compra em 10/03 → fatura 03; compra em 15/03 → fatura 04.

### Período da fatura
- **Início**: dia `closing_day + 1` do mês anterior
- **Fim**: dia `closing_day` do mês atual (23:59:59)

### Vencimento
- `due_date` = ano/mês da fatura + `due_day` (ajustado para último dia do mês, se necessário)

---

## 3. Fluxos por tipo de compra

### Compras à vista
- `POST /credit-cards/{id}/charges` com `amount` ≤ 0, `occurredAtUtc`
- Entra em uma única fatura (resolvida pelo `StatementResolver`)

### Compras parceladas
- `POST /credit-cards/{id}/charges/parceled` com `totalAmount`, `installmentCount`, `firstOccurredAtUtc`
- Gera N charges, um por parcela
- Parcela 1: `firstOccurredAtUtc` → fatura correspondente
- Parcela 2: `firstOccurredAtUtc + 1 mês` → fatura do próximo ciclo
- N parcelas → N faturas diferentes (uma por mês)

---

## 4. Pagamento da fatura

### Quando pode pagar?
- Antes do vencimento
- No dia do vencimento
- Depois do vencimento (parcial ou total)

O `occurredAtUtc` no request define a data do pagamento; não há restrição de data.

### Fluxo de pagamento
1. `POST /credit-cards/{id}/payments` com `paymentAccountId`, `amount`, `occurredAtUtc`
2. **CreditCards**: escolhe a **fatura mais antiga em aberto** (saldo `totalCharges - totalPayments > 0`), persiste Payment, atualiza Statement (TotalPayments, Status="Paid" se quitada)
3. **Baixa por parcela/lançamento (Charge)**: após atualizar `TotalPayments`, o módulo marca cada `Charge` como paga (`paid_at_utc`) **somente quando** o total pago na fatura for suficiente para cobrir seu valor (ordem determinística por `occurredAtUtc`, `installment_group_id`, `installment_index`, `id`). Isso permite pagamento parcial sem “dar baixa” em todas as parcelas/despesas.
3. **Integration Event**: `PaymentCreatedIntegrationEvent` → Cash
4. **Cash**: cria transação de débito na `paymentAccountId` (conta de pagamento)

### Validação
- `amount` não pode exceder saldo da fatura (`totalCharges - totalPayments`)

---

## 5. Onde cada informação aparece

### Conta de pagamento (conta corrente)
- **Débito** ao pagar fatura: transação em `cash.transactions` com `account_id = paymentAccountId`, `amount < 0`, descrição "Pagamento fatura cartão"
- **Filtro**: `GET /cash/accounts/{id}/transactions` ou timeline com `?accountId`

### Visão da fatura
- **GET /credit-cards/{id}/statements**: lista faturas com `totalCharges`, `totalPayments`, `status`, `dueDate`, `periodStartAtUtc`, `periodEndAtUtc`, charges (inclui `paidAtUtc` por charge/parcela)

### Visão do cartão
- **GET /credit-cards/{id}**: dados do cartão (inclui `creditLimit`, `usedBalance`, `availableLimit`)
- **GET /credit-cards/{id}/payments**: lista pagamentos (?from, ?to, ?statementId)

### Limite
- **Card.credit_limit**: limite total (opcional)
- **usedBalance**: soma de `(TotalCharges - TotalPayments)` de todas as faturas (exposto em GET /credit-cards)
- **availableLimit**: `creditLimit - usedBalance` (null se cartão sem limite)

### Timeline
- **Por cartão** (`?creditCardId`): charges reais, **pagamentos** (`CreditCardPayment`), `PlannedCreditCardBill` (faturas com saldo > 0)
- **Por conta** (`?accountId`): transações reais (inclui débitos de pagamento de fatura)

---

## 6. Gaps e melhorias implementadas

| Requisito | Estado atual |
|-----------|--------------|
| Limite disponível no cartão | ✅ CardDto inclui `usedBalance` e `availableLimit` |
| Dashboard com faturas | ✅ `TotalCardEstimateNext30Days` soma faturas com vencimento nos próximos 30 dias |
| Pagamento visível no cartão | ✅ Timeline com `?creditCardId` inclui tipo `CreditCardPayment` |
| Validação de limite na compra | ✅ CreateCharge e CreateParceledCharge validam contra `creditLimit` quando definido |

---

## 7. Referência de endpoints

| Endpoint | Uso |
|----------|-----|
| `GET /credit-cards` | Listar cartões do ledger |
| `GET /credit-cards/{id}` | Detalhe do cartão |
| `GET /credit-cards/{id}/statements` | Faturas com charges |
| `GET /credit-cards/{id}/payments` | Pagamentos do cartão (?from, ?to, ?statementId) |
| `POST /credit-cards/{id}/charges` | Compra à vista |
| `POST /credit-cards/{id}/charges/parceled` | Compra parcelada |
| `POST /credit-cards/{id}/payments` | Pagar fatura |
| `GET /cash/accounts/{id}/transactions` | Transações da conta (inclui pagamentos) |
| `GET /dashboard/transactions?creditCardId=` | Timeline do cartão (charges + faturas planejadas) |
