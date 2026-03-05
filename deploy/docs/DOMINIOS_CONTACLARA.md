# Domínios contaclara.app — Frontend e API

Frontend e API expostos em subdomínios distintos:

| URL | Serviço |
|-----|---------|
| **https://contaclara.app** | Frontend (finance-web) |
| **https://api.contaclara.app** | API (finance-api) |

---

## 1. Cloudflare Tunnel (recomendado)

No painel Cloudflare → Zero Trust → Tunnels, configure **dois Public Hostnames** apontando para `http://finance-caddy:80`:

| Subdomain | Domain | URL |
|-----------|--------|-----|
| `@` | contaclara.app | http://finance-caddy:80 |
| `api` | contaclara.app | http://finance-caddy:80 |

O Caddy roteia pelo header `Host`: contaclara.app → frontend, api.contaclara.app → API.

Ver guia completo: [CLOUDFLARE_TUNNEL.md](./CLOUDFLARE_TUNNEL.md)

---

## 2. Caddy com Cloudflare DNS Challenge (TLS direto)

Se usar o Caddy do `finance-app/deploy/reverse-proxy/` com certificados via DNS:

- `contaclara.app` → finance-web
- `api.contaclara.app` → finance-api:8080

Requer `CLOUDFLARE_API_TOKEN` no env do Caddy.

---

## 3. Variáveis de ambiente

**Frontend (finance-web):**
```
API_BASE_URL=https://api.contaclara.app
```

**API (finance-api):**
```
PathBase=                    # vazio — API na raiz de api.contaclara.app
Cors__AllowedOrigins__0=https://contaclara.app
```

**Keycloak:** Adicione em Clients → finance-web:
- Valid Redirect URIs: `https://contaclara.app/*`
- Web Origins: `https://contaclara.app`

---

## 4. Validação rápida

```bash
curl -I https://contaclara.app/
curl -I https://api.contaclara.app/health
```
