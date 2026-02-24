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

COPY ["src/Modules/Tenants/Finance.Modules.Tenants.Application/Finance.Modules.Tenants.Application.csproj", "src/Modules/Tenants/Finance.Modules.Tenants.Application/"]
COPY ["src/Modules/Tenants/Finance.Modules.Tenants.Domain/Finance.Modules.Tenants.Domain.csproj", "src/Modules/Tenants/Finance.Modules.Tenants.Domain/"]
COPY ["src/Modules/Tenants/Finance.Modules.Tenants.Infrastructure/Finance.Modules.Tenants.Infrastructure.csproj", "src/Modules/Tenants/Finance.Modules.Tenants.Infrastructure/"]
COPY ["src/Modules/Tenants/Finance.Modules.Tenants.Presentation/Finance.Modules.Tenants.Presentation.csproj", "src/Modules/Tenants/Finance.Modules.Tenants.Presentation/"]
COPY ["src/Modules/Tenants/Finance.Modules.Tenants.IntegrationEvents/Finance.Modules.Tenants.IntegrationEvents.csproj", "src/Modules/Tenants/Finance.Modules.Tenants.IntegrationEvents/"]

COPY ["src/Modules/Ledgers/Finance.Modules.Ledgers.Application/Finance.Modules.Ledgers.Application.csproj", "src/Modules/Ledgers/Finance.Modules.Ledgers.Application/"]
COPY ["src/Modules/Ledgers/Finance.Modules.Ledgers.Domain/Finance.Modules.Ledgers.Domain.csproj", "src/Modules/Ledgers/Finance.Modules.Ledgers.Domain/"]
COPY ["src/Modules/Ledgers/Finance.Modules.Ledgers.Infrastructure/Finance.Modules.Ledgers.Infrastructure.csproj", "src/Modules/Ledgers/Finance.Modules.Ledgers.Infrastructure/"]
COPY ["src/Modules/Ledgers/Finance.Modules.Ledgers.Presentation/Finance.Modules.Ledgers.Presentation.csproj", "src/Modules/Ledgers/Finance.Modules.Ledgers.Presentation/"]
COPY ["src/Modules/Ledgers/Finance.Modules.Ledgers.IntegrationEvents/Finance.Modules.Ledgers.IntegrationEvents.csproj", "src/Modules/Ledgers/Finance.Modules.Ledgers.IntegrationEvents/"]

COPY ["src/Modules/Analytics/Finance.Modules.Analytics.Application/Finance.Modules.Analytics.Application.csproj", "src/Modules/Analytics/Finance.Modules.Analytics.Application/"]
COPY ["src/Modules/Analytics/Finance.Modules.Analytics.Domain/Finance.Modules.Analytics.Domain.csproj", "src/Modules/Analytics/Finance.Modules.Analytics.Domain/"]
COPY ["src/Modules/Analytics/Finance.Modules.Analytics.Infrastructure/Finance.Modules.Analytics.Infrastructure.csproj", "src/Modules/Analytics/Finance.Modules.Analytics.Infrastructure/"]
COPY ["src/Modules/Analytics/Finance.Modules.Analytics.Presentation/Finance.Modules.Analytics.Presentation.csproj", "src/Modules/Analytics/Finance.Modules.Analytics.Presentation/"]

COPY ["src/Modules/Products/Finance.Modules.Products.Application/Finance.Modules.Products.Application.csproj", "src/Modules/Products/Finance.Modules.Products.Application/"]
COPY ["src/Modules/Products/Finance.Modules.Products.Domain/Finance.Modules.Products.Domain.csproj", "src/Modules/Products/Finance.Modules.Products.Domain/"]
COPY ["src/Modules/Products/Finance.Modules.Products.Infrastructure/Finance.Modules.Products.Infrastructure.csproj", "src/Modules/Products/Finance.Modules.Products.Infrastructure/"]
COPY ["src/Modules/Products/Finance.Modules.Products.Presentation/Finance.Modules.Products.Presentation.csproj", "src/Modules/Products/Finance.Modules.Products.Presentation/"]

COPY ["src/Modules/Receivables/Finance.Modules.Receivables.Application/Finance.Modules.Receivables.Application.csproj", "src/Modules/Receivables/Finance.Modules.Receivables.Application/"]
COPY ["src/Modules/Receivables/Finance.Modules.Receivables.Domain/Finance.Modules.Receivables.Domain.csproj", "src/Modules/Receivables/Finance.Modules.Receivables.Domain/"]
COPY ["src/Modules/Receivables/Finance.Modules.Receivables.Infrastructure/Finance.Modules.Receivables.Infrastructure.csproj", "src/Modules/Receivables/Finance.Modules.Receivables.Infrastructure/"]
COPY ["src/Modules/Receivables/Finance.Modules.Receivables.Presentation/Finance.Modules.Receivables.Presentation.csproj", "src/Modules/Receivables/Finance.Modules.Receivables.Presentation/"]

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