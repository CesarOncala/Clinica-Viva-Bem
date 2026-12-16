# syntax=docker/dockerfile:1

# ---- build ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Restore first so the package layer is cached while only source files change.
COPY global.json Directory.Build.props ./
COPY src/ClinicaVivaBem/ClinicaVivaBem.csproj src/ClinicaVivaBem/
RUN dotnet restore src/ClinicaVivaBem/ClinicaVivaBem.csproj

COPY src/ src/
RUN dotnet publish src/ClinicaVivaBem/ClinicaVivaBem.csproj \
    --configuration Release \
    --no-restore \
    --output /app \
    -p:UseAppHost=false

# ---- runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app .

# Non-root user shipped with the official .NET images.
USER $APP_UID

ENTRYPOINT ["dotnet", "ClinicaVivaBem.dll"]
