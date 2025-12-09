FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["TurboKartingApp.API/TurboKartingApp.API.csproj", "TurboKartingApp.API/"]
COPY ["TurboKartingApp.Application/TurboKartingApp.Application.csproj", "TurboKartingApp.Application/"]
COPY ["TurboKartingApp.Domain/TurboKartingApp.Domain.csproj", "TurboKartingApp.Domain/"]
COPY ["TurboKartingApp.Infrastructure/TurboKartingApp.Infrastructure.csproj", "TurboKartingApp.Infrastructure/"]
RUN dotnet restore "TurboKartingApp.API/TurboKartingApp.API.csproj"
COPY . .
WORKDIR "/src/TurboKartingApp.API"
RUN dotnet build "./TurboKartingApp.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TurboKartingApp.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TurboKartingApp.API.dll"]
