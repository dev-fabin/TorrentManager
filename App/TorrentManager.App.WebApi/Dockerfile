# ============================================================
# BASE: Runtime para produção
# ============================================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

ARG ENVIRONMENT=Production
ENV ASPNETCORE_ENVIRONMENT=$ENVIRONMENT

EXPOSE 8081

# ============================================================
# BUILD
# ============================================================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ./App/TorrentManager.App.WebApi/*.csproj ./App/TorrentManager.App.WebApi/
COPY ./Application/TorrentManager.Application/*.csproj ./Application/TorrentManager.Application/
COPY ./Domain/TorrentManager.Domain/*.csproj ./Domain/TorrentManager.Domain/
COPY ./Contracts/TorrentManager.Contracts/*.csproj ./Contracts/TorrentManager.Contracts/
COPY ./Data/TorrentManager.Data.EF/*.csproj ./Data/TorrentManager.Data.EF/
COPY ./Infra/TorrentManager.Infra.EntityFramework/*.csproj ./Infra/TorrentManager.Infra.EntityFramework/
COPY ./Infra/TorrentManager.Infra.AMQP/*.csproj ./Infra/TorrentManager.Infra.AMQP/
COPY ./Infra/TorrentManager.Infra.QBitTorrent/*.csproj ./Infra/TorrentManager.Infra.QBitTorrent/
COPY ./Infra/TorrentManager.Infra.Quartz/*.csproj ./Infra/TorrentManager.Infra.Quartz/

RUN dotnet restore ./App/TorrentManager.App.WebApi/TorrentManager.App.WebApi.csproj

COPY . .

WORKDIR /src/App/TorrentManager.App.WebApi
RUN dotnet build -c Release -o /app/build

# ============================================================
# PUBLISH
# ============================================================
FROM build AS publish
RUN dotnet publish "TorrentManager.App.WebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false


# ============================================================
# FINAL
# ============================================================
FROM base AS final
WORKDIR /app

COPY --from=publish /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:8081

ENTRYPOINT ["dotnet", "TorrentManager.App.WebApi.dll"]