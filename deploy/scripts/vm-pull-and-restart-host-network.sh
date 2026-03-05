#!/usr/bin/env bash
# Deploy com network_mode: host para API/Worker — use quando o container
# não alcança a infra (192.168.1.32) e falha com IDX10500.
# Rode na VM: ./deploy/scripts/vm-pull-and-restart-host-network.sh
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
COMPOSE_APPS="${ROOT_DIR}/deploy/compose/docker-compose.apps.vm.yml"
COMPOSE_HOST="${ROOT_DIR}/deploy/compose/docker-compose.apps.vm.host-network.yml"
ENV_FILE="${ROOT_DIR}/deploy/env/apps.env"
PROJECT_NAME="${COMPOSE_PROJECT_NAME:-finance_api}"

[[ -f "${ENV_FILE}" ]] && { sed -i $'1s/^\xEF\xBB\xBF//' "${ENV_FILE}" 2>/dev/null; sed -i '1s/^\\#/#/' "${ENV_FILE}" 2>/dev/null; } || true

docker network create finance_stack >/dev/null 2>&1 || true
docker compose -p "${PROJECT_NAME}" --env-file "${ENV_FILE}" \
  -f "${COMPOSE_APPS}" -f "${COMPOSE_HOST}" pull

docker rm -f finance-api finance-worker >/dev/null 2>&1 || true

docker compose -p "${PROJECT_NAME}" --env-file "${ENV_FILE}" \
  -f "${COMPOSE_APPS}" -f "${COMPOSE_HOST}" up -d

docker compose -p "${PROJECT_NAME}" --env-file "${ENV_FILE}" \
  -f "${COMPOSE_APPS}" -f "${COMPOSE_HOST}" ps

echo ""
echo "IMPORTANTE: Recrie o Caddy com host-backend para resolver finance-api:"
echo "  docker compose -f deploy/compose/docker-compose.caddy.yml -f deploy/compose/docker-compose.caddy.host-backend.yml up -d"
echo ""
