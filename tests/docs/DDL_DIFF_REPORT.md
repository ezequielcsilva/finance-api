# DDL Diff Report — Migrations vs DDL_EXPECTED.sql

Gerado em: 2026-03-11 23:44:27Z

## 1. Schemas

| Esperado (plano) | Repo (migrations) | Status |
|------------------|--------------------|--------|
| tenancy | tenancy | OK |
| cash | cash | OK |
| taxonomy | taxonomy | OK |
| pockets | pockets | OK |
| budgets | budgets | OK |
| reporting | reporting | OK |
| common | common | OK |
| attachments | attachments | OK |
| reminders | reminders | OK |
| imports | imports | OK |

**Schemas extras no repo (não no plano):** cash_recurring, credit_cards, public
- `analytics` = Reporting (plano usa `reporting.*`)
- `cash_recurring` = placeholder Fase 3

## 2. FK Cross-Schema

Nenhuma FK cross-schema encontrada (conforme plano).

## 3. Tabelas por schema

### attachments
__EFMigrationsHistory, attachments

### budgets
__EFMigrationsHistory, budget_templates, category_budgets

### cash
__EFMigrationsHistory, accounts, banks, idempotency_keys, inbox_message_consumers, inbox_messages, ledger_periods, ledgers, outbox_message_consumers, outbox_messages, transaction_tags, transactions

### cash_recurring
recurring_rules

### common
__EFMigrationsHistory, event_log

### credit_cards
__EFMigrationsHistory, cards, charge_tags, charges, payments, statements

### imports
__EFMigrationsHistory, import_jobs, import_mappings, import_staging

### pockets
__EFMigrationsHistory, idempotency_keys, inbox_message_consumers, inbox_messages, outbox_message_consumers, outbox_messages, pockets

### public


### reminders
__EFMigrationsHistory, reminders

### reporting
__EFMigrationsHistory, cash_daily_snapshots, inbox_message_consumers, inbox_messages, ledger_balance_snapshots, obligation_snapshots

### taxonomy
__EFMigrationsHistory, categories, tags

### tenancy
__EFMigrationsHistory, billing_webhook_events, business_entities, memberships, outbox_message_consumers, outbox_messages, plan_entitlements, plans, subscriptions, tenants, user_profiles, webhook_deliveries, webhook_subscriptions

## 4. Tenancy — FKs internas

- memberships -> tenants: OK
- subscriptions -> tenants: OK
