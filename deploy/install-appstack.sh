#!/bin/bash
# Execute no servidor (ex.: /srv/appstack) para criar o docker-compose.yml
# Antes de rodar: crie a pasta .files e copie finance-realm-export.json para .files/
#   mkdir -p .files && scp .files/finance-realm-export.json usuario@servidor:/srv/appstack/.files/

cd /srv/appstack || exit 1

cat > docker-compose.yml << 'EOF'
version: "3.8"

networks:
  appstack-net:
    name: appstack-net
    driver: bridge

services:
  traefik:
    image: traefik:v3.6.9
    command:
      - "--providers.docker=true"
      - "--providers.docker.exposedbydefault=false"
      - "--entrypoints.web.address=:80"
      - "--api.dashboard=true"
      - "--api.insecure=true"
    ports:
      - "80:80"
      - "8081:8080"
    volumes:
      - /var/run/docker.sock:/var/run/docker.sock:ro
    networks:
      - appstack-net

  finance-db:
    image: postgres:16
    environment:
      POSTGRES_DB: finance
      POSTGRES_USER: ${POSTGRES_USER}
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD}
    volumes:
      - pgdata:/var/lib/postgresql/data
    ports:
      - "5432:5432"
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U $$POSTGRES_USER -d $$POSTGRES_DB"]
      interval: 10s
      timeout: 5s
      retries: 30
    networks:
      - appstack-net

  pgadmin:
    image: dpage/pgadmin4:9.12.0
    depends_on:
      finance-db:
        condition: service_healthy
    environment:
      PGADMIN_DEFAULT_EMAIL: ${PGADMIN_DEFAULT_EMAIL:-admin@local}
      PGADMIN_DEFAULT_PASSWORD: ${PGADMIN_DEFAULT_PASSWORD:-admin}
    ports:
      - "5050:80"
    volumes:
      - pgadmin-data:/var/lib/pgadmin
    networks:
      - appstack-net

  seq:
    image: datalust/seq:2025.2
    environment:
      ACCEPT_EULA: "Y"
    ports:
      - "5341:80"
    volumes:
      - seq-data:/data
    networks:
      - appstack-net

  cache:
    image: redis:7.4.7
    command: ["redis-server", "--appendonly", "yes"]
    volumes:
      - redis-data:/data
    ports:
      - "6379:6379"
    healthcheck:
      test: ["CMD", "redis-cli", "ping"]
      interval: 10s
      timeout: 3s
      retries: 30
    networks:
      - appstack-net

  rabbitmq:
    image: rabbitmq:4.2.4-management
    ports:
      - "5672:5672"
      - "15672:15672"
    volumes:
      - rabbitmq-data:/var/lib/rabbitmq
    networks:
      - appstack-net

  keycloak:
    image: quay.io/keycloak/keycloak:26.5.1
    command: start-dev --import-realm
    environment:
      KC_HEALTH_ENABLED: "true"
      KEYCLOAK_ADMIN: ${KEYCLOAK_ADMIN:-admin}
      KEYCLOAK_ADMIN_PASSWORD: ${KEYCLOAK_ADMIN_PASSWORD:-admin}
      KC_HOSTNAME: ${KEYCLOAK_PUBLIC_HOST:-appstack.tail572d0b.ts.net}
      KC_HOSTNAME_PORT: "18080"
    volumes:
      - keycloak-data:/opt/keycloak/data
      - ./.files:/opt/keycloak/data/import
    ports:
      - "18080:8080"
    # Sem healthcheck - imagem Keycloak não tem curl/wget; start-dev+import leva ~1-2 min
    networks:
      - appstack-net

  finance-api:
    image: ghcr.io/ezequielcsilva/finance-api:dev
    depends_on:
      finance-db:
        condition: service_healthy
      keycloak:
        condition: service_started
    restart: on-failure
    environment:
      ASPNETCORE_ENVIRONMENT: Production
      ASPNETCORE_HTTP_PORTS: 8080
      ConnectionStrings__Database: "Host=finance-db;Port=5432;Database=finance;Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD};Include Error Detail=true"
      Keycloak__BaseUrl: "http://keycloak:8080"
      Keycloak__AdminUsername: ${KEYCLOAK_ADMIN:-admin}
      Keycloak__AdminPassword: ${KEYCLOAK_ADMIN_PASSWORD:-admin}
      Keycloak__Realm: finance
      Keycloak__ClientId: finance-web
      Keycloak__AdminClientId: finance-api
      Keycloak__AdminClientSecret: ${KEYCLOAK_ADMIN_CLIENT_SECRET:-finance-api-secret}
      Authentication__Audience: "finance-api"
      Authentication__MetadataAddress: "http://keycloak:8080/realms/finance/.well-known/openid-configuration"
      Authentication__TokenValidationParameters__ValidIssuers__0: "http://appstack.tail572d0b.ts.net:8080/realms/finance"
      Authentication__TokenValidationParameters__ValidIssuers__1: "http://appstack.tail572d0b.ts.net:18080/realms/finance"
      Authentication__TokenValidationParameters__ValidIssuers__2: "http://keycloak:8080/realms/finance"
      RateLimiting__AnonymousPerMinute: "150"
      RateLimiting__TenantFreePerMinute: "150"
    networks:
      - appstack-net
    labels:
      - "traefik.enable=true"
      - "traefik.http.routers.finance-api.rule=PathPrefix(`/api`)"
      - "traefik.http.services.finance-api.loadbalancer.server.port=8080"

volumes:
  pgdata:
  pgadmin-data:
  seq-data:
  redis-data:
  rabbitmq-data:
  keycloak-data:
EOF

echo "docker-compose.yml criado."
echo ""
echo "Antes de subir:"
echo "  1. Crie o .env: echo 'POSTGRES_USER=postgres' >> .env && echo 'POSTGRES_PASSWORD=seu_password' >> .env"
echo "  2. Copie o realm: scp .files/finance-realm-export.json usuario@servidor:/srv/appstack/.files/"
echo ""
echo "Se der 'Realm not found', o Keycloak iniciou sem o arquivo. Faça:"
echo "  docker compose down && docker volume rm appstack_keycloak-data 2>/dev/null; docker compose up -d"
