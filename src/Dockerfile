# 1. Etapa de Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copia os arquivos de projeto para aproveitar o cache de restauração
COPY src/OnlineStore.Domain/*.csproj ./src/OnlineStore.Domain/
COPY src/OnlineStore.Application/*.csproj ./src/OnlineStore.Application/
COPY src/OnlineStore.Infrastructure/*.csproj ./src/OnlineStore.Infrastructure/
COPY src/OnlineStore.Api/*.csproj ./src/OnlineStore.Api/

# Restaura as dependências
RUN dotnet restore ./src/OnlineStore.Api/OnlineStore.Api.csproj

# Copia todo o código fonte e compila em modo Release
COPY . .
RUN dotnet publish ./src/OnlineStore.Api/OnlineStore.Api.csproj -c Release -o /app/publish

# 2. Etapa Final de Runtime (Imagem leve)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OnlineStore.Api.dll"]