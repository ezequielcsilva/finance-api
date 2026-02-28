# Prompt: Melhorias na Tela de Contas Pessoais

Use este prompt no projeto de frontend para aprimorar a tela de contas conforme os dados disponíveis no endpoint `GET /accounts`.

## Contexto

O backend expõe as contas com os seguintes campos relevantes:

### Conta corrente (accountType: 0), Poupança (accountType: 2) e Investimento (accountType: 3)
- **balance**: saldo disponível (transações efetivadas)
- **balanceProjected**: saldo atual + impacto de transações planejadas nos próximos 30 dias
- Tipos 2 (Savings) e 3 (Investment) são tratados como contas não-cartão, com o mesmo comportamento de conta corrente.

### Cartão de crédito (accountType: 1)
- **balance**: saldo contábil (compras − pagamentos). Uso interno; exibir **currentBill** como fatura.
- **currentBill**: valor da próxima fatura. Inclui: transações do ciclo + compromissos planejados do ciclo (InstallmentPlan + Bill + BillPayment). Exibir como "Fatura atual".
- **currentBillDueDate**: data de vencimento da próxima fatura (formato `yyyy-MM-dd`).
- **creditLimit**: limite total.
- **committedLimit**: limite comprometido (currentBill + cobranças planejadas de ciclos futuros: InstallmentPlan + Bill + BillPayment).
- **availableLimit**: limite disponível.
- **closingDay**, **dueDay**: dia de fechamento e vencimento (para referência).

## Melhorias solicitadas

### 1. Saldo Projetado em Contas Correntes

Quando `balanceProjected` não for `null` e for diferente de `balance`, exibir na conta corrente:

- Um campo secundário: **"Saldo Projetado (30 dias)"** com o valor formatado
- Um indicador visual de tendência:
  - Positivo: saldo projetado > saldo (seta ou ícone verde)
  - Negativo: saldo projetado < saldo (seta ou ícone vermelho)

Isso ajuda o usuário a antecipar o impacto de contas a pagar e recebimentos planejados.

### 2. Alertas de Utilização de Limite (Cartões)

Para cartões, calcular `percentualUtilizado = (committedLimit / creditLimit) * 100` e aplicar feedback visual na barra de "Limite Utilizado":

- **0–70%**: cor neutra (ex.: roxo/cinza)
- **70–90%**: cor de alerta (ex.: laranja)
- **>90%**: cor de perigo (ex.: vermelho)

Exibir o percentual com destaque quando estiver em zona de alerta ou perigo.

### 3. Destaque na Data de Vencimento

Para cartões, exibir a data de vencimento em destaque:

- Usar **currentBillDueDate** (a API já calcula com base em closingDay/dueDay)
- Destacar visualmente (ex.: badge ou ícone de calendário)
- Se a data estiver próxima (ex.: até 5 dias), usar cor de aviso

### 4. Organização visual

- Manter distinção clara entre conta corrente (saldo disponível) e cartão (fatura atual, limite total, limite utilizado)
- Para cartões: exibir **currentBill** como valor da fatura (não `balance`)
- Não exibir "Saldo Projetado" em cartões — o campo vem como `null` e não deve ser usado

## Dados de exemplo (API)

```json
{
  "id": "...",
  "name": "Banco Itaú",
  "accountType": 0,
  "balance": 5000.00,
  "balanceProjected": 5000.00,
  "creditLimit": null,
  "committedLimit": null,
  "availableLimit": null,
  "currentBill": null,
  "currentBillDueDate": null
},
{
  "id": "...",
  "name": "Visa infinit",
  "accountType": 1,
  "balance": 0,
  "balanceProjected": null,
  "creditLimit": 30000.00,
  "currentBill": 8000.00,
  "currentBillDueDate": "2025-03-20",
  "committedLimit": 8000.00,
  "availableLimit": 22000.00,
  "closingDay": 13,
  "dueDay": 20
}
```

## Compromissos do cartão (planned-transactions)

Para exibir os itens que compõem a fatura (compras, parcelas, assinaturas recorrentes), use:

`GET /api/v1/planned-transactions?from=YYYY-MM-DD&to=YYYY-MM-DD&ledgerId=<opcional>`

Filtre por `accountId` do cartão para ver apenas compromissos desse cartão. O retorno inclui `description`, `accountId`, `accountName`, `categoryId`, `categoryName` para cada item (InstallmentPlan, Bill, BillPayment, etc.).

## Tipos de conta (AccountTypeDto)

```ts
export type AccountTypeDto = 0 | 1 | 2 | 3; // 0 = Checking, 1 = CreditCard, 2 = Savings, 3 = Investment
```

## Resumo de comportamento esperado

| Tipo           | accountType | Saldo/Fatura a exibir    | Saldo projetado           | Limite / alertas                    |
|----------------|-------------|--------------------------|---------------------------|--------------------------------------|
| Conta corrente | 0           | `balance`                | `balanceProjected` quando diferente | N/A                                  |
| Poupança       | 2           | `balance`                | `balanceProjected` quando diferente | N/A                                  |
| Investimento   | 3           | `balance`                | `balanceProjected` quando diferente | N/A                                  |
| Cartão         | 1           | **currentBill** (fatura) | Não exibir (API envia null) | Barra de utilização com cores       |
