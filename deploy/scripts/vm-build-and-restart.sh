#!/usr/bin/env bash
# Build local na VM (contorna GitHub Actions indisponível).
# Rode na apps-vm, a partir de /srv/finance/finance-api
#
# Do Mac (em duas etapas para evitar "travou"):
#   1. rsync -az --delete --exclude ".git" --exclude "deploy/env/*.env" ./ user@VM:/srv/finance/finance-api/
#   2. ssh -t user@VM "cd /srv/finance/finance-api && ./deploy/scripts/vm-build-and-restart.sh"
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
COMPOSE_MAIN="${ROOT_DIR}/deploy/compose/docker-compose.apps.vm.yml"
COMPOSE_PORTS="${ROOT_DIR}/deploy/compose/docker-compose.apps.vm.ports.yml"
ENV_FILE="${ROOT_DIR}/deploy/env/apps.env"
PROJECT_NAME="${COMPOSE_PROJECT_NAME:-finance_api}"
PUBLISH_API_PORT="${PUBLISH_API_PORT:-false}"

TAG_LOCAL="local-$(date +%Y%m%d-%H%M%S)"

cd "${ROOT_DIR}"

echo "==> Building finance-api:${TAG_LOCAL} (pode levar 5-10 min no primeiro build)"
docker build --progress=plain -t "finance-api:${TAG_LOCAL}" -f src/API/Finance.Api/Dockerfile .

echo "==> Building finance-worker:${TAG_LOCAL}"
docker build --progress=plain -t "finance-worker:${TAG_LOCAL}" -f src/Worker/Finance.Worker/Dockerfile .

# Atualiza apps.env para usar imagens locais
if grep -q '^GHCR_API_IMAGE=' "${ENV_FILE}"; then
  sed -i "s|^GHCR_API_IMAGE=.*|GHCR_API_IMAGE=finance-api:${TAG_LOCAL}|" "${ENV_FILE}"
else
  echo "GHCR_API_IMAGE=finance-api:${TAG_LOCAL}" >> "${ENV_FILE}"
fi
if grep -q '^GHCR_WORKER_IMAGE=' "${ENV_FILE}"; then
  sed -i "s|^GHCR_WORKER_IMAGE=.*|GHCR_WORKER_IMAGE=finance-worker:${TAG_LOCAL}|" "${ENV_FILE}"
else
  echo "GHCR_WORKER_IMAGE=finance-worker:${TAG_LOCAL}" >> "${ENV_FILE}"
fi

# Corrige BOM/backslash em apps.env
[[ -f "${ENV_FILE}" ]] && { sed -i $'1s/^\xEF\xBB\xBF//' "${ENV_FILE}" 2>/dev/null; sed -i '1s/^\\#/#/' "${ENV_FILE}" 2>/dev/null; } || true

docker network create finance_stack >/dev/null 2>&1 || true
docker rm -f finance-api finance-worker >/dev/null 2>&1 || true

if [[ "${PUBLISH_API_PORT}" == "true" ]]; then
  COMPOSE_ARGS=(-f "${COMPOSE_MAIN}" -f "${COMPOSE_PORTS}")
else
  COMPOSE_ARGS=(-f "${COMPOSE_MAIN}")
fi

echo "==> Starting containers (no pull - using local images)"
docker compose -p "${PROJECT_NAME}" --env-file "${ENV_FILE}" "${COMPOSE_ARGS[@]}" up -d

docker compose -p "${PROJECT_NAME}" --env-file "${ENV_FILE}" "${COMPOSE_ARGS[@]}" ps

echo "Done. Images: finance-api:${TAG_LOCAL}, finance-worker:${TAG_LOCAL}"
