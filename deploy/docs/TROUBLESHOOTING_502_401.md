# Troubleshooting 502 e 401 (API + Keycloak)

## Resumo dos cenários (causas mais comuns)

| Cenário | 502 | 401 |
|---------|-----|-----|
| API em **bridge** e Caddy **sem** host-backend | ✅ | depende do JWKS |
| API em **bridge** e Caddy **com** host-backend | ❌ (Caddy força `finance-api` pro host) | — |
| API em **host network** e Caddy **com** host-backend | ✅ (se firewall permitir) | ✅ (com JWKS interno) |
| API em **host network** e Caddy **sem** host-backend | ❌ (Caddy tenta resolver `finance-api` na rede Docker) | — |

## 1) 502 (Bad Gateway) — Caddy não alcança o backend

### 1.1 Causa A: Caddy com override errado (host-backend ligado quando API está em bridge)

Sintoma: API está rodando em `docker-compose.apps.vm.yml` (bridge), mas o Caddy foi criado com `docker-compose.caddy.host-backend.yml`.
Nesse caso, o Caddy resolve `finance-api` para o **host** (host-gateway/APPS_HOST_IP) e **não** para o container `finance-api` da rede `finance_stack`, gerando 502.

Corrigir:

```bash
cd /srv/finance/finance-api
docker rm -f finance-caddy
docker compose -p finance_api -f deploy/compose/docker-compose.caddy.yml up -d --force-recreate
```

Verificar se o Caddy está com `extra_hosts`:

```bash
docker inspect finance-caddy --format '{{json .HostConfig.ExtraHosts}}'
```

- Para **bridge**, o ideal é `null`/`[]`.
- Para **host network**, deve conter `finance-api:host-gateway` (ou `finance-api:${APPS_HOST_IP}`).

### 1.2 Causa B: firewall bloqueando container → host:8080 (host network)

Sintoma típico no log do Caddy: `dial tcp <host>:8080: i/o timeout`.
O host está com policy `DROP` e o UFW precisa liberar as subnets Docker.

## 2) Solução recomendada para 502 + 401: firewall + host network

O 502 ocorre porque o Caddy (container) não consegue conectar ao host na porta 8080. Liberar o acesso da rede Docker ao host resolve.

### Passo 1: Liberar firewall para a rede Docker (container → host:8080)

Na VM (192.168.1.29):

```bash
sudo ufw allow from 172.17.0.0/16 to any port 8080 comment "Docker bridge -> API"
sudo ufw allow from 172.18.0.0/16 to any port 8080 comment "finance_stack -> API"
sudo ufw reload
sudo ufw status
```

Teste rápido (container → host):

```bash
docker run --rm --network finance_stack --add-host=finance-api:host-gateway \
  curlimages/curl:latest -s -o /dev/null -w "%{http_code}\n" --connect-timeout 5 \
  http://finance-api:8080/health
```

Esperado: `200`.

Se **não** usar UFW, verifique iptables:

```bash
sudo iptables -L INPUT -n -v | head -30
```

### Passo 2: Host network + Caddy host-backend + Keycloak interno

```bash
cd /srv/finance/finance-api

# apps.env: Keycloak interno + só um ValidIssuer
grep -E "Authentication__|ValidIssuers" deploy/env/apps.env
# Deve ter:
# Authentication__MetadataAddress=http://192.168.1.32:8081/realms/finance/.well-known/openid-configuration
# Authentication__JwksUriOverride=http://192.168.1.32:8081/realms/finance/protocol/openid-connect/certs
# Authentication__TokenValidationParameters__ValidIssuers__0=https://keycloak.contaclara.app/realms/finance

# Remover ValidIssuers duplicados (ex.: http://keycloak.contaclara.app:8081...)
# Manter apenas: https://keycloak.contaclara.app/realms/finance

# Subir API em host network
./deploy/scripts/vm-pull-and-restart-host-network.sh

# Caddy com extra_hosts (APPS_HOST_IP=172.18.0.1 ou gateway da finance_stack)
GATEWAY=$(docker network inspect finance_stack -f '{{range .IPAM.Config}}{{.Gateway}}{{end}}')
echo "APPS_HOST_IP=$GATEWAY" >> deploy/env/apps.env
docker rm -f finance-caddy
docker compose -p finance_api --env-file deploy/env/apps.env \
  -f deploy/compose/docker-compose.caddy.yml \
  -f deploy/compose/docker-compose.caddy.host-backend.yml up -d

# Testar
curl -s -w "\nHTTP: %{http_code}\n" -H "Host: api.contaclara.app" http://127.0.0.1/health
curl -s -w "\nHTTP: %{http_code}\n" -X POST -H "Host: api.contaclara.app" \
  -H "Authorization: Bearer SEU_TOKEN" -H "Content-Type: application/json" \
  "http://127.0.0.1/api/v1/me/bootstrap" -d '{}'
```

### Passo 3 (alternativa): Bridge + sem JwksUriOverride

Se host network continuar com 502 mesmo após o firewall:

```bash
cd /srv/finance/finance-api

# Remover JwksUriOverride — usa jwks_uri do discovery (fluxo padrão)
sed -i '/Authentication__JwksUriOverride/d' deploy/env/apps.env

# Metadata interno
sed -i 's|Authentication__MetadataAddress=.*|Authentication__MetadataAddress=http://192.168.1.32:8081/realms/finance/.well-known/openid-configuration|' deploy/env/apps.env

# Só um ValidIssuer
sed -i '/ValidIssuers__1/d' deploy/env/apps.env

# Recriar API (bridge)
docker compose -p finance_api --env-file deploy/env/apps.env \
  -f deploy/compose/docker-compose.apps.vm.yml up -d --force-recreate

# Caddy sem host-backend
docker compose -p finance_api -f deploy/compose/docker-compose.caddy.yml up -d
```

## Checklist rápido

- [ ] Firewall libera 172.17.0.0/16 e 172.18.0.0/16 → host:8080
- [ ] Container alcança 192.168.1.32: `docker run --rm --network finance_stack curlimages/curl:latest -s -o /dev/null -w "%{http_code}" http://192.168.1.32:8081/realms/finance/.well-known/openid-configuration` → 200
- [ ] Token válido: `exp` em [jwt.io](https://jwt.io) ainda no futuro
- [ ] ValidIssuers contém `https://keycloak.contaclara.app/realms/finance` (igual ao `iss` do token)

## 3) 401 “The signature key was not found” — causa raiz (quando Keycloak está OK)

Se:
- o token tem `iss=https://keycloak.contaclara.app/realms/finance`
- o JWKS interno responde `200`
- e mesmo assim a API responde `401` com `error_description="The signature key was not found"`

Então a causa pode ser **código** no retriever custom (`InternalJwksConfigurationRetriever`):
ele setava `JsonWebKeySet`, mas não preenchia `OpenIdConnectConfiguration.SigningKeys`, que é o que o JwtBearer usa para resolver o `kid`.

Fix: popular `SigningKeys` a partir de `jwks.GetSigningKeys()` (ver commit/código em `src/Common/Finance.Common.Infrastructure/Authentication/InternalJwksConfigurationRetriever.cs`).

### Observação importante (deploy)

Alterar `deploy/env/apps.env` e rodar apenas `docker restart finance-api` **não** aplica novas variáveis de ambiente.
Para aplicar mudanças no env, use `docker compose ... up -d --force-recreate` (ou recrie o container).
