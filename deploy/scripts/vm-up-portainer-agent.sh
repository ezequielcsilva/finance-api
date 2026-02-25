#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"

docker network inspect finance_stack >/dev/null 2>&1 || docker network create finance_stack

docker compose \
  -f "${ROOT_DIR}/deploy/compose/docker-compose.portainer-agent.yml" \
  up -d

docker compose \
  -f "${ROOT_DIR}/deploy/compose/docker-compose.portainer-agent.yml" \
  ps
