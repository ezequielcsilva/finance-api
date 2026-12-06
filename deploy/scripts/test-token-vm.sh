#!/usr/bin/env bash
# Testa token JWT na API — rode na VM.
# Uso: TOKEN="eyJ..." ./deploy/scripts/test-token-vm.sh
# Ou: bash deploy/scripts/test-token-vm.sh
# (defina TOKEN antes, ou passe como arg)
TOKEN="${1:-$TOKEN}"
if [[ -z "$TOKEN" ]]; then
  echo "Uso: TOKEN='<seu-access-token>' bash $0"
  echo "Ou: bash $0 'seu_jwt'"
  exit 1
fi
echo "=== Testando POST /api/v1/me/bootstrap ==="
echo "Substitua TENANT_ID pelo UUID do tenant do usuario."
curl -sS -w "\n\nHTTP %{http_code}\n" -X POST \
  -H "Host: api.contaclara.app" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -H "X-Tenant-Id: ff85a58f-b762-4a22-85b8-59c03139744a" \
  "http://127.0.0.1/api/v1/me/bootstrap" -d '{}'
