#!/usr/bin/env bash
set -euo pipefail
ENV_FILE="${1:-.env.local-infra}"

if [[ ! -f "${ENV_FILE}" ]]; then
  echo "Arquivo nao encontrado: ${ENV_FILE}"
  exit 1
fi

set -a
source "${ENV_FILE}"
set +a

echo "Variaveis exportadas a partir de ${ENV_FILE}"
