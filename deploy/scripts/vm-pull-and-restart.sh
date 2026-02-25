#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
COMPOSE_FILE="${ROOT_DIR}/deploy/compose/docker-compose.apps.vm.yml"
ENV_FILE="${ROOT_DIR}/deploy/env/apps.env"
REMOVE_ORPHANS="${REMOVE_ORPHANS:-false}"

docker compose --env-file "${ENV_FILE}" -f "${COMPOSE_FILE}" pull
if [[ "${REMOVE_ORPHANS}" == "true" ]]; then
  docker compose --env-file "${ENV_FILE}" -f "${COMPOSE_FILE}" up -d --remove-orphans
else
  docker compose --env-file "${ENV_FILE}" -f "${COMPOSE_FILE}" up -d
fi
docker compose --env-file "${ENV_FILE}" -f "${COMPOSE_FILE}" ps
