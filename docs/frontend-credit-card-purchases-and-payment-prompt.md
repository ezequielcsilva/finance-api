# Prompt: Compras no Cartão e Pagamento de Fatura

Use este prompt no projeto de frontend para implementar ou ajustar o fluxo de **compras no cartão** (à vista e parceladas) e **pagamento de fatura**, garantindo integração correta com a API.

## Contexto

O backend trata compras no cartão como **compromissos** (`planned_transactions`) até o pagamento da fatura. Ao pagar a fatura, as compras/parcelas são lançadas automaticamente como transações reais — sem ação manual do usuário.

- **À vista**: `InstallmentCount = 1` (uma parcela única).
- **Parcelado**: `InstallmentCount >= 2`.

## 1. Criar compra no cartão (à vista ou parcelada)

Quando o usuário cadastrar um novo lançamento em uma conta de cartão (`accountType === 1`), usar o endpoint de **installment plans**.

**Endpoint:** `POST /api/v1/installment-plans`

**Payload (exemplo à vista):**

```json
{
  "accountId": "<id da conta do cartão>",
  "kind": 0,
  "description": "Supermercado",
  "totalAmount": 450.00,
  "installmentCount": 1,
  "categoryId": "<id da categoria, opcional>",
  "purchaseDate": "2026-02-26",
  "firstInstallmentDate": "2026-03-15"
}
```

**Payload (exemplo parcelado em 3x):**

```json
{
  "accountId": "<id da conta do cartão>",
  "kind": 0,
  "description": "Notebook",
  "totalAmount": 3600.00,
  "installmentCount": 3,
  "categoryId": "<id da categoria, opcional>",
  "purchaseDate": "2026-02-26",
  "firstInstallmentDate": "2026-03-15"
}
```

**Parâmetros principais:**

| Campo | Tipo | Obrigatório | Descrição |
|-------|------|-------------|-----------|
| `accountId` | Guid | Sim | ID da conta de cartão |
| `kind` | int | Sim | Sempre `0` para `CreditCardPurchase` |
| `description` | string | Sim | Descrição da compra |
| `totalAmount` | decimal | Sim | Valor total (positivo) |
| `installmentCount` | int | Sim | `1` = à vista, `2+` = parcelado |
| `categoryId` | Guid? | Não | Categoria da compra |
| `purchaseDate` | DateOnly | Não | Data da compra (default: hoje) |
| `firstInstallmentDate` | DateOnly | Não | 1ª cobrança na fatura (para cartão, pode ser omitido — backend calcula por `closingDay`/`dueDay`) |

**Após criar:**
- O backend gera automaticamente os compromissos (via outbox ou endpoint de geração).
- Exibir a compra como **compromisso** na UI (seção "Fatura do cartão" / lista de `planned-transactions`).
- O valor da fatura (`currentBill`) já considera essas compras, mesmo antes do pagamento.

## 2. Pagar fatura

Quando o usuário confirmar o pagamento da fatura:

**Endpoint:** `POST /api/v1/credit-cards/{id}/payments`

**Payload:**

```json
{
  "amount": 4050.00,
  "occurredAtUtc": "2026-03-18T15:00:00Z",
  "description": "Pagamento fatura março",
  "statementDueDate": "2026-03-15"
}
```

**Parâmetros:**

| Campo | Tipo | Obrigatório | Descrição |
|-------|------|-------------|-----------|
| `amount` | decimal | Sim | Valor pago (positivo) |
| `occurredAtUtc` | DateTime | Sim | Data/hora do pagamento (UTC) |
| `description` | string | Não | Descrição (default: "Pagamento fatura cartão") |
| `statementDueDate` | DateOnly | Não | Fatura sendo paga (evita ambiguidade em pagamento antecipado/atrasado). Recomendado enviar sempre. |

**Após sucesso:**
1. Dar refresh em:
   - lista de `planned-transactions` do mês (itens devem sair de `Planned` → `Posted`)
   - extrato / transações reais (as compras e parcelas passam a aparecer como transações)
2. Atualizar o `currentBill` do cartão (deve zerar ou diminuir conforme o pagamento).

## 3. Assinaturas recorrentes no cartão (Bills)

Bills com `paymentAccountId` = conta do cartão geram compromissos mensais (assim como compras). Use:

**Endpoint:** `POST /api/v1/bills` com `paymentAccountId` = ID da conta do cartão

O `currentBill` e `committedLimit` do cartão já incluem essas assinaturas. Para exibir na tela do cartão, filtre `planned-transactions` por `accountId` — os itens com `sourceType === "Bill"` ou `sourceType === "BillPayment"` aparecem junto com InstallmentPlan.

### 3.1 Registrar pagamento de Bill com cartão

Quando o usuário clicar em "Pagar" uma conta e escolher uma **conta cartão**, use:

**Endpoint:** `POST /api/v1/bills/{id}/pay`

**Payload (obrigatório categoryId para cartão):**

```json
{
  "amount": 150.00,
  "accountId": "<id da conta cartão>",
  "categoryId": "<id da categoria - obrigatório>",
  "occurredAtUtc": "2026-02-27T15:00:00Z"
}
```

O backend cria um **BillPayment** (compromisso planejado), não uma transação real. O débito entra na fatura quando o usuário pagar a fatura ou executar o planejado. Ver `docs/frontend-pay-bill-prompt.md` para o fluxo completo do modal.

## 4. Listar compromissos da fatura

Para exibir os itens que compõem a fatura antes do pagamento:

**Endpoint:** `GET /api/v1/planned-transactions?from=2026-03-01&to=2026-03-31&ledgerId=<opcional>`

Filtre por `accountId` do cartão. Os compromissos com `sourceType === "InstallmentPlan"`, `sourceType === "Bill"` ou `sourceType === "BillPayment"` e `accountId` do cartão correspondem às compras/parcelas/assinaturas do cartão para aquele mês. O retorno inclui `description`, `accountName`, `categoryName`.

## 5. Fluxo recomendado na UI

```
[Novo lançamento em conta cartão]
        ↓
  Usuário escolhe: à vista (1x) ou parcelado (Nx)
        ↓
  POST /api/v1/installment-plans (installmentCount: 1 ou N)
        ↓
  Comprovação aparece como compromisso na fatura
        ↓
  [Botão Pagar fatura]
        ↓
  POST /api/v1/credit-cards/{id}/payments (com statementDueDate)
        ↓
  Refresh: planned-transactions + transações + currentBill
```

## 6. Observações

- **Não** criar transações diretas (`POST /transactions`) para compras no cartão. Use sempre `installment-plans` para manter o fluxo de compromisso até pagar.
- Enviar `statementDueDate` no pagamento evita erro de mês quando o usuário pagar antecipado ou atrasado.
- O endpoint manual `POST /planned-transactions/{id}/execute` continua existindo para outros casos; para cartão, o fluxo principal é criar compra → pagar fatura (autopost).
