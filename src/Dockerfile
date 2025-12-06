# Use a imagem base do .NET 8
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Use a imagem SDK para build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copiar arquivo de projeto e restaurar dependências
COPY ["SolarEnergy/SolarEnergy.csproj", "SolarEnergy/"]
RUN dotnet restore "SolarEnergy/SolarEnergy.csproj"

# Copiar todo o código e fazer build
COPY . .
WORKDIR "/src/SolarEnergy"
RUN dotnet build "SolarEnergy.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "SolarEnergy.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Runtime
FROM base AS final
WORKDIR /app

# Instalar ferramentas SQL
USER root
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

USER app
COPY --from=publish /app/publish .

# Ponto de entrada
ENTRYPOINT ["dotnet", "SolarEnergy.dll"]