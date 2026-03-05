#!/usr/bin/env bash
# Diagnóstico do Cloudflare Tunnel — rode na VM e envie a saída
set -euo pipefail
HOSTNAME="${1:-finance.dev.contaclara.app}"

echo "=== 1. Containers na rede finance_stack ==="
docker network inspect finance_stack 2>/dev/null | grep -E '"Name":|"IPv4Address"' || echo "Rede finance_stack não encontrada"

echo ""
echo "=== 2. Nome do container Caddy ==="
docker ps --format '{{.Names}}\t{{.Status}}' | grep -i caddy || echo "Nenhum container com 'caddy' no nome"

echo ""
echo "=== 3. Cloudflared resolve finance-caddy? ==="
docker exec cloudflared nslookup finance-caddy 2>&1 || echo "Falhou (cloudflared pode não estar rodando)"

echo ""
echo "=== 4. Caddy responde (curl de dentro da rede)? ==="
docker run --rm --network finance_stack curlimages/curl -s -o /dev/null -w "HTTP %{http_code}\n" --connect-timeout 5 http://finance-caddy:80/ 2>&1 || echo "Falhou"

echo ""
echo "=== 5. Teste externo ($HOSTNAME) ==="
curl -sS -o /dev/null -w "HTTP %{http_code}\n" --connect-timeout 10 "https://${HOSTNAME}/" 2>&1 || echo "curl falhou"

echo ""
echo "=== 6. Últimas linhas do cloudflared ==="
docker logs cloudflared 2>&1 | tail -15
