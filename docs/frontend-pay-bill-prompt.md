# Prompt: Modal "Registrar pagamento" de Bills

Use este prompt no projeto de frontend para implementar ou ajustar o modal de **pagar conta (Bill)**, considerando o comportamento diferente para conta corrente vs cartão de crédito.

## Contexto

O endpoint `POST /api/v1/bills/{id}/pay` registra o pagamento de uma conta (aluguel, assinatura, etc.). O comportamento muda conforme o tipo da conta selecionada:

| Tipo da conta | Comportamento | categoryId |
|---------------|---------------|------------|
| **Conta corrente** (`accountType === 0`) | Cria uma **transação real** imediatamente | Opcional |
| **Cartão de crédito** (`accountType === 1`) | Cria uma **transação planejada** (BillPayment); o débito só efetiva ao executar ou ao pagar a fatura | **Obrigatório** |

## Endpoint

**`POST /api/v1/bills/{id}/pay`**

**Payload:**

```json
{
  "amount": 150.00,
  "accountId": "<id da conta de pagamento>",
  "categoryId": "<id da categoria - obrigatório se conta for cartão>",
  "occurredAtUtc": "2026-02-27T15:00:00Z"
}
```

| Campo | Tipo | Obrigatório | Descrição |
|-------|------|-------------|-----------|
| `amount` | decimal | Sim | Valor pago (positivo) |
| `accountId` | Guid | Sim | Conta de onde sai o pagamento (corrente ou cartão) |
| `categoryId` | Guid? | **Sim quando cartão** | Categoria da transação; obrigatório se `accountId` for conta de cartão |
| `occurredAtUtc` | DateTime? | Não | Data/hora do pagamento (default: agora, UTC) |

**Resposta 200 OK:**

```json
{
  "id": "<transactionId ou plannedTransactionId>"
}
```

- **Conta corrente:** `id` é o ID da transação criada.
- **Cartão:** `id` é o ID da transação planejada (não da transação real; a real só existe após executar ou pagar a fatura).

## Ajustes necessários no frontend

### 1. Campo de categoria

- Adicionar **seletor de categoria** no modal "Registrar pagamento".
- **Validação:** Se a conta selecionada for cartão (`accountType === 1`), `categoryId` é **obrigatório**. Exibir erro de validação se o usuário enviar sem categoria.
- Para conta corrente, categoria pode ficar opcional (ou ocultar o campo, conforme UX).

### 2. Conhecer o tipo da conta

Para saber se a conta é cartão ou corrente, use o `accountType` do item retornado em `GET /accounts`:

- `accountType: 0` → Conta corrente → transação real
- `accountType: 1` → Cartão de crédito → transação planejada (BillPayment)

Se a lista de contas do modal vier de outra origem, garantir que o `accountType` esteja disponível para cada conta.

### 3. Feedback após sucesso

- **Conta corrente:** Atualizar extrato da conta (`GET /accounts/{id}/transactions`) e saldo. A transação aparece imediatamente.
- **Cartão:** Atualizar a lista de `planned-transactions` do período (`GET /planned-transactions?from=YYYY-MM-DD&to=YYYY-MM-DD`). O item aparece como compromisso (status `Planned`), entra no `currentBill` e no `committedLimit` do cartão. Não criar transação real ainda.

### 4. UX sugerida

- Exibir aviso quando o usuário escolher uma conta cartão: *"O pagamento será registrado como compromisso no cartão. O débito efetivará ao pagar a fatura ou ao executar o planejado."*
- Ocultar ou desabilitar o botão "Pagar" se a conta for cartão e `categoryId` estiver vazio (ou mostrar mensagem de validação).

## Fluxo resumido

```
[Modal Registrar pagamento]
        ↓
  Usuário informa: valor, conta, (categoria se cartão), data
        ↓
  Validação: se accountType === 1 → categoryId obrigatório
        ↓
  POST /api/v1/bills/{id}/pay
        ↓
  Sucesso → { id }
        ↓
  Refresh:
    - Se conta corrente: transações da conta, saldo, contas a pagar
    - Se cartão: planned-transactions, currentBill do cartão
```

## Erros comuns

| Código | Mensagem | Ação no frontend |
|--------|----------|------------------|
| 400 | `Category is required when paying a bill with credit card` | Exibir campo categoria e torná-lo obrigatório quando conta cartão |
| 404 | `Bill.NotFound` ou `Account.NotFound` | Exibir mensagem amigável e recarregar dados |
| 400 | `Account must belong to the same ledger as the bill` | Validar que a conta e a bill pertencem ao mesmo ledger antes de enviar |

## Relação com Bills no cartão

Bills configurados com `paymentAccountId` = cartão já geram compromissos automáticos via `GenerateMonth`. O endpoint `POST /bills/{id}/pay` com conta cartão cria um **BillPayment** explícito: o usuário está registrando que vai pagar aquela conta com o cartão naquela data. Esse BillPayment substitui o compromisso padrão da Bill para o mês e inclui a categoria escolhida pelo usuário.
