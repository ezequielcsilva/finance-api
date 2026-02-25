#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"

docker compose \
  -f "${ROOT_DIR}/deploy/compose/docker-compose.portainer-agent.yml" \
  down
