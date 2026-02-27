# Prompt: Usar campo `currentAmount` no GET /goals

Use este prompt no projeto de frontend para exibir o progresso das metas usando o novo campo `currentAmount` retornado pela API.

## Mudança na API (não breaking)

- **Antes:** DTO retornava `id`, `ledgerId`, `name`, `monthlyContribution`, `targetAmount`, `targetDate`, `isActive`, `reserveAccountId`, `dayOfMonth` (sem valor acumulado).
- **Agora:** Campo adicional `currentAmount` (number) no DTO de resposta.

## Novo contrato

| Campo          | Tipo   | Descrição                                                                 |
|----------------|--------|---------------------------------------------------------------------------|
| `currentAmount`| number | Valor já economizado na meta. Se `reserveAccountId` existir e a conta pertencer ao mesmo ledger, usa saldo atual da conta reserva; senão, retorna 0. |

## Regras de negócio (backend)

1. Se `reserveAccountId` existir e a conta pertencer ao mesmo tenant/ledger da meta: `currentAmount` = saldo atual da conta reserva (soma das transações).
2. Se `reserveAccountId` for null: `currentAmount = 0`.
3. Se a conta reserva pertencer a outro ledger: `currentAmount = 0` (isolamento entre ledgers).
4. O frontend usa `currentAmount` para calcular progresso: `(currentAmount / targetAmount) * 100` (considerando `targetAmount` opcional e > 0).

**Modelo cofrinho:** aportes = transferências da conta corrente para a conta reserva (meta); resgates = transferências da conta reserva de volta para a conta corrente (receita).

## Uso no frontend

```typescript
// Exemplo de cálculo de progresso
interface Goal {
  id: string;
  ledgerId: string;
  name: string;
  monthlyContribution: number;
  targetAmount?: number;
  targetDate?: string;
  isActive: boolean;
  reserveAccountId?: string;
  dayOfMonth?: number;
  currentAmount: number;  // novo campo
}

function getProgressPercent(goal: Goal): number | null {
  if (!goal.targetAmount || goal.targetAmount <= 0) return null;
  return Math.min(100, (goal.currentAmount / goal.targetAmount) * 100);
}
```

## Atualizações sugeridas

1. **Tipos:** incluir `currentAmount: number` no tipo/interface do item de goal retornado por `GET /api/v1/goals`.
2. **UI:** exibir barra de progresso ou percentual usando `currentAmount` e `targetAmount`.
3. **Fallback:** quando `targetAmount` for null ou 0, exibir apenas `currentAmount` (ex.: "R$ 1.500 economizados") sem percentual.
