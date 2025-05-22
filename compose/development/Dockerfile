FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY HealthSync.sln ./
COPY HealthSync.Api/HealthSync.Api.csproj ./HealthSync.Api/
COPY HealthSync.EF/HealthSync.EF.csproj ./HealthSync.EF/
COPY HealthSync.Core/HealthSync.Core.csproj ./HealthSync.Core/
COPY HealthSync.Test/HealthSync.Test.csproj ./HealthSync.Test/

RUN dotnet restore HealthSync.sln

COPY . .
WORKDIR "/src/HealthSync.Api"
RUN dotnet build "HealthSync.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "HealthSync.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HealthSync.Api.dll"]
