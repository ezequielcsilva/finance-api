-- =============================================================================
-- DDL EXPECTED — Baseline de referência para validação de schema
-- Fonte: EXECUTABLE_ARCHITECTURE_PLAN / MODULAR_ARCHITECTURE
-- Regra: Sem FK física entre schemas de módulos diferentes.
-- Integração cross-module por IDs + validação em application layer + eventos.
-- =============================================================================

CREATE EXTENSION IF NOT EXISTS pgcrypto;

-- -----------------------------------------------------------------------------
-- 2.1 Schemas
-- -----------------------------------------------------------------------------
CREATE SCHEMA IF NOT EXISTS tenancy;
CREATE SCHEMA IF NOT EXISTS cash;
CREATE SCHEMA IF NOT EXISTS taxonomy;
CREATE SCHEMA IF NOT EXISTS pockets;
CREATE SCHEMA IF NOT EXISTS credit_cards;
CREATE SCHEMA IF NOT EXISTS imports;
CREATE SCHEMA IF NOT EXISTS attachments;
CREATE SCHEMA IF NOT EXISTS reminders;
CREATE SCHEMA IF NOT EXISTS budgets;
CREATE SCHEMA IF NOT EXISTS reporting;

-- -----------------------------------------------------------------------------
-- 2.2 Tenancy (tenancy.*)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS tenancy.tenants (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  name VARCHAR(200) NOT NULL,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS tenancy.memberships (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL REFERENCES tenancy.tenants(id) ON DELETE CASCADE,
  user_id UUID NOT NULL,
  role VARCHAR(50) NOT NULL,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  UNIQUE (tenant_id, user_id)
);

CREATE INDEX IF NOT EXISTS ix_memberships_tenant_id ON tenancy.memberships(tenant_id);
CREATE INDEX IF NOT EXISTS ix_memberships_user_id ON tenancy.memberships(user_id);

CREATE TABLE IF NOT EXISTS tenancy.user_profiles (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  user_id UUID NOT NULL UNIQUE,
  email VARCHAR(256),
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now()
);

-- Planos (Planos/Assinaturas com Stripe)
CREATE TABLE IF NOT EXISTS tenancy.plans (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  code VARCHAR(50) UNIQUE NOT NULL,
  name VARCHAR(120) NOT NULL,
  is_active BOOLEAN NOT NULL DEFAULT true,
  sort_order INT NOT NULL,
  stripe_product_id VARCHAR(100),
  stripe_price_id VARCHAR(100),
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS tenancy.plan_entitlements (
  plan_id UUID PRIMARY KEY REFERENCES tenancy.plans(id) ON DELETE CASCADE,
  max_pf_ledgers INT NOT NULL,
  max_business_ledgers INT NOT NULL,
  max_accounts INT NOT NULL,
  max_cards INT NOT NULL,
  max_transactions_per_month INT NOT NULL,
  max_business_transactions_per_month INT NOT NULL,
  feature_pj_reporting_enabled BOOLEAN NOT NULL,
  feature_attachments_enabled BOOLEAN NOT NULL,
  feature_import_enabled BOOLEAN NOT NULL,
  feature_webhooks_enabled BOOLEAN NOT NULL,
  feature_advanced_projection_enabled BOOLEAN NOT NULL,
  feature_business_ledger_enabled BOOLEAN NOT NULL,
  feature_full_pj_enabled BOOLEAN NOT NULL
);

CREATE TABLE IF NOT EXISTS tenancy.subscriptions (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL REFERENCES tenancy.tenants(id) ON DELETE CASCADE UNIQUE,
  plan_id UUID NOT NULL REFERENCES tenancy.plans(id) ON DELETE RESTRICT,
  status INT NOT NULL,
  stripe_customer_id VARCHAR(100),
  stripe_subscription_id VARCHAR(100),
  current_period_start_utc TIMESTAMPTZ,
  current_period_end_utc TIMESTAMPTZ,
  cancel_at_period_end BOOLEAN NOT NULL DEFAULT false,
  started_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  expires_at_utc TIMESTAMPTZ
);

CREATE INDEX IF NOT EXISTS ix_subscriptions_plan_id ON tenancy.subscriptions(plan_id);

-- Idempotência do webhook Stripe (evita reprocessamento)
CREATE TABLE IF NOT EXISTS tenancy.billing_webhook_events (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  provider_key VARCHAR(50) NOT NULL,
  external_event_id VARCHAR(256) NOT NULL,
  processed_at_utc TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE UNIQUE INDEX IF NOT EXISTS ix_billing_webhook_events_provider_event
  ON tenancy.billing_webhook_events(provider_key, external_event_id);

CREATE TABLE IF NOT EXISTS tenancy.webhook_subscriptions (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL REFERENCES tenancy.tenants(id) ON DELETE CASCADE,
  url VARCHAR(2048) NOT NULL,
  secret VARCHAR(256) NOT NULL,
  events TEXT[] NOT NULL,
  is_active BOOLEAN NOT NULL DEFAULT true,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS tenancy.webhook_deliveries (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  subscription_id UUID NOT NULL REFERENCES tenancy.webhook_subscriptions(id),
  event_type VARCHAR(64) NOT NULL,
  payload_json JSONB NOT NULL,
  attempt_count INT NOT NULL DEFAULT 0,
  status INT NOT NULL,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  next_retry_at_utc TIMESTAMPTZ,
  last_attempt_at_utc TIMESTAMPTZ,
  response_status_code INT,
  response_body VARCHAR(4096),
  error_message VARCHAR(2048)
);

CREATE TABLE IF NOT EXISTS tenancy.business_entities (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  name VARCHAR(200) NOT NULL,
  document VARCHAR(32),
  is_active BOOLEAN NOT NULL DEFAULT true,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  updated_at_utc TIMESTAMPTZ
);

CREATE INDEX IF NOT EXISTS ix_business_entities_tenant_id ON tenancy.business_entities(tenant_id);
CREATE UNIQUE INDEX IF NOT EXISTS ux_business_entities_tenant_document
  ON tenancy.business_entities(tenant_id, document)
  WHERE document IS NOT NULL;

-- -----------------------------------------------------------------------------
-- 2.3 Taxonomy (taxonomy.*)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS taxonomy.categories (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  "group" VARCHAR(50) NOT NULL,
  name VARCHAR(100) NOT NULL,
  type INT NOT NULL DEFAULT 0,
  icon VARCHAR(50),
  color VARCHAR(20),
  parent_id UUID REFERENCES taxonomy.categories(id) ON DELETE SET NULL,
  sort_order INT NOT NULL DEFAULT 0,
  group_order INT NOT NULL DEFAULT 0,
  is_system BOOLEAN NOT NULL DEFAULT false,
  is_archived BOOLEAN NOT NULL DEFAULT false,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  updated_at_utc TIMESTAMPTZ,
  UNIQUE (tenant_id, type, "group", name)
);

CREATE INDEX IF NOT EXISTS ix_categories_tenant_id ON taxonomy.categories(tenant_id);
CREATE INDEX IF NOT EXISTS ix_categories_parent_id ON taxonomy.categories(parent_id);
CREATE INDEX IF NOT EXISTS ix_categories_tenant_archived ON taxonomy.categories(tenant_id, is_archived);

CREATE TABLE IF NOT EXISTS taxonomy.tags (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  name VARCHAR(80) NOT NULL,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  UNIQUE (tenant_id, name)
);

CREATE INDEX IF NOT EXISTS ix_tags_tenant_id ON taxonomy.tags(tenant_id);

-- -----------------------------------------------------------------------------
-- 2.4 Cash (cash.*)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS cash.ledgers (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  type INT NOT NULL,
  name VARCHAR(200) NOT NULL,
  business_entity_id UUID,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  CONSTRAINT chk_ledger_business_entity CHECK (
    (type = 0 AND business_entity_id IS NULL)
    OR (type = 1 AND business_entity_id IS NOT NULL)
  )
);

CREATE INDEX IF NOT EXISTS ix_ledgers_tenant_id ON cash.ledgers(tenant_id);
CREATE INDEX IF NOT EXISTS ix_ledgers_business_entity_id ON cash.ledgers(business_entity_id);

CREATE TABLE IF NOT EXISTS cash.banks (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  code VARCHAR(10) NOT NULL UNIQUE,
  name VARCHAR(200) NOT NULL,
  is_active BOOLEAN NOT NULL DEFAULT true,
  logo_url VARCHAR(500),
  logo_key VARCHAR(255),
  brand_color VARCHAR(7),
  country_code CHAR(2) DEFAULT 'BR',
  display_name VARCHAR(200),
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS cash.accounts (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  ledger_id UUID NOT NULL REFERENCES cash.ledgers(id) ON DELETE RESTRICT,
  name VARCHAR(200) NOT NULL,
  account_number VARCHAR(50) NOT NULL,
  account_type INT NOT NULL DEFAULT 0,
  parent_account_id UUID REFERENCES cash.accounts(id) ON DELETE RESTRICT,
  bank_id UUID REFERENCES cash.banks(id) ON DELETE SET NULL,
  agency VARCHAR(20),
  color VARCHAR(7),
  icon VARCHAR(50),
  currency_code CHAR(3) NOT NULL DEFAULT 'BRL',
  is_archived BOOLEAN NOT NULL DEFAULT false,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  CONSTRAINT chk_account_type CHECK (account_type IN (0, 1, 2, 3)),
  CONSTRAINT chk_parent_account_only_for_pocket CHECK (
    (account_type = 3 AND parent_account_id IS NOT NULL)
    OR (account_type <> 3 AND parent_account_id IS NULL)
  ),
  CONSTRAINT chk_parent_not_self CHECK (parent_account_id IS NULL OR parent_account_id <> id)
);

CREATE INDEX IF NOT EXISTS ix_accounts_tenant_id ON cash.accounts(tenant_id);
CREATE INDEX IF NOT EXISTS ix_accounts_ledger_id ON cash.accounts(ledger_id);
CREATE INDEX IF NOT EXISTS ix_accounts_parent_account_id ON cash.accounts(parent_account_id);
CREATE INDEX IF NOT EXISTS ix_accounts_bank_id ON cash.accounts(bank_id);

CREATE TABLE IF NOT EXISTS cash.transactions (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  account_id UUID NOT NULL REFERENCES cash.accounts(id) ON DELETE RESTRICT,
  amount NUMERIC(18,2) NOT NULL,
  description VARCHAR(500) NOT NULL,
  notes VARCHAR(2000),
  occurred_at_utc TIMESTAMPTZ NOT NULL,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  reversal_of_transaction_id UUID REFERENCES cash.transactions(id) ON DELETE SET NULL,
  transfer_group_id UUID,
  transfer_kind VARCHAR(50),
  category_id UUID,
  CONSTRAINT chk_amount_not_zero CHECK (amount <> 0)
);

CREATE INDEX IF NOT EXISTS ix_transactions_account_occurred ON cash.transactions(account_id, occurred_at_utc);
CREATE INDEX IF NOT EXISTS ix_transactions_tenant_account ON cash.transactions(tenant_id, account_id);
CREATE INDEX IF NOT EXISTS ix_transactions_transfer_group ON cash.transactions(transfer_group_id);

-- transaction_tags: many-to-many com taxonomy.tags (tag_id sem FK cross-schema)
CREATE TABLE IF NOT EXISTS cash.transaction_tags (
  transaction_id UUID NOT NULL REFERENCES cash.transactions(id) ON DELETE CASCADE,
  tag_id UUID NOT NULL,
  PRIMARY KEY (transaction_id, tag_id)
);

CREATE INDEX IF NOT EXISTS ix_transaction_tags_transaction ON cash.transaction_tags(transaction_id);
CREATE INDEX IF NOT EXISTS ix_transaction_tags_tag ON cash.transaction_tags(tag_id);

CREATE TABLE IF NOT EXISTS cash.idempotency_keys (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  key VARCHAR(100) NOT NULL,
  scope VARCHAR(100) NOT NULL,
  request_hash VARCHAR(64),
  response_json JSONB NOT NULL,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  UNIQUE (tenant_id, key, scope)
);

CREATE INDEX IF NOT EXISTS ix_idempotency_keys_tenant_scope ON cash.idempotency_keys(tenant_id, scope);

CREATE TABLE IF NOT EXISTS cash.outbox_messages (
  id UUID PRIMARY KEY,
  type VARCHAR(500) NOT NULL,
  content JSONB NOT NULL,
  occurred_on_utc TIMESTAMPTZ NOT NULL,
  processed_on_utc TIMESTAMPTZ,
  error TEXT,
  trace_parent VARCHAR(256),
  trace_state TEXT
);

CREATE INDEX IF NOT EXISTS ix_cash_outbox_processed
  ON cash.outbox_messages(processed_on_utc)
  WHERE processed_on_utc IS NULL;

CREATE TABLE IF NOT EXISTS cash.outbox_message_consumers (
  outbox_message_id UUID NOT NULL,
  name VARCHAR(500) NOT NULL,
  PRIMARY KEY (outbox_message_id, name)
);

-- ledger_periods (mesmo schema cash)
CREATE TABLE IF NOT EXISTS cash.ledger_periods (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  ledger_id UUID NOT NULL,
  year INT NOT NULL,
  month INT NOT NULL,
  is_closed BOOLEAN NOT NULL DEFAULT false,
  closed_at_utc TIMESTAMPTZ,
  closed_by_user_id UUID,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  UNIQUE (tenant_id, ledger_id, year, month)
);

-- inbox (cash)
CREATE TABLE IF NOT EXISTS cash.inbox_messages (
  id UUID PRIMARY KEY,
  type VARCHAR(500) NOT NULL,
  content JSONB NOT NULL,
  occurred_on_utc TIMESTAMPTZ NOT NULL,
  processed_on_utc TIMESTAMPTZ,
  error TEXT
);

CREATE TABLE IF NOT EXISTS cash.inbox_message_consumers (
  inbox_message_id UUID NOT NULL,
  name VARCHAR(500) NOT NULL,
  PRIMARY KEY (inbox_message_id, name)
);

-- -----------------------------------------------------------------------------
-- 2.5 Pockets (pockets.*)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS pockets.pockets (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  ledger_id UUID NOT NULL,
  account_id UUID NOT NULL,
  name VARCHAR(200) NOT NULL,
  description VARCHAR(500),
  color VARCHAR(7),
  icon VARCHAR(50),
  target_amount NUMERIC(18,2),
  target_date DATE,
  is_active BOOLEAN NOT NULL DEFAULT true,
  is_archived BOOLEAN NOT NULL DEFAULT false,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  updated_at_utc TIMESTAMPTZ,
  UNIQUE (account_id)
);

CREATE INDEX IF NOT EXISTS ix_pockets_tenant_id ON pockets.pockets(tenant_id);
CREATE INDEX IF NOT EXISTS ix_pockets_ledger_id ON pockets.pockets(ledger_id);
CREATE INDEX IF NOT EXISTS ix_pockets_account_id ON pockets.pockets(account_id);

-- -----------------------------------------------------------------------------
-- 2.6 CreditCards (credit_cards.*)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS credit_cards.cards (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  ledger_id UUID NOT NULL,
  name VARCHAR(200) NOT NULL,
  closing_day INT NOT NULL CHECK (closing_day BETWEEN 1 AND 31),
  due_day INT NOT NULL CHECK (due_day BETWEEN 1 AND 31),
  credit_limit NUMERIC(18,2),
  color VARCHAR(7),
  last4 CHAR(4),
  network VARCHAR(20),
  currency_code CHAR(3) NOT NULL DEFAULT 'BRL',
  bank_id UUID,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS credit_cards.statements (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  card_id UUID NOT NULL REFERENCES credit_cards.cards(id) ON DELETE CASCADE,
  year INT NOT NULL,
  month INT NOT NULL,
  due_date DATE NOT NULL,
  status VARCHAR(20) NOT NULL,
  total_charges NUMERIC(18,2) NOT NULL DEFAULT 0,
  total_payments NUMERIC(18,2) NOT NULL DEFAULT 0,
  period_start_at_utc TIMESTAMPTZ NOT NULL,
  period_end_at_utc TIMESTAMPTZ NOT NULL,
  closing_at_utc TIMESTAMPTZ,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  closed_at_utc TIMESTAMPTZ,
  UNIQUE (card_id, year, month)
);

CREATE INDEX IF NOT EXISTS ix_credit_cards_statements_card_period
  ON credit_cards.statements(card_id, period_start_at_utc, period_end_at_utc);

CREATE TABLE IF NOT EXISTS credit_cards.charges (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  statement_id UUID NOT NULL REFERENCES credit_cards.statements(id) ON DELETE RESTRICT,
  amount NUMERIC(18,2) NOT NULL,
  description VARCHAR(500),
  occurred_at_utc TIMESTAMPTZ NOT NULL,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  category_id UUID,
  notes VARCHAR(2000),
  installment_group_id UUID,
  installment_index INT,
  installment_count INT,
  CONSTRAINT chk_charge_amount_non_positive CHECK (amount <= 0)
);

CREATE TABLE IF NOT EXISTS credit_cards.charge_tags (
  charge_id UUID NOT NULL REFERENCES credit_cards.charges(id) ON DELETE CASCADE,
  tag_id UUID NOT NULL,
  PRIMARY KEY (charge_id, tag_id)
);

CREATE TABLE IF NOT EXISTS credit_cards.payments (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  statement_id UUID NOT NULL REFERENCES credit_cards.statements(id) ON DELETE RESTRICT,
  amount NUMERIC(18,2) NOT NULL,
  occurred_at_utc TIMESTAMPTZ NOT NULL,
  description VARCHAR(500),
  transfer_group_id UUID NOT NULL,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  CONSTRAINT chk_payment_amount_positive CHECK (amount > 0)
);

-- -----------------------------------------------------------------------------
-- 2.7 Imports (imports.*)
-- Spec: date/amount/description nullable; raw_line_json JSONB NULL; dedup_hash nullable
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS imports.import_mappings (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  source_key VARCHAR(100) NOT NULL,
  date_column VARCHAR(100),
  amount_column VARCHAR(100),
  description_column VARCHAR(100),
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  UNIQUE (tenant_id, source_key)
);

CREATE TABLE IF NOT EXISTS imports.import_jobs (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  file_name VARCHAR(500) NOT NULL,
  account_id UUID,
  card_id UUID,
  mapping_id UUID REFERENCES imports.import_mappings(id) ON DELETE SET NULL,
  source_key VARCHAR(100) NOT NULL,
  original_file_hash VARCHAR(64) NOT NULL,
  status VARCHAR(50) NOT NULL,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  completed_at_utc TIMESTAMPTZ,
  CONSTRAINT chk_import_dest CHECK (account_id IS NOT NULL OR card_id IS NOT NULL)
);

CREATE TABLE IF NOT EXISTS imports.import_staging (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  job_id UUID NOT NULL REFERENCES imports.import_jobs(id) ON DELETE CASCADE,
  row_index INT NOT NULL,
  occurred_at_utc TIMESTAMPTZ NOT NULL,
  amount NUMERIC(18,2) NOT NULL,
  description VARCHAR(500),
  description_normalized VARCHAR(500),
  category_id UUID,
  duplicate_of_id UUID REFERENCES imports.import_staging(id),
  dedup_hash VARCHAR(64),
  raw_line_json JSONB
);

CREATE INDEX IF NOT EXISTS ix_imports_staging_job_dedup
  ON imports.import_staging(job_id, dedup_hash)
  WHERE dedup_hash IS NOT NULL;

-- -----------------------------------------------------------------------------
-- 2.8 Attachments (attachments.*)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS attachments.attachments (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  owner_type VARCHAR(50) NOT NULL,
  owner_id UUID NOT NULL,
  file_name VARCHAR(500) NOT NULL,
  content_type VARCHAR(100) NOT NULL,
  size_bytes BIGINT NOT NULL,
  storage_provider VARCHAR(20) NOT NULL,
  storage_key VARCHAR(500) NOT NULL,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now()
);

-- -----------------------------------------------------------------------------
-- 2.9 Budgets (budgets.*)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS budgets.category_budgets (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  ledger_id UUID NULL,
  category_id UUID NOT NULL,
  period_year INT NOT NULL,
  period_month INT NOT NULL CHECK (period_month BETWEEN 1 AND 12),
  amount NUMERIC(14,2) NOT NULL,
  currency_code VARCHAR(3) NOT NULL DEFAULT 'BRL',
  notes TEXT NULL,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  updated_at_utc TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_category_budgets_ledger
  ON budgets.category_budgets(tenant_id, ledger_id, category_id, period_year, period_month)
  WHERE ledger_id IS NOT NULL;

CREATE UNIQUE INDEX IF NOT EXISTS ux_category_budgets_global
  ON budgets.category_budgets(tenant_id, category_id, period_year, period_month)
  WHERE ledger_id IS NULL;

CREATE INDEX IF NOT EXISTS ix_category_budgets_period
  ON budgets.category_budgets(tenant_id, ledger_id, period_year, period_month);

CREATE INDEX IF NOT EXISTS ix_category_budgets_category_period
  ON budgets.category_budgets(tenant_id, category_id, period_year, period_month);

CREATE TABLE IF NOT EXISTS budgets.budget_templates (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  ledger_id UUID NULL,
  category_id UUID NOT NULL,
  amount NUMERIC(14,2) NOT NULL,
  currency_code VARCHAR(3) NOT NULL DEFAULT 'BRL',
  recurrence_type INT NOT NULL,
  start_year INT NOT NULL,
  start_month INT NOT NULL CHECK (start_month BETWEEN 1 AND 12),
  end_year INT NULL,
  end_month INT NULL CHECK (end_month IS NULL OR end_month BETWEEN 1 AND 12),
  is_active BOOLEAN NOT NULL DEFAULT true,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  updated_at_utc TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ix_budget_templates_tenant_ledger_active
  ON budgets.budget_templates(tenant_id, ledger_id, is_active);

-- -----------------------------------------------------------------------------
-- 2.10 Reminders (reminders.*)
-- -----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS reminders.reminders (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  owner_type VARCHAR(50) NOT NULL,
  owner_id UUID NOT NULL,
  remind_at_utc TIMESTAMPTZ NOT NULL,
  message VARCHAR(500),
  status VARCHAR(20) NOT NULL,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  triggered_at_utc TIMESTAMPTZ
);

-- -----------------------------------------------------------------------------
-- Schemas adicionais no repo (não no plano original, documentados aqui)
-- -----------------------------------------------------------------------------
-- cash_recurring: placeholder Fase 3 (repo implementou)
CREATE SCHEMA IF NOT EXISTS cash_recurring;

CREATE TABLE IF NOT EXISTS cash_recurring.recurring_rules (
  id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
  tenant_id UUID NOT NULL,
  account_id UUID,
  credit_card_id UUID,
  amount NUMERIC(18,2) NOT NULL,
  description VARCHAR(500) NOT NULL,
  frequency INT NOT NULL,
  start_date_utc TIMESTAMPTZ NOT NULL,
  end_date_utc TIMESTAMPTZ,
  day_of_week INT,
  day_of_month INT,
  month_of_year INT,
  category_id UUID,
  notes VARCHAR(2000),
  is_active BOOLEAN NOT NULL,
  created_at_utc TIMESTAMPTZ NOT NULL DEFAULT now(),
  next_occurrence_utc TIMESTAMPTZ NOT NULL,
  CONSTRAINT chk_recurring_target CHECK (
    (account_id IS NOT NULL AND credit_card_id IS NULL)
    OR (account_id IS NULL AND credit_card_id IS NOT NULL)
  )
);

CREATE INDEX IF NOT EXISTS ix_recurring_rules_tenant_next
  ON cash_recurring.recurring_rules(tenant_id, next_occurrence_utc);

-- common: event_log (audit/LGPD)
CREATE SCHEMA IF NOT EXISTS common;

CREATE TABLE IF NOT EXISTS common.event_log (
  event_id UUID PRIMARY KEY,
  tenant_id UUID NOT NULL,
  occurred_at_utc TIMESTAMPTZ NOT NULL,
  event_type VARCHAR(120) NOT NULL,
  aggregate_type VARCHAR(80),
  aggregate_id UUID,
  actor_user_id VARCHAR(120),
  severity VARCHAR(16),
  correlation_id VARCHAR(64),
  data JSONB NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_event_log_tenant_id_aggregate_type_aggregate_id
  ON common.event_log(tenant_id, aggregate_type, aggregate_id);
CREATE INDEX IF NOT EXISTS ix_event_log_tenant_id_event_type_occurred_at_utc
  ON common.event_log(tenant_id, event_type, occurred_at_utc);
CREATE INDEX IF NOT EXISTS ix_event_log_tenant_id_occurred_at_utc
  ON common.event_log(tenant_id, occurred_at_utc);

-- -----------------------------------------------------------------------------
-- Seeds (planos): via migrations (AddPlansAndStripeToSubscriptions)
-- Catálogo: FREE, PF_PLUS, BUSINESS, BUSINESS_PLUS (planCodes únicos em tenancy.plans)
-- -----------------------------------------------------------------------------

-- -----------------------------------------------------------------------------
-- Observações (não enforceable por constraint):
-- - tenant_id em memberships/subscriptions/user_profiles: referência lógica a tenancy.tenants
-- - tenant_id em categories/tags: referência lógica (validação em application)
-- - ledger_id/account_id em pockets: referência lógica a cash (cross-module)
-- - category_id em transactions: referência lógica a taxonomy.categories
-- - tag_id em transaction_tags: referência lógica a taxonomy.tags
-- - category_id/ledger_id em budgets: referência lógica (validação via ACL)
-- -----------------------------------------------------------------------------
