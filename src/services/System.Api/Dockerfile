# Etapa base: runtime do ASP.NET com tzdata instalado
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
RUN apt-get update && apt-get install -y --no-install-recommends tzdata \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
EXPOSE 80
EXPOSE 5132

# Etapa de build com o SDK do .NET
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copia apenas os arquivos de projeto primeiro para aproveitar cache do Docker
COPY ["services/Sabiuz.Api/Sabiuz.Api.csproj", "services/Sabiuz.Api/"]
COPY ["building-blocks/Sabiuz.Core/Sabiuz.Core.csproj", "building-blocks/Sabiuz.Core/"]

RUN dotnet restore "services/Sabiuz.Api/Sabiuz.Api.csproj"

# Copia o restante da aplicação
COPY . .

WORKDIR "services/Sabiuz.Api"
RUN dotnet build "Sabiuz.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Etapa de publicação (otimizada)
FROM build AS publish
RUN dotnet publish "Sabiuz.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish --no-restore

# Etapa final com o runtime e os arquivos publicados
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "Sabiuz.Api.dll"]
