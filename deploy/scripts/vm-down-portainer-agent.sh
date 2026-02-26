#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
PROJECT_NAME="${COMPOSE_PROJECT_NAME:-finance_portainer_agent}"

docker compose \
  -p "${PROJECT_NAME}" \
  -f "${ROOT_DIR}/deploy/compose/docker-compose.portainer-agent.yml" \
  down
