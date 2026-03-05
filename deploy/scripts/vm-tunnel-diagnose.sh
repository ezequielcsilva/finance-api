#!/usr/bin/env bash
# Diagnóstico do Cloudflare Tunnel — rode na VM e envie a saída
set -euo pipefail
HOSTNAME="${1:-finance.contaclara.app}"

echo "=========================================="
echo "DIAGNÓSTICO TUNNEL + CADDY"
echo "=========================================="

echo ""
echo "=== 1. Containers na rede finance_stack ==="
docker network inspect finance_stack 2>/dev/null | grep -E '"Name":|"IPv4Address"' || echo "Rede finance_stack não encontrada"

echo ""
echo "=== 2. Status finance-caddy e cloudflared ==="
docker ps -a --format 'table {{.Names}}\t{{.Status}}\t{{.Ports}}' | grep -E 'finance-caddy|cloudflared|NAMES' || true

echo ""
echo "=== 3. cloudflared resolve finance-caddy? ==="
docker exec cloudflared nslookup finance-caddy 2>/dev/null || echo "Falhou (cloudflared pode não estar rodando)"

echo ""
echo "=== 4. Caddy responde em :80 (Host finance.dev)? ==="
docker run --rm --network finance_stack curlimages/curl:latest -s -o /dev/null -w "HTTP %{http_code}\n" -H "Host: finance.contaclara.app" http://finance-caddy:80/ 2>&1 || echo "Falhou"

echo ""
echo "=== 5. Caddy responde em :80 (Host 192.168.1.29)? ==="
docker run --rm --network finance_stack curlimages/curl:latest -s -o /dev/null -w "HTTP %{http_code}\n" -H "Host: 192.168.1.29" http://finance-caddy:80/ 2>&1 || echo "Falhou"

echo ""
echo "=== 6. config.js override ok? ==="
curl -s -H "Host: 192.168.1.29" http://127.0.0.1/config/config.js | head -1

echo ""
echo "=== 7. Teste externo HTTPS ($HOSTNAME) — do próprio servidor ==="
curl -sS -o /dev/null -w "HTTP %{http_code}\n" --connect-timeout 15 "https://${HOSTNAME}/" 2>&1 || echo "curl falhou"

echo ""
echo "=== 8. Últimas 20 linhas cloudflared ==="
docker logs cloudflared 2>&1 | tail -20

echo ""
echo "=== 9. Últimas 15 linhas Caddy (erros?) ==="
docker logs finance-caddy 2>&1 | tail -15

echo ""
echo "=== 10. Porta 80 e 443 escutando? ==="
ss -tlnp | grep -E ':80 |:443 ' || true

echo ""
echo "=== 11. OpenAPI /api/api — PathBase e ServerUrl da API ==="
docker exec finance-api env 2>/dev/null | grep -E '^PathBase=|^OpenApi__ServerUrl=' || echo "finance-api não rodando ou sem essas vars"

echo ""
echo "=== 12. OpenAPI doc: servers e sample path (api.contaclara.app) ==="
# Single-host: API sob /api; two-host: API na raiz
curl -sS -H "Host: api.contaclara.app" "http://127.0.0.1/openapi/v1.json" 2>/dev/null | head -c 500 || \
curl -sS -H "Host: api.contaclara.app" "http://127.0.0.1/api/openapi/v1.json" 2>/dev/null | head -c 500 || \
echo "Falhou (API pode não estar acessível)"

echo ""
echo "=== 13. JWT/Keycloak — MetadataAddress, JwksUriOverride, conectividade JWKS ==="
docker exec finance-api env 2>/dev/null | grep -E '^Authentication__MetadataAddress=|^Authentication__JwksUriOverride=' || echo "finance-api não rodando"
docker run --rm --network finance_stack curlimages/curl:latest -s --connect-timeout 3 -o /dev/null -w "JWKS (192.168.1.32:8081): HTTP %{http_code}\n" "http://192.168.1.32:8081/realms/finance/protocol/openid-connect/certs" 2>/dev/null || echo "Container não alcança Keycloak"
