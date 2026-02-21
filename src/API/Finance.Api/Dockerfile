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
COPY ["Modules/Tenancy/Finance.Modules.Tenancy.Application/Finance.Modules.Tenancy.Application.csproj", "Modules/Tenancy/Finance.Modules.Tenancy.Application/"]
COPY ["Modules/Tenancy/Finance.Modules.Tenancy.Domain/Finance.Modules.Tenancy.Domain.csproj", "Modules/Tenancy/Finance.Modules.Tenancy.Domain/"]
COPY ["Modules/Tenancy/Finance.Modules.Tenancy.Infrastructure/Finance.Modules.Tenancy.Infrastructure.csproj", "Modules/Tenancy/Finance.Modules.Tenancy.Infrastructure/"]
COPY ["Modules/Tenancy/Finance.Modules.Tenancy.Presentation/Finance.Modules.Tenancy.Presentation.csproj", "Modules/Tenancy/Finance.Modules.Tenancy.Presentation/"]
COPY ["Modules/Ledger/Finance.Modules.Ledger.Application/Finance.Modules.Ledger.Application.csproj", "Modules/Ledger/Finance.Modules.Ledger.Application/"]
COPY ["Modules/Ledger/Finance.Modules.Ledger.Domain/Finance.Modules.Ledger.Domain.csproj", "Modules/Ledger/Finance.Modules.Ledger.Domain/"]
COPY ["Modules/Ledger/Finance.Modules.Ledger.Infrastructure/Finance.Modules.Ledger.Infrastructure.csproj", "Modules/Ledger/Finance.Modules.Ledger.Infrastructure/"]
COPY ["Modules/Ledger/Finance.Modules.Ledger.Presentation/Finance.Modules.Ledger.Presentation.csproj", "Modules/Ledger/Finance.Modules.Ledger.Presentation/"]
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
