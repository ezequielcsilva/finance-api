# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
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
COPY ["src/Common/Finance.Common.Infrastructure/Finance.Common.Infrastructure.csproj", "src/Common/Finance.Common.Infrastructure/"]
COPY ["src/Common/Finance.Common.Domain/Finance.Common.Domain.csproj", "src/Common/Finance.Common.Domain/"]
COPY ["src/Common/Finance.Common.Resources/Finance.Common.Resources.csproj", "src/Common/Finance.Common.Resources/"]
COPY ["src/Modules/Analytics/Finance.Modules.Analytics.Infrastructure/Finance.Modules.Analytics.Infrastructure.csproj", "src/Modules/Analytics/Finance.Modules.Analytics.Infrastructure/"]
COPY ["src/Modules/Analytics/Finance.Modules.Analytics.Application/Finance.Modules.Analytics.Application.csproj", "src/Modules/Analytics/Finance.Modules.Analytics.Application/"]
COPY ["src/Modules/Analytics/Finance.Modules.Analytics.Domain/Finance.Modules.Analytics.Domain.csproj", "src/Modules/Analytics/Finance.Modules.Analytics.Domain/"]
COPY ["src/Modules/Analytics/Finance.Modules.Analytics.Presentation/Finance.Modules.Analytics.Presentation.csproj", "src/Modules/Analytics/Finance.Modules.Analytics.Presentation/"]

RUN dotnet restore "./src/Worker/Finance.Worker/Finance.Worker.csproj"
COPY . .
WORKDIR "/src/src/Worker/Finance.Worker"
RUN dotnet publish "./Finance.Worker.csproj" -c "$BUILD_CONFIGURATION" -o /app/publish /p:UseAppHost=false

FROM base AS final
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Finance.Worker.dll"]
