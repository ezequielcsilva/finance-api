#!/usr/bin/env bash
set -euo pipefail

INFRA_HOST="${INFRA_HOST:-finance-infra-vm}"

export ASPNETCORE_URLS="${ASPNETCORE_URLS:-http://localhost:8080}"
export ConnectionStrings__Default="${ConnectionStrings__Default:-Host=${INFRA_HOST};Port=5432;Database=finance;Username=finance;Password=change_me}"
export Redis__Configuration="${Redis__Configuration:-${INFRA_HOST}:6379}"
export RabbitMQ__Host="${RabbitMQ__Host:-${INFRA_HOST}}"
export RabbitMQ__Port="${RabbitMQ__Port:-5672}"
export RabbitMQ__Username="${RabbitMQ__Username:-finance}"
export RabbitMQ__Password="${RabbitMQ__Password:-change_me}"
export Authentication__Authority="${Authentication__Authority:-http://${INFRA_HOST}:8081/realms/finance}"
export Authentication__RequireHttpsMetadata="${Authentication__RequireHttpsMetadata:-false}"

dotnet run --project src/API/Finance.Api/Finance.Api.csproj
