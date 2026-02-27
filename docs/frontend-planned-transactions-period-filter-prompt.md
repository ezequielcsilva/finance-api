# Prompt: Migração do endpoint GET /planned-transactions para filtro por período

Use este prompt no projeto de frontend para ajustar as chamadas a `GET /planned-transactions`, que passou a aceitar filtro por período (`from`/`to`), alinhado ao `GET /accounts/{id}/transactions`. Isso reduz o número de requisições ao backend.

## Mudança na API (breaking)

- **Antes:** `GET /planned-transactions?year=YYYY&month=MM&ledgerId=<opcional>` (exigia `year` e `month`)
- **Agora:** `GET /planned-transactions?from=YYYY-MM-DD&to=YYYY-MM-DD&ledgerId=<opcional>`

## Novo contrato

| Parâmetro | Tipo | Obrigatório | Descrição |
|-----------|------|-------------|-----------|
| `from` | DateOnly (YYYY-MM-DD) | Não | Início do intervalo (inclusivo). Se omitido, usa "hoje - 1 mês" |
| `to` | DateOnly (YYYY-MM-DD) | Não | Fim do intervalo (inclusivo). Se omitido, usa "hoje" |
| `ledgerId` | Guid | Não | Filtrar por ledger específico |

**Regras:**
- O intervalo é **inclusivo** (`plannedDate >= from && plannedDate <= to`).
- Se `from` e `to` forem omitidos: defaults = **último mês** (igual ao `GET /accounts/{id}/transactions`).
- **Range máximo:** 365 dias. Requisições com intervalo maior retornam 400.
- Se `from > to`: retorna 400 com erro de validação.

## Exemplos de chamada

```http
# Mês de março 2026
GET /api/v1/planned-transactions?from=2026-03-01&to=2026-03-31

# Mês de março 2026, filtrado por ledger
GET /api/v1/planned-transactions?from=2026-03-01&to=2026-03-31&ledgerId=<guid>

# Sem parâmetros: retorna último mês (defaults)
GET /api/v1/planned-transactions

# Ciclo de fatura do cartão (ex.: fechamento dia 13, vencimento dia 20)
# Ex.: ciclo março = 14/fev a 13/mar — ajustar conforme closingDay/dueDay da conta
GET /api/v1/planned-transactions?from=2026-02-14&to=2026-03-13&ledgerId=<guid>
```

## Ajustes necessários no frontend

### 1. Substituir year/month por from/to

Onde hoje se monta a URL com `year` e `month`:

```javascript
// Antes
const url = `/api/v1/planned-transactions?year=${year}&month=${month}`;

// Depois
const from = `${year}-${String(month).padStart(2, '0')}-01`;
const lastDay = new Date(year, month, 0).getDate();
const to = `${year}-${String(month).padStart(2, '0')}-${lastDay}`;
const url = `/api/v1/planned-transactions?from=${from}&to=${to}`;
```

### 2. Parar de "loopar meses"

Se o frontend hoje faz **várias requisições** (uma por mês) para montar uma lista ampla:

```javascript
// Evitar
const months = [1, 2, 3]; // março, abril, maio
for (const m of months) {
  const data = await fetch(`/planned-transactions?year=2026&month=${m}`);
  // ...
}
```

Faça **uma única requisição** cobrindo o intervalo:

```javascript
// Preferir
const from = '2026-03-01';
const to = '2026-05-31';
const data = await fetch(`/api/v1/planned-transactions?from=${from}&to=${to}`);
```

Se o intervalo superar 365 dias, divida em chunks de até 365 dias.

### 3. Tela por mês selecionado

Para a tela que mostra o mês escolhido pelo usuário:

```javascript
function getMonthRange(year, month) {
  const from = new Date(year, month - 1, 1);
  const to = new Date(year, month, 0);
  return {
    from: from.toISOString().slice(0, 10), // YYYY-MM-DD
    to: to.toISOString().slice(0, 10),
  };
}

const { from, to } = getMonthRange(2026, 3);
const url = `/api/v1/planned-transactions?from=${from}&to=${to}`;
```

### 4. Cartão: ciclo de fatura

Para exibir compromissos do ciclo de fatura do cartão, use o intervalo do ciclo (fechamento dia X até fechamento dia X-1 do mês seguinte). Exemplo com `closingDay = 13`:

```javascript
// Ciclo março: 14/fev a 13/mar
const from = '2026-02-14';
const to = '2026-03-13';
const url = `/api/v1/planned-transactions?from=${from}&to=${to}`;
```

## Erros esperados

| Código | Situação | Ação no frontend |
|--------|----------|------------------|
| 400 | `from > to` | Exibir mensagem "Data inicial deve ser anterior ou igual à data final" |
| 400 | Range > 365 dias | Dividir em requisições menores ou avisar o usuário sobre o limite |

## Resumo

- Trocar `year`/`month` por `from`/`to` (DateOnly, formato YYYY-MM-DD).
- Fazer **1 requisição por intervalo** em vez de 1 por mês.
- Usar os mesmos defaults do `GET /accounts/{id}/transactions` quando omitir período.
- Consultar `docs/frontend-credit-card-purchases-and-payment-prompt.md` e `docs/frontend-accounts-screen-prompt.md` para exemplos contextuais de uso.
