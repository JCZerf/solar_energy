# Base (runtime)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# SDK para build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copia o .csproj e restaura
COPY SolarEnergy/SolarEnergy.csproj SolarEnergy/
RUN dotnet restore SolarEnergy/SolarEnergy.csproj

# Copia o restante
COPY . .

# Build
WORKDIR /src/SolarEnergy
RUN dotnet build SolarEnergy.csproj -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish SolarEnergy.csproj -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final runtime
FROM base AS final
WORKDIR /app

# Instalar ferramentas SQL como root
RUN apt-get update && apt-get install -y \
    curl \
    apt-transport-https \
    gnupg \
    && curl https://packages.microsoft.com/keys/microsoft.asc | apt-key add - \
    && curl https://packages.microsoft.com/config/debian/11/prod.list > /etc/apt/sources.list.d/mssql-release.list \
    && apt-get update \
    && ACCEPT_EULA=Y apt-get install -y mssql-tools18 unixodbc-dev \
    && apt-get clean \
    && rm -rf /var/lib/apt/lists/*

# Adicionar ferramentas SQL ao PATH
ENV PATH="$PATH:/opt/mssql-tools18/bin"

# Copiar arquivos publicados
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "SolarEnergy.dll"]
