#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
COMPOSE_MAIN="${ROOT_DIR}/deploy/compose/docker-compose.apps.vm.yml"
COMPOSE_PORTS="${ROOT_DIR}/deploy/compose/docker-compose.apps.vm.ports.yml"
ENV_FILE="${ROOT_DIR}/deploy/env/apps.env"
PUBLISH_API_PORT="${PUBLISH_API_PORT:-false}"

docker network create finance_stack >/dev/null 2>&1 || true

if [[ "${PUBLISH_API_PORT}" == "true" ]]; then
  docker compose --env-file "${ENV_FILE}" -f "${COMPOSE_MAIN}" -f "${COMPOSE_PORTS}" up -d
else
  docker compose --env-file "${ENV_FILE}" -f "${COMPOSE_MAIN}" up -d
fi
