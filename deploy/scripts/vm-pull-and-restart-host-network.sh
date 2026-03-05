#!/usr/bin/env bash
# Deploy com network_mode: host para API/Worker — use quando o container
# não alcança a infra (192.168.1.32) e falha com IDX10500 ou "signature key was not found".
# Rode na VM: ./deploy/scripts/vm-pull-and-restart-host-network.sh
#
# Caddy é recriado com host-backend para resolver finance-api via host-gateway (evita 502).
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
COMPOSE_DIR="${ROOT_DIR}/deploy/compose"
COMPOSE_HOST="${COMPOSE_DIR}/docker-compose.apps.vm.host-network.yml"
COMPOSE_CADDY="${COMPOSE_DIR}/docker-compose.caddy.yml"
COMPOSE_CADDY_HOST="${COMPOSE_DIR}/docker-compose.caddy.host-backend.yml"
ENV_FILE="${ROOT_DIR}/deploy/env/apps.env"
PROJECT_NAME="${COMPOSE_PROJECT_NAME:-finance_api}"

[[ -f "${ENV_FILE}" ]] && { sed -i $'1s/^\xEF\xBB\xBF//' "${ENV_FILE}" 2>/dev/null; sed -i '1s/^\\#/#/' "${ENV_FILE}" 2>/dev/null; } || true

cd "${ROOT_DIR}"
docker network create finance_stack 2>/dev/null || true

docker rm -f finance-api finance-worker finance-caddy >/dev/null 2>&1 || true
docker compose -p "${PROJECT_NAME}" --env-file "${ENV_FILE}" -f "${COMPOSE_HOST}" pull
docker compose -p "${PROJECT_NAME}" --env-file "${ENV_FILE}" -f "${COMPOSE_HOST}" up -d

# Caddy precisa de extra_hosts (finance-api) para alcançar a API em host network.
# APPS_HOST_IP: use IP da VM (ex: 192.168.1.29) se host-gateway causar 502
docker compose -p "${PROJECT_NAME}" --env-file "${ENV_FILE}" -f "${COMPOSE_CADDY}" -f "${COMPOSE_CADDY_HOST}" up -d --force-recreate

docker compose -p "${PROJECT_NAME}" --env-file "${ENV_FILE}" -f "${COMPOSE_HOST}" ps
echo ""
echo "API e Worker em host-network. Caddy recriado com host-backend."
