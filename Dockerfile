FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["GokartsApp.API/GokartsApp.API.csproj", "GokartsApp.API/"]
COPY ["GokartsApp.Application/GokartsApp.Application.csproj", "GokartsApp.Application/"]
COPY ["GokartsApp.Domain/GokartsApp.Domain.csproj", "GokartsApp.Domain/"]
COPY ["GokartsApp.Infrastructure/GokartsApp.Infrastructure.csproj", "GokartsApp.Infrastructure/"]
RUN dotnet restore "GokartsApp.API/GokartsApp.API.csproj"
COPY . .
WORKDIR "/src/GokartsApp.API"
RUN dotnet build "./GokartsApp.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./GokartsApp.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GokartsApp.API.dll"]
