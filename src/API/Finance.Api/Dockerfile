FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["API/Finance.Api/Finance.Api.csproj", "API/Finance.Api/"]
COPY ["Common/Finance.Common.Application/Finance.Common.Application.csproj", "Common/Finance.Common.Application/"]
COPY ["Common/Finance.Common.Domain/Finance.Common.Domain.csproj", "Common/Finance.Common.Domain/"]
COPY ["Common/Finance.Common.Infrastructure/Finance.Common.Infrastructure.csproj", "Common/Finance.Common.Infrastructure/"]
COPY ["Common/Finance.Common.Presentation/Finance.Common.Presentation.csproj", "Common/Finance.Common.Presentation/"]
COPY ["Modules/Tenants/Finance.Modules.Tenants.Application/Finance.Modules.Tenants.Application.csproj", "Modules/Tenants/Finance.Modules.Tenants.Application/"]
COPY ["Modules/Tenants/Finance.Modules.Tenants.Domain/Finance.Modules.Tenants.Domain.csproj", "Modules/Tenants/Finance.Modules.Tenants.Domain/"]
COPY ["Modules/Tenants/Finance.Modules.Tenants.Infrastructure/Finance.Modules.Tenants.Infrastructure.csproj", "Modules/Tenants/Finance.Modules.Tenants.Infrastructure/"]
COPY ["Modules/Tenants/Finance.Modules.Tenants.Presentation/Finance.Modules.Tenants.Presentation.csproj", "Modules/Tenants/Finance.Modules.Tenants.Presentation/"]
COPY ["Modules/Ledgers/Finance.Modules.Ledgers.Application/Finance.Modules.Ledgers.Application.csproj", "Modules/Ledgers/Finance.Modules.Ledgers.Application/"]
COPY ["Modules/Ledgers/Finance.Modules.Ledgers.Domain/Finance.Modules.Ledgers.Domain.csproj", "Modules/Ledgers/Finance.Modules.Ledgers.Domain/"]
COPY ["Modules/Ledgers/Finance.Modules.Ledgers.Infrastructure/Finance.Modules.Ledgers.Infrastructure.csproj", "Modules/Ledgers/Finance.Modules.Ledgers.Infrastructure/"]
COPY ["Modules/Ledgers/Finance.Modules.Ledgers.Presentation/Finance.Modules.Ledgers.Presentation.csproj", "Modules/Ledgers/Finance.Modules.Ledgers.Presentation/"]
COPY ["Modules/Analytics/Finance.Modules.Analytics.Application/Finance.Modules.Analytics.Application.csproj", "Modules/Analytics/Finance.Modules.Analytics.Application/"]
COPY ["Modules/Analytics/Finance.Modules.Analytics.Domain/Finance.Modules.Analytics.Domain.csproj", "Modules/Analytics/Finance.Modules.Analytics.Domain/"]
COPY ["Modules/Analytics/Finance.Modules.Analytics.Infrastructure/Finance.Modules.Analytics.Infrastructure.csproj", "Modules/Analytics/Finance.Modules.Analytics.Infrastructure/"]
COPY ["Modules/Analytics/Finance.Modules.Analytics.Presentation/Finance.Modules.Analytics.Presentation.csproj", "Modules/Analytics/Finance.Modules.Analytics.Presentation/"]
RUN dotnet restore "./API/Finance.Api/Finance.Api.csproj"
COPY . .
WORKDIR "/src/API/Finance.Api"
RUN dotnet build "./Finance.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Finance.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Finance.Api.dll"]
