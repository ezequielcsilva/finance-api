#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
COMPOSE="${ROOT_DIR}/deploy/compose/docker-compose.cloudflared.yml"
ENV_FILE="${ROOT_DIR}/deploy/env/apps.env"

# Garantir que a rede existe (ajuste o nome se usar finance_stack ou outra)
docker network create reverse_proxy 2>/dev/null || true

docker compose --env-file "${ENV_FILE}" -f "${COMPOSE}" up -d
