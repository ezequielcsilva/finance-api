# Prompt: Unificar endpoints de criação de contas no frontend

Use este prompt no projeto de frontend para migrar da API antiga de criação de contas para a API unificada.

## Contexto

O backend unificou a criação de contas em um único endpoint:

- **Antes:** `POST /accounts` (só conta corrente) e `POST /accounts/credit-card` (cartão)
- **Agora:** `POST /accounts` aceita `accountType` 0/1/2/3 e campos opcionais conforme o tipo

O endpoint `POST /accounts/credit-card` foi **removido**.

## Nova API: POST /accounts

**URL:** `POST /api/v1/accounts`

**Body (JSON):**

| Campo | Tipo | Obrigatório | Descrição |
|-------|------|-------------|-----------|
| ledgerId | Guid | Sim | ID do livro-caixa |
| name | string | Sim | Nome da conta |
| accountNumber | string | Sim | Número da conta |
| accountType | 0 \| 1 \| 2 \| 3 | Não | 0=Checking, 1=CreditCard, 2=Savings, 3=Investment. Default: 0 |
| bankId | Guid? | Não | Banco (catálogo global) |
| agency | string? | Não | Agência |
| initialBalance | decimal? | Não | Saldo inicial (apenas para tipos 0, 2, 3) |
| closingDay | int? | Para cartão | Dia de fechamento (1-31). Obrigatório se accountType=1 |
| dueDay | int? | Para cartão | Dia de vencimento (1-31). Obrigatório se accountType=1 |
| paymentAccountId | Guid? | Para cartão | Conta de débito para pagamento. Obrigatório se accountType=1 |
| creditLimit | decimal? | Não | Limite (apenas para cartão) |

**Resposta:** `200 OK` com `{ "id": "<guid>" }`

## Migração no frontend

1. **Formulário de criação de conta corrente / poupança / investimento**
   - Enviar `POST /accounts` com `accountType: 0 | 2 | 3` (default 0)
   - Campos: `ledgerId`, `name`, `accountNumber`, `accountType`, `bankId?`, `agency?`, `initialBalance?`

2. **Formulário de criação de cartão de crédito**
   - Trocar `POST /accounts/credit-card` por `POST /accounts` com `accountType: 1`
   - Incluir: `closingDay`, `dueDay`, `paymentAccountId`, `creditLimit?`
   - Mantém os mesmos campos: `ledgerId`, `name`, `accountNumber`, `bankId?`, `agency?`

3. **Exemplo de chamada para cartão (TypeScript)**

```ts
// Antes (deprecated)
await api.post('/api/v1/accounts/credit-card', {
  ledgerId,
  name,
  accountNumber,
  closingDay,
  dueDay,
  paymentAccountId,
  creditLimit,
  bankId,
  agency,
});

// Depois (unificado)
await api.post('/api/v1/accounts', {
  ledgerId,
  name,
  accountNumber,
  accountType: 1, // CreditCard
  closingDay,
  dueDay,
  paymentAccountId,
  creditLimit,
  bankId,
  agency,
});
```

## AccountTypeDto (já usado em GET /accounts)

```ts
export type AccountTypeDto = 0 | 1 | 2 | 3; // 0 = Checking, 1 = CreditCard, 2 = Savings, 3 = Investment
```

Use o mesmo tipo nas chamadas de criação (`POST /accounts`) e na exibição (`GET /accounts`).
