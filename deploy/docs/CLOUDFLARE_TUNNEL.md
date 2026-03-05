# Cloudflare Tunnel — Finance App

Guia para expor o app via **Cloudflare Tunnel** (cloudflared) sem abrir portas no roteador.

**Fluxo:** `Internet → Cloudflare → cloudflared (Docker) → finance-caddy → app`

---

## 0. Caddy com Caddyfile correto (se não existir)

Se o `finance-caddy` foi criado fora deste repo e não tem Caddyfile com `trusted_proxies`, use o setup incluído:

```bash
# Parar o Caddy antigo (se existir)
docker stop finance-caddy 2>/dev/null || true

# Subir Caddy com Caddyfile correto
./deploy/scripts/vm-up-caddy.sh
```

Arquivos: `deploy/caddy/Caddyfile`, `deploy/compose/docker-compose.caddy.yml`. O Caddyfile roteia `/api` → finance-api e o restante → finance-web. Ajuste se sua topologia for diferente.

---

## 1. Docker Compose (cloudflared)

O arquivo `deploy/compose/docker-compose.cloudflared.yml` define o serviço cloudflared.

### Variável de ambiente

Adicione ao `deploy/env/apps.env` ou exporte antes de subir:

```bash
CLOUDFLARE_TUNNEL_TOKEN=<seu-token-aqui>
```

**Importante:** O token é gerado no painel Cloudflare ao criar o Tunnel (veja seção 2).

### Network

Por padrão usa `reverse_proxy`. Se o Caddy estiver na rede `finance_stack`, altere no compose:

```yaml
networks:
  reverse_proxy:
    external: true
    name: finance_stack  # ou o nome da rede onde está o finance-caddy
```

### Subir o container

```bash
cd deploy
export CLOUDFLARE_TUNNEL_TOKEN=<seu-token>
docker compose -f compose/docker-compose.cloudflared.yml up -d
```

Ou com env file:

```bash
# Em apps.env ou cloudflared.env
CLOUDFLARE_TUNNEL_TOKEN=eyJhIjoi...

docker compose --env-file env/apps.env -f compose/docker-compose.cloudflared.yml up -d
```

---

## 2. Configuração do Tunnel no Cloudflare

### Passo a passo

