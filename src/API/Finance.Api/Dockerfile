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

COPY ["src/Modules/Cash/Finance.Modules.Cash.Application/Finance.Modules.Cash.Application.csproj", "src/Modules/Cash/Finance.Modules.Cash.Application/"]
COPY ["src/Modules/Cash/Finance.Modules.Cash.Domain/Finance.Modules.Cash.Domain.csproj", "src/Modules/Cash/Finance.Modules.Cash.Domain/"]
COPY ["src/Modules/Cash/Finance.Modules.Cash.Infrastructure/Finance.Modules.Cash.Infrastructure.csproj", "src/Modules/Cash/Finance.Modules.Cash.Infrastructure/"]
COPY ["src/Modules/Cash/Finance.Modules.Cash.Presentation/Finance.Modules.Cash.Presentation.csproj", "src/Modules/Cash/Finance.Modules.Cash.Presentation/"]
COPY ["src/Modules/Cash/Finance.Modules.Cash.IntegrationEvents/Finance.Modules.Cash.IntegrationEvents.csproj", "src/Modules/Cash/Finance.Modules.Cash.IntegrationEvents/"]

COPY ["src/Modules/CreditCards/Finance.Modules.CreditCards.Application/Finance.Modules.CreditCards.Application.csproj", "src/Modules/CreditCards/Finance.Modules.CreditCards.Application/"]
COPY ["src/Modules/CreditCards/Finance.Modules.CreditCards.Domain/Finance.Modules.CreditCards.Domain.csproj", "src/Modules/CreditCards/Finance.Modules.CreditCards.Domain/"]
COPY ["src/Modules/CreditCards/Finance.Modules.CreditCards.Infrastructure/Finance.Modules.CreditCards.Infrastructure.csproj", "src/Modules/CreditCards/Finance.Modules.CreditCards.Infrastructure/"]
COPY ["src/Modules/CreditCards/Finance.Modules.CreditCards.Presentation/Finance.Modules.CreditCards.Presentation.csproj", "src/Modules/CreditCards/Finance.Modules.CreditCards.Presentation/"]
COPY ["src/Modules/CreditCards/Finance.Modules.CreditCards.IntegrationEvents/Finance.Modules.CreditCards.IntegrationEvents.csproj", "src/Modules/CreditCards/Finance.Modules.CreditCards.IntegrationEvents/"]

COPY ["src/Modules/Taxonomy/Finance.Modules.Taxonomy.Application/Finance.Modules.Taxonomy.Application.csproj", "src/Modules/Taxonomy/Finance.Modules.Taxonomy.Application/"]
COPY ["src/Modules/Taxonomy/Finance.Modules.Taxonomy.Domain/Finance.Modules.Taxonomy.Domain.csproj", "src/Modules/Taxonomy/Finance.Modules.Taxonomy.Domain/"]
COPY ["src/Modules/Taxonomy/Finance.Modules.Taxonomy.Infrastructure/Finance.Modules.Taxonomy.Infrastructure.csproj", "src/Modules/Taxonomy/Finance.Modules.Taxonomy.Infrastructure/"]
COPY ["src/Modules/Taxonomy/Finance.Modules.Taxonomy.Presentation/Finance.Modules.Taxonomy.Presentation.csproj", "src/Modules/Taxonomy/Finance.Modules.Taxonomy.Presentation/"]

COPY ["src/Modules/Pockets/Finance.Modules.Pockets.Application/Finance.Modules.Pockets.Application.csproj", "src/Modules/Pockets/Finance.Modules.Pockets.Application/"]
COPY ["src/Modules/Pockets/Finance.Modules.Pockets.Domain/Finance.Modules.Pockets.Domain.csproj", "src/Modules/Pockets/Finance.Modules.Pockets.Domain/"]
COPY ["src/Modules/Pockets/Finance.Modules.Pockets.Infrastructure/Finance.Modules.Pockets.Infrastructure.csproj", "src/Modules/Pockets/Finance.Modules.Pockets.Infrastructure/"]
COPY ["src/Modules/Pockets/Finance.Modules.Pockets.Presentation/Finance.Modules.Pockets.Presentation.csproj", "src/Modules/Pockets/Finance.Modules.Pockets.Presentation/"]
COPY ["src/Modules/Pockets/Finance.Modules.Pockets.IntegrationEvents/Finance.Modules.Pockets.IntegrationEvents.csproj", "src/Modules/Pockets/Finance.Modules.Pockets.IntegrationEvents/"]

COPY ["src/Modules/Imports/Finance.Modules.Imports.Application/Finance.Modules.Imports.Application.csproj", "src/Modules/Imports/Finance.Modules.Imports.Application/"]
COPY ["src/Modules/Imports/Finance.Modules.Imports.Domain/Finance.Modules.Imports.Domain.csproj", "src/Modules/Imports/Finance.Modules.Imports.Domain/"]
COPY ["src/Modules/Imports/Finance.Modules.Imports.Infrastructure/Finance.Modules.Imports.Infrastructure.csproj", "src/Modules/Imports/Finance.Modules.Imports.Infrastructure/"]
COPY ["src/Modules/Imports/Finance.Modules.Imports.Presentation/Finance.Modules.Imports.Presentation.csproj", "src/Modules/Imports/Finance.Modules.Imports.Presentation/"]
COPY ["src/Modules/Imports/Finance.Modules.Imports.IntegrationEvents/Finance.Modules.Imports.IntegrationEvents.csproj", "src/Modules/Imports/Finance.Modules.Imports.IntegrationEvents/"]

COPY ["src/Modules/Attachments/Finance.Modules.Attachments.Application/Finance.Modules.Attachments.Application.csproj", "src/Modules/Attachments/Finance.Modules.Attachments.Application/"]
COPY ["src/Modules/Attachments/Finance.Modules.Attachments.Domain/Finance.Modules.Attachments.Domain.csproj", "src/Modules/Attachments/Finance.Modules.Attachments.Domain/"]
COPY ["src/Modules/Attachments/Finance.Modules.Attachments.Infrastructure/Finance.Modules.Attachments.Infrastructure.csproj", "src/Modules/Attachments/Finance.Modules.Attachments.Infrastructure/"]
COPY ["src/Modules/Attachments/Finance.Modules.Attachments.Presentation/Finance.Modules.Attachments.Presentation.csproj", "src/Modules/Attachments/Finance.Modules.Attachments.Presentation/"]

COPY ["src/Modules/Reminders/Finance.Modules.Reminders.Application/Finance.Modules.Reminders.Application.csproj", "src/Modules/Reminders/Finance.Modules.Reminders.Application/"]
COPY ["src/Modules/Reminders/Finance.Modules.Reminders.Domain/Finance.Modules.Reminders.Domain.csproj", "src/Modules/Reminders/Finance.Modules.Reminders.Domain/"]
COPY ["src/Modules/Reminders/Finance.Modules.Reminders.Infrastructure/Finance.Modules.Reminders.Infrastructure.csproj", "src/Modules/Reminders/Finance.Modules.Reminders.Infrastructure/"]
COPY ["src/Modules/Reminders/Finance.Modules.Reminders.Presentation/Finance.Modules.Reminders.Presentation.csproj", "src/Modules/Reminders/Finance.Modules.Reminders.Presentation/"]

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
