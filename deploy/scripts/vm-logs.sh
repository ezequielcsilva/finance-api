#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
SERVICE="${1:-finance-api}"
docker compose --env-file "${ROOT_DIR}/deploy/env/apps.env" \
  -f "${ROOT_DIR}/deploy/compose/docker-compose.apps.vm.yml" logs -f "${SERVICE}"
