# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["Directory.Build.props", "Directory.Packages.props", "./"]
COPY ["src/Worker/Finance.Worker/Finance.Worker.csproj", "src/Worker/Finance.Worker/"]
COPY ["src/Common/Finance.Common.Application/Finance.Common.Application.csproj", "src/Common/Finance.Common.Application/"]
COPY ["src/Common/Finance.Common.Domain/Finance.Common.Domain.csproj", "src/Common/Finance.Common.Domain/"]
COPY ["src/Common/Finance.Common.Infrastructure/Finance.Common.Infrastructure.csproj", "src/Common/Finance.Common.Infrastructure/"]
COPY ["src/Common/Finance.Common.Presentation/Finance.Common.Presentation.csproj", "src/Common/Finance.Common.Presentation/"]
COPY ["src/Common/Finance.Common.Resources/Finance.Common.Resources.csproj", "src/Common/Finance.Common.Resources/"]

COPY ["src/Modules/Cash/Finance.Modules.Cash.IntegrationEvents/Finance.Modules.Cash.IntegrationEvents.csproj", "src/Modules/Cash/Finance.Modules.Cash.IntegrationEvents/"]

COPY ["src/Modules/Reporting/Finance.Modules.Reporting.Application/Finance.Modules.Reporting.Application.csproj", "src/Modules/Reporting/Finance.Modules.Reporting.Application/"]
COPY ["src/Modules/Reporting/Finance.Modules.Reporting.Domain/Finance.Modules.Reporting.Domain.csproj", "src/Modules/Reporting/Finance.Modules.Reporting.Domain/"]
COPY ["src/Modules/Reporting/Finance.Modules.Reporting.Infrastructure/Finance.Modules.Reporting.Infrastructure.csproj", "src/Modules/Reporting/Finance.Modules.Reporting.Infrastructure/"]
COPY ["src/Modules/Reporting/Finance.Modules.Reporting.Presentation/Finance.Modules.Reporting.Presentation.csproj", "src/Modules/Reporting/Finance.Modules.Reporting.Presentation/"]

RUN dotnet restore "./src/Worker/Finance.Worker/Finance.Worker.csproj"
COPY . .
WORKDIR "/src/src/Worker/Finance.Worker"
RUN dotnet publish "./Finance.Worker.csproj" -c "$BUILD_CONFIGURATION" -o /app/publish /p:UseAppHost=false

FROM base AS final
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Finance.Worker.dll"]
