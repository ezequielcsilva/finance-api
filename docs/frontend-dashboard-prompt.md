# Prompt: Ajustes no Dashboard / Resumo Financeiro

Use este prompt no projeto de frontend para exibir corretamente **saldo** e **renda mensal** conforme os dados disponíveis no backend.

## Conceitos

| Conceito       | Definição                                                                 | Fonte no backend                    |
|----------------|---------------------------------------------------------------------------|-------------------------------------|
| **Saldo**      | Saldo acumulado até hoje — soma de todas as transações em todas as contas | `totalBalance`                       |
| **Renda mensal** | Todas as entradas do mês corrente (salários, receitas, etc.) de todas as contas. Exclui transferências entre contas. | `monthlyIncome`                     |

## Endpoint recomendado

**`GET /api/v1/financial-insights/summary`**

Retorna o resumo financeiro com dados em tempo real (transações efetivadas). Use este endpoint para o dashboard principal em preferência a `GET /dashboard/summary` quando precisar de **renda mensal** e **saldo acumulado** precisos.

### Response

```json
{
  "totalBalance": 35000.00,
  "monthlyIncome": 8500.00,
  "totalBalanceProjected": 42000.00,
  "plannedIncomes30d": 8500.00,
  "obligations30d": 4500.00,
  "projectedFreeCash30d": 31500.00,
  "monthlyCommitment": 3200.00,
  "ledgerBalances": [
    {
      "ledgerId": "...",
      "ledgerName": "Pessoal",
      "balance": 35000.00,
      "ledgerType": 0
    }
  ]
}
```

### Campos

| Campo                   | Tipo   | Descrição                                                                 |
|-------------------------|--------|---------------------------------------------------------------------------|
| `totalBalance`          | number | Saldo acumulado até hoje (todas as contas)                               |
| `monthlyIncome`         | number | Renda mensal = entradas do mês corrente (exclui transferências)          |
| `totalBalanceProjected` | number | Saldo + receitas planejadas 30d - obrigações 30d                          |
| `plannedIncomes30d`     | number | Receitas planejadas nos próximos 30 dias                                 |
| `obligations30d`        | number | Obrigações planejadas nos próximos 30 dias                              |
| `projectedFreeCash30d`  | number | Caixa livre projetada (já descontando cartões)                           |
| `monthlyCommitment`     | number | Comprometimento mensal (bills + metas + transfer plans)                  |
| `ledgerBalances`        | array  | Saldo por ledger (ex.: Pessoal, Empresarial)                             |

## Ajustes solicitados no frontend

### 1. Card de Saldo

- **Label:** "Saldo"
- **Valor:** `totalBalance` formatado como moeda
- **Subtexto opcional:** "Acumulado até hoje"

### 2. Card de Renda Mensal

- **Label:** "Renda mensal" ou "Receitas do mês"
- **Valor:** `monthlyIncome` formatado como moeda
- **Subtexto opcional:** "Mês corrente"
- Exibir em destaque — é um indicador chave de fluxo de caixa

### 3. Projeção (opcional)

- Quando `totalBalanceProjected` ≠ `totalBalance`, exibir como campo secundário: "Saldo projetado (30 dias)"
- Indicador de tendência: seta verde se projetado > saldo, vermelha se projetado < saldo

### 4. Integração

- Trocar chamada de `GET /dashboard/summary` por `GET /financial-insights/summary` no dashboard principal, **ou**
- Manter `GET /dashboard/summary` e adicionar chamada a `GET /financial-insights/summary` para obter `monthlyIncome` (se o dashboard atual não tiver esse campo)

### 5. Tratamento de 404

- Se `GET /financial-insights/summary` retornar 404 (tenant sem dados), exibir estado vazio ou fallback para `GET /dashboard/summary`

## Dados de exemplo

```json
{
  "totalBalance": 35000.00,
  "monthlyIncome": 8500.00,
  "totalBalanceProjected": 42000.00,
  "plannedIncomes30d": 8500.00,
  "obligations30d": 4500.00,
  "projectedFreeCash30d": 31500.00,
  "monthlyCommitment": 3200.00,
  "ledgerBalances": [
    {
      "ledgerId": "f20e95d9-c5d8-4f26-ba83-ede436ad9513",
      "ledgerName": "Pessoal",
      "balance": 35000.00,
      "ledgerType": 0
    }
  ]
}
```

## Resumo de comportamento esperado

| Elemento        | Origem            | Label sugerido       |
|-----------------|-------------------|----------------------|
| Saldo principal | `totalBalance`    | Saldo / Saldo atual  |
| Renda do mês    | `monthlyIncome`   | Renda mensal         |
| Projeção        | `totalBalanceProjected` | Saldo projetado (30d) |
| Caixa livre     | `projectedFreeCash30d`  | Caixa livre projetada |
