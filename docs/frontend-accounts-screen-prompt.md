# Prompt: Melhorias na Tela de Contas Pessoais

Use este prompt no projeto de frontend para aprimorar a tela de contas conforme os dados disponíveis no endpoint `GET /accounts`.

## Contexto

O backend expõe as contas com os seguintes campos relevantes:

- **balance**: saldo atual (efetivado)
- **balanceProjected**: saldo atual + impacto de transações planejadas nos próximos 30 dias (somente contas correntes; `null` para cartões de crédito)
- **creditLimit**, **committedLimit**, **availableLimit**: para cartões
- **closingDay**, **dueDay**: para cartões (dia de fechamento e vencimento)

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

Para cartões, exibir a próxima data de vencimento em destaque:

- Calcular a data a partir de `dueDay` e mês atual
- Destacar visualmente (ex.: badge ou ícone de calendário)
- Se a data estiver próxima (ex.: até 5 dias), usar cor de aviso

### 4. Organização visual

- Manter distinção clara entre conta corrente (saldo disponível) e cartão (fatura atual, limite total, limite utilizado)
- Não exibir "Saldo Projetado" em cartões — o campo vem como `null` e não deve ser usado

## Dados de exemplo (API)

```json
{
  "id": "...",
  "name": "Banco Itaú",
  "accountType": 0,
  "balance": 5000.00,
  "balanceProjected": 4200.00,
  "creditLimit": null,
  "committedLimit": null,
  "availableLimit": null
},
{
  "id": "...",
  "name": "Visa infinit",
  "accountType": 1,
  "balance": -800.00,
  "balanceProjected": null,
  "creditLimit": 30000.00,
  "committedLimit": 800.00,
  "availableLimit": 29200.00,
  "dueDay": 20,
  "closingDay": 15
}
```

## Resumo de comportamento esperado

| Tipo           | Saldo disponível/fatura | Saldo projetado           | Limite / alertas                    |
|----------------|-------------------------|---------------------------|--------------------------------------|
| Conta corrente | `balance`               | `balanceProjected` quando diferente | N/A                                  |
| Cartão         | `balance` (fatura atual) | Não exibir (API envia null) | Barra de utilização com cores       |
