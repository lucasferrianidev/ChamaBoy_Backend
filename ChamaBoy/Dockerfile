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

