#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
PROJECT_NAME="${COMPOSE_PROJECT_NAME:-finance_portainer_agent}"

docker network inspect finance_stack >/dev/null 2>&1 || docker network create finance_stack

docker compose \
  -p "${PROJECT_NAME}" \
  -f "${ROOT_DIR}/deploy/compose/docker-compose.portainer-agent.yml" \
  up -d

docker compose \
  -p "${PROJECT_NAME}" \
  -f "${ROOT_DIR}/deploy/compose/docker-compose.portainer-agent.yml" \
  ps
