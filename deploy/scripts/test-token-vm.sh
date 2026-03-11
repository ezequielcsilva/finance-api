#!/usr/bin/env bash
# Testa token JWT na API — rode na VM.
# Uso: TOKEN="eyJ..." ./deploy/scripts/test-token-vm.sh
# Ou: bash deploy/scripts/test-token-vm.sh
# (defina TOKEN antes, ou passe como arg)
TOKEN="${1:-$TOKEN}"
if [[ -z "$TOKEN" ]]; then
  echo "Uso: TOKEN='eyJhbGciOiJSUzI1NiIsInR5cCIgOiAiSldUIiwia2lkIiA6ICJzWWtUTTdBSDRWRzM5UVkwSmJmTTBHYWVldHZEUUNUbnpkLVJqMUw0NlFjIn0.eyJleHAiOjE3NzI3MzgwNjgsImlhdCI6MTc3MjczNjI2OCwianRpIjoiNGY1OWIzODctYTY4MS00ZDU0LWJiM2EtYzkzZjU3ZDcwNjFhIiwiaXNzIjoiaHR0cHM6Ly9rZXljbG9hay5jb250YWNsYXJhLmFwcC9yZWFsbXMvZmluYW5jZSIsImF1ZCI6WyJmaW5hbmNlLWFwaSIsImFjY291bnQiXSwic3ViIjoiMGQwZWI4YTktMjFmYS00MWRlLWE1NjUtYTgzYzExNTEwNWI5IiwidHlwIjoiQmVhcmVyIiwiYXpwIjoiZmluYW5jZS13ZWIiLCJzaWQiOiIwNjYwNTg1OC0wZjQ5LTQyZDMtODI5ZC03NjdmOWMwMjEyZWUiLCJhY3IiOiIxIiwiYWxsb3dlZC1vcmlnaW5zIjpbImh0dHBzOi8vY29udGFjbGFyYS5hcHAiXSwicmVhbG1fYWNjZXNzIjp7InJvbGVzIjpbInRlbmFudC1hZG1pbiIsIm9mZmxpbmVfYWNjZXNzIiwidW1hX2F1dGhvcml6YXRpb24iLCJkZWZhdWx0LXJvbGVzLWZpbmFuY2UiXX0sInJlc291cmNlX2FjY2VzcyI6eyJhY2NvdW50Ijp7InJvbGVzIjpbIm1hbmFnZS1hY2NvdW50IiwibWFuYWdlLWFjY291bnQtbGlua3MiLCJ2aWV3LXByb2ZpbGUiXX19LCJzY29wZSI6ImVtYWlsIHByb2ZpbGUiLCJlbWFpbF92ZXJpZmllZCI6dHJ1ZSwibmFtZSI6IkV6ZXF1aWVsIENhcmRvc28iLCJwcmVmZXJyZWRfdXNlcm5hbWUiOiJmYWxlY29tZXplcXVpZWxjYXJkb3NvQGdtYWlsLmNvbSIsImdpdmVuX25hbWUiOiJFemVxdWllbCIsImZhbWlseV9uYW1lIjoiQ2FyZG9zbyIsImVtYWlsIjoiZmFsZWNvbWV6ZXF1aWVsY2FyZG9zb0BnbWFpbC5jb20ifQ.Bz9UQ6LlRZBgxK3FWFMl8K7LNHqpiSbtjt8bv6prj2Hdsy0OJVAyw-J0cqgpbGeIYQO0J8Owpcg5YiJxKszZvMmO7RDgB9XJOP8ANKHijhq8HLCFmoq5eiqfydK9bTt9nMCm0AWEgC1Y0imp3WorpJyShH_cragdO800H6-2OVsll51FxKoz4hLpNpoucdOzsnLknCLg7IdHocqzz9RFfatK3e66XduiCDREVZNGgKH50BPJTrNzFob7vAqp3YmkIePprYdAAsNKZQdtIs1q8NOfQoImbCFgE6s0ekb2aRlsASLhO-G-HGPGdQTBBGH_DSwHKSB5gd563xm3PmvGjw' bash $0"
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