1. **Acesse:** [Cloudflare Zero Trust](https://one.dash.cloudflare.com/) ou [Cloudflare Dashboard](https://dash.cloudflare.com/) → **Zero Trust** (ou **Networks** → **Tunnels**).

2. **Crie o Tunnel:**
   - Zero Trust → **Networks** → **Tunnels** → **Create a tunnel**
   - Ou: Dashboard → seu domínio `contaclara.app` → **Networks** → **Tunnels**
   - Escolha **Cloudflared** → nome sugerido: `finance-tunnel`

3. **Instalação do connector (token):**
   - Cloudflare mostra um comando com token: `cloudflared tunnel run --token eyJhIjoi...`
   - Copie apenas o valor de `--token` (ex.: `eyJhIjoi...`) e use em `CLOUDFLARE_TUNNEL_TOKEN`
   - Ou use o Docker conforme o compose acima

4. **Public Hostname** — adicione dois hostnames (ambos apontando para o mesmo Caddy):

   **Hostname 1 — Frontend (contaclara.app):**
   - **Subdomain:** `@` (ou deixe vazio para root)
   - **Domain:** `contaclara.app`
   - **Service type:** `HTTP`
   - **URL:** `http://finance-caddy:80`

   **Hostname 2 — API (api.contaclara.app):**
   - **Subdomain:** `api`
   - **Domain:** `contaclara.app`
   - **Service type:** `HTTP`
   - **URL:** `http://finance-caddy:80`

   O Caddy roteia pelo header `Host` recebido: contaclara.app → frontend, api.contaclara.app → API.

5. **DNS (se necessário):**
   - Cloudflare costuma criar os registros CNAME automaticamente
   - Verifique em **DNS** do domínio: `contaclara.app` e `api.contaclara.app` → CNAME → `{tunnel-id}.cfargotunnel.com`

### Resumo da configuração Public Hostname

| Hostname | Subdomain | Domain | Service | URL |
|----------|-----------|--------|---------|-----|
| contaclara.app (frontend) | `@` | contaclara.app | HTTP | http://finance-caddy:80 |
| api.contaclara.app | api | contaclara.app | HTTP | http://finance-caddy:80 |

---

## 3. Caddy atrás do Cloudflare

O TLS termina na Cloudflare. O Caddy recebe HTTP da cloudflared e deve confiar nos headers `X-Forwarded-*`.

**Problema comum (308 redirect / não acessa):** Se o Caddy retorna HTTP 308, ele está redirecionando HTTP→HTTPS. Como o tunnel envia HTTP, isso causa falha. A solução é **`trusted_proxies`** no bloco global do Caddyfile:

### Exemplo de Caddyfile

```caddyfile
# Confiar em proxies (Docker, cloudflared) para X-Forwarded-Proto — evita 308
{
    trusted_proxies private_ranges
}

# finance.dev.contaclara.app — atrás do Cloudflare Tunnel
finance.dev.contaclara.app {
    # Confiar nos headers do proxy (Cloudflare → cloudflared)
    reverse_proxy finance-api:8080 {
        header_up Host {host}
        header_up X-Real-IP {remote_host}
        header_up X-Forwarded-For {remote_host}
        header_up X-Forwarded-Proto https
    }
}
```

### Evitar loop de redirect HTTP → HTTPS

Se o Caddy tentar forçar HTTPS quando recebe HTTP (porta 80), pode gerar redirect loop. Opções:

1. **Não usar `redirect` para HTTPS** quando o tráfego vem do Cloudflare (já é HTTPS na borda).
2. **Usar variável de ambiente** para desabilitar auto-HTTPS em ambiente “interno”:

   ```caddyfile
   {
       # Desabilita auto HTTPS se tráfego só vem via Tunnel (HTTP)
       auto_https off
   }
   ```

   ⚠️ Use isso só se o Caddy **não** receber tráfego direto na porta 443.

3. **Abordagem recomendada:** manter Caddy em HTTP e deixar o Cloudflare fazer HTTPS. O Caddy não precisa `auto_https`:

   ```caddyfile
   :80 {
        reverse_proxy finance-api:8080 {
            header_up Host {host}
            header_up X-Real-IP {remote_host}
            header_up X-Forwarded-For {remote_host}
            header_up X-Forwarded-Proto https
        }
    }
   ```

   Ou, usando o hostname:

   ```caddyfile
   finance.contaclara.app {
        # Sem redirect para https — Cloudflare já faz isso
        reverse_proxy finance-api:8080 {
            header_up Host {host}
            header_up X-Real-IP {remote_host}
            header_up X-Forwarded-For {remote_host}
            header_up X-Forwarded-Proto https
        }
    }
   ```

### PathBase /api

Se a API usa `PathBase=api`, o Caddy pode fazer rewrite ou o Cloudflare pode encaminhar `/api` direto. Exemplo com rewrite:

```caddyfile
finance.contaclara.app {
    handle_path /api* {
        reverse_proxy finance-api:8080 {
            header_up Host {host}
            header_up X-Real-IP {remote_host}
            header_up X-Forwarded-For {remote_host}
            header_up X-Forwarded-Proto https
        }
    }
    handle {
        reverse_proxy <frontend-or-outro-serviço>
    }
}
```

Ou, se o frontend e a API usam o mesmo host, o Caddy pode rotear `/api` para a API e o resto para o SPA.

---

## 4. Checklist de verificação

### 4.1. Cloudflared rodando

```bash
docker logs cloudflared
```

**Sinais de sucesso:**
- `INF Connection ... registered connIndex=0`
- `INF Registered tunnel connection`
- Sem erros recorrentes de conexão

**Sinais de erro:**
- `ERR Unable to connect to the edge` — problema de rede ou token inválido
- `ERR ... authentication failed` — token expirado ou incorreto
- `ERR ... connection refused` — cloudflared não consegue alcançar `finance-caddy:80` (rede diferente ou Caddy offline)

### 4.2. Rede Docker

Confirme que cloudflared e finance-caddy estão na mesma rede:

```bash
docker network inspect reverse_proxy
# ou: docker network inspect finance_stack
```

Devem aparecer `cloudflared` e `finance-caddy` (ou o nome real do container Caddy) na lista de containers.

### 4.3. Resolução do hostname

Dentro do container cloudflared:

```bash
docker exec cloudflared nslookup finance-caddy
```

Deve resolver para o IP do container Caddy na rede interna.

### 4.4. Teste de conectividade

```bash
# De dentro do container cloudflared (ou qualquer container na mesma rede)
docker run --rm -it --network reverse_proxy curlimages/curl curl -s -o /dev/null -w "%{http_code}" http://finance-caddy:80/
```

Se retornar `200`, `301`, `302` ou `404`, o Caddy está respondendo.

### 4.5. Acesso externo

```bash
curl -I https://contaclara.app/
curl -I https://api.contaclara.app/health
```

**Loop de redirect (301/302 infinito):**
- Caddy está forçando HTTPS e recebendo HTTP do Tunnel → ativar `X-Forwarded-Proto: https` e não usar redirect interno para HTTPS
- Ou desabilitar `auto_https` no Caddy conforme seção 3

**502 Bad Gateway:**
- Cloudflare não consegue alcançar o connector (cloudflared offline ou token inválido)
- Ou cloudflared não alcança `finance-caddy` (hostname errado ou rede diferente)

### 4.6. DNS

```bash
dig contaclara.app
dig api.contaclara.app
```

Deve apontar para IPs da Cloudflare (proxied) ou para o CNAME do tunnel.

**finance.dev.contaclara.app em /etc/hosts ou DNS local:** Se o domínio resolver para 192.168.1.29 no cliente, o navegador vai direto na VM e não passa pelo Cloudflare. Resultado: HTTPS falha (certificado interno). Use `http://192.168.1.29` para acesso local. Para testar o tunnel (4G, outro PC), o cliente precisa resolver o domínio para Cloudflare, não para o IP local.

### 4.7. "Server unexpectedly dropped the connection" (Safari)

**Causa comum:** O Mac tem `finance.dev.contaclara.app` em `/etc/hosts` ou no DNS local apontando para `192.168.1.29`. Ao acessar `https://finance.dev.contaclara.app`, o navegador vai direto na VM na porta 443. O Caddy usa `tls internal` (certificado autoassinado) e o Safari encerra a conexão.

**Solução 1 (recomendada):** Remover o override de DNS local. Assim `https://finance.dev.contaclara.app` resolve para Cloudflare e o fluxo passa a ser: navegador → Cloudflare (cert OK) → tunnel → Caddy:80.

```bash
# No Mac, editar /etc/hosts
sudo nano /etc/hosts
# Remover ou comentar a linha: 192.168.1.29 finance.dev.contaclara.app
```

**Solução 2:** Acessar localmente por `http://192.168.1.29` (evita HTTPS e certificado).

### 4.8. App "não abre" (página em branco, loading infinito)

1. **CORS:** A API precisa permitir a origem. Em `deploy/env/apps.env`:
   ```
   Cors__AllowedOrigins__1=http://192.168.1.29
   Cors__AllowedOrigins__0=https://contaclara.app
   ```
   Reiniciar: `docker restart finance-api`

2. **Keycloak (client finance-web):** Adicione no Keycloak Admin as origens válidas:
   - **Clients** → **finance-web** → **Valid Redirect URIs:** `https://contaclara.app/*`, `http://192.168.1.29/*`
   - **Web Origins:** `https://contaclara.app`, `http://192.168.1.29`
   Salvar.

3. **Console do navegador:** Abra DevTools (F12) → aba **Console**. Erros em vermelho indicam CORS, auth ou rede.

### 4.9. Scalar/OpenAPI mostra {{base_url}}/api/api/v1/... (duplicação de /api)

**Causa:** Proxy, PathBase ou configuração na VM fazem o runtime inferir a URL do servidor incorretamente.

**Solução rápida:** Forçar a URL do servidor OpenAPI via env em `deploy/env/apps.env`:

```bash
OpenApi__ServerUrl=https://api.contaclara.app
```

Reiniciar: `docker restart finance-api`. O Scalar passará a usar `https://api.contaclara.app` como base e as URLs ficarão corretas (`/api/v1/auth/login`, etc.).

**Verificar na VM:** Rode `./deploy/scripts/vm-tunnel-diagnose.sh` — as seções 11 e 12 mostram PathBase, OpenApi__ServerUrl e o conteúdo do OpenAPI doc.

### 4.10. libgssapi_krb5.so.2: cannot open shared object file

**Causa:** Npgsql 10+ tenta usar GSSAPI por padrão; imagens .NET 10+ não incluem libs Kerberos.

**Solução:** Adicione `GssEncryptionMode=Disable` à connection string em `apps.env`:

```
ConnectionStrings__Database=Host=...;Port=5432;Database=finance;Username=...;Password=...;GssEncryptionMode=Disable
```

### 4.11. IDX10500: No security keys were provided to validate the signature

**Causa:** O container da API não consegue alcançar `keycloak.contaclara.app` para buscar as chaves públicas (JWKS) — o JWT handler falha ao validar o token.

**Solução (Keycloak na infra-vm em 192.168.1.32:8081):**

Use **JwksUriOverride** em `apps.env` para buscar o JWKS diretamente na URL interna (dispensa extra_hosts):

```
Authentication__MetadataAddress=http://192.168.1.32:8081/realms/finance/.well-known/openid-configuration
Authentication__JwksUriOverride=http://192.168.1.32:8081/realms/finance/protocol/openid-connect/certs
Authentication__RequireHttpsMetadata=false
Authentication__TokenValidationParameters__ValidIssuers__0=https://keycloak.contaclara.app/realms/finance
```

Reiniciar: `docker restart finance-api`

---

## 5. Script de deploy opcional

Para subir cloudflared junto com os apps na VM:

```bash
# deploy/scripts/vm-up-cloudflared.sh
#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
COMPOSE="${ROOT_DIR}/deploy/compose/docker-compose.cloudflared.yml"
ENV_FILE="${ROOT_DIR}/deploy/env/apps.env"

# Garantir que a rede existe
docker network create reverse_proxy 2>/dev/null || true

docker compose --env-file "${ENV_FILE}" -f "${COMPOSE}" up -d
```

Lembre-se de definir `CLOUDFLARE_TUNNEL_TOKEN` no `apps.env` (não versionar o token real no Git).
