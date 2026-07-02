# Etapa 1 - Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src/ChamaBoy

COPY . .

RUN dotnet restore "ChamaBoy.csproj"

RUN dotnet publish "ChamaBoy.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Etapa 2 - Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "ChamaBoy.dll"]

RUN apt-get update \
    && apt-get install -y wget \
    && rm -rf /var/lib/apt/lists/*

HEALTHCHECK --interval=30s --timeout=5s --start-period=20s --retries=3 \
  CMD wget --no-verbose --tries=1 --spider http://o13imou1qarerug0yfdswo91.187.127.42.66.sslip.io:3000/health || exit 1