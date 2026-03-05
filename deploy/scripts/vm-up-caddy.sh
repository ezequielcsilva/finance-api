#!/usr/bin/env bash
# Deploy Caddy com Caddyfile correto para Cloudflare Tunnel
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
COMPOSE="${ROOT_DIR}/deploy/compose/docker-compose.caddy.yml"

docker network create finance_stack 2>/dev/null || true
docker compose -f "${COMPOSE}" up -d
