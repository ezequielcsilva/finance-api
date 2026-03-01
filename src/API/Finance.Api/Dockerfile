# syntax=docker/dockerfile:1

# Ajustado para repo com /src na raiz
# Contexto recomendado do build: raiz do repo (.)
# Dockerfile recomendado em: src/API/Finance.Api/Dockerfile

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copia props da raiz (TargetFramework, packages centralizados)
COPY ["Directory.Build.props", "Directory.Packages.props", "./"]

# Copia somente csproj para aproveitar cache do restore
COPY ["src/API/Finance.Api/Finance.Api.csproj", "src/API/Finance.Api/"]

COPY ["src/Common/Finance.Common.Application/Finance.Common.Application.csproj", "src/Common/Finance.Common.Application/"]
COPY ["src/Common/Finance.Common.Domain/Finance.Common.Domain.csproj", "src/Common/Finance.Common.Domain/"]
COPY ["src/Common/Finance.Common.Infrastructure/Finance.Common.Infrastructure.csproj", "src/Common/Finance.Common.Infrastructure/"]
COPY ["src/Common/Finance.Common.Presentation/Finance.Common.Presentation.csproj", "src/Common/Finance.Common.Presentation/"]
COPY ["src/Common/Finance.Common.Resources/Finance.Common.Resources.csproj", "src/Common/Finance.Common.Resources/"]

COPY ["src/Modules/Tenancy/Finance.Modules.Tenancy.Application/Finance.Modules.Tenancy.Application.csproj", "src/Modules/Tenancy/Finance.Modules.Tenancy.Application/"]
COPY ["src/Modules/Tenancy/Finance.Modules.Tenancy.Domain/Finance.Modules.Tenancy.Domain.csproj", "src/Modules/Tenancy/Finance.Modules.Tenancy.Domain/"]
COPY ["src/Modules/Tenancy/Finance.Modules.Tenancy.Infrastructure/Finance.Modules.Tenancy.Infrastructure.csproj", "src/Modules/Tenancy/Finance.Modules.Tenancy.Infrastructure/"]
COPY ["src/Modules/Tenancy/Finance.Modules.Tenancy.Presentation/Finance.Modules.Tenancy.Presentation.csproj", "src/Modules/Tenancy/Finance.Modules.Tenancy.Presentation/"]
COPY ["src/Modules/Tenancy/Finance.Modules.Tenancy.IntegrationEvents/Finance.Modules.Tenancy.IntegrationEvents.csproj", "src/Modules/Tenancy/Finance.Modules.Tenancy.IntegrationEvents/"]

COPY ["src/Modules/Ledgers/Finance.Modules.Ledgers.Application/Finance.Modules.Ledgers.Application.csproj", "src/Modules/Ledgers/Finance.Modules.Ledgers.Application/"]
COPY ["src/Modules/Ledgers/Finance.Modules.Ledgers.Domain/Finance.Modules.Ledgers.Domain.csproj", "src/Modules/Ledgers/Finance.Modules.Ledgers.Domain/"]
COPY ["src/Modules/Ledgers/Finance.Modules.Ledgers.Infrastructure/Finance.Modules.Ledgers.Infrastructure.csproj", "src/Modules/Ledgers/Finance.Modules.Ledgers.Infrastructure/"]
COPY ["src/Modules/Ledgers/Finance.Modules.Ledgers.Presentation/Finance.Modules.Ledgers.Presentation.csproj", "src/Modules/Ledgers/Finance.Modules.Ledgers.Presentation/"]
COPY ["src/Modules/Ledgers/Finance.Modules.Ledgers.IntegrationEvents/Finance.Modules.Ledgers.IntegrationEvents.csproj", "src/Modules/Ledgers/Finance.Modules.Ledgers.IntegrationEvents/"]

COPY ["src/Modules/Reporting/Finance.Modules.Reporting.Application/Finance.Modules.Reporting.Application.csproj", "src/Modules/Reporting/Finance.Modules.Reporting.Application/"]
COPY ["src/Modules/Reporting/Finance.Modules.Reporting.Domain/Finance.Modules.Reporting.Domain.csproj", "src/Modules/Reporting/Finance.Modules.Reporting.Domain/"]
COPY ["src/Modules/Reporting/Finance.Modules.Reporting.Infrastructure/Finance.Modules.Reporting.Infrastructure.csproj", "src/Modules/Reporting/Finance.Modules.Reporting.Infrastructure/"]
COPY ["src/Modules/Reporting/Finance.Modules.Reporting.Presentation/Finance.Modules.Reporting.Presentation.csproj", "src/Modules/Reporting/Finance.Modules.Reporting.Presentation/"]

RUN dotnet restore "./src/API/Finance.Api/Finance.Api.csproj"

# Agora copia o restante do repo
COPY . .

WORKDIR "/src/src/API/Finance.Api"
RUN dotnet build "./Finance.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Finance.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Finance.Api.dll"]