#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
COMPOSE_MAIN="${ROOT_DIR}/deploy/compose/docker-compose.apps.vm.yml"
COMPOSE_PORTS="${ROOT_DIR}/deploy/compose/docker-compose.apps.vm.ports.yml"
ENV_FILE="${ROOT_DIR}/deploy/env/apps.env"
REMOVE_ORPHANS="${REMOVE_ORPHANS:-false}"
PUBLISH_API_PORT="${PUBLISH_API_PORT:-false}"
PROJECT_NAME="${COMPOSE_PROJECT_NAME:-finance_api}"

if [[ "${PUBLISH_API_PORT}" == "true" ]]; then
  COMPOSE_ARGS=(-f "${COMPOSE_MAIN}" -f "${COMPOSE_PORTS}")
else
  COMPOSE_ARGS=(-f "${COMPOSE_MAIN}")
fi

# Corrige apps.env: BOM e backslash antes de # (ex.: \# Imagens; quebra docker compose --env-file)
[[ -f "${ENV_FILE}" ]] && { sed -i $'1s/^\xEF\xBB\xBF//' "${ENV_FILE}" 2>/dev/null; sed -i '1s/^\\#/#/' "${ENV_FILE}" 2>/dev/null; } || true

docker network create finance_stack >/dev/null 2>&1 || true
docker compose -p "${PROJECT_NAME}" --env-file "${ENV_FILE}" "${COMPOSE_ARGS[@]}" pull

# Evita conflito de nome quando existem containers legados/manuais
# com os mesmos nomes usados no compose.
docker rm -f finance-api finance-worker >/dev/null 2>&1 || true

if [[ "${REMOVE_ORPHANS}" == "true" ]]; then
  docker compose -p "${PROJECT_NAME}" --env-file "${ENV_FILE}" "${COMPOSE_ARGS[@]}" up -d --remove-orphans
else
  docker compose -p "${PROJECT_NAME}" --env-file "${ENV_FILE}" "${COMPOSE_ARGS[@]}" up -d
fi
docker compose -p "${PROJECT_NAME}" --env-file "${ENV_FILE}" "${COMPOSE_ARGS[@]}" ps
