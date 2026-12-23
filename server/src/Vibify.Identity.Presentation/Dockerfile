# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/aspnet:11.0-alpine AS base
USER $APP_UID
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Packages.props", "."]
COPY ["Directory.Build.props", "."]
COPY ["Directory.Build.*.props", "./"]
COPY ["Directory.Build.targets", "."]
COPY ["nuget.config", "."]
COPY ["src/Vibify.Identity.Presentation/Vibify.Identity.Presentation.csproj", "src/Vibify.Identity.Presentation/"]
COPY ["src/Vibify.Identity.Application/Vibify.Identity.Application.csproj", "src/Vibify.Identity.Application/"]
COPY ["src/Vibify.Identity.Domain/Vibify.Identity.Domain.csproj", "src/Vibify.Identity.Domain/"]
COPY ["src/Vibify.Identity.Events/Vibify.Identity.Events.csproj", "src/Vibify.Identity.Events/"]
COPY ["src/Vibify.Identity.Infrastructure/Vibify.Identity.Infrastructure.csproj", "src/Vibify.Identity.Infrastructure/"]
RUN --mount=type=secret,id=vibify_packages_token,env=VIBIFY_PACKAGES_TOKEN dotnet restore "./src/Vibify.Identity.Presentation/Vibify.Identity.Presentation.csproj"
COPY . .
WORKDIR "/src/src/Vibify.Identity.Presentation"
RUN dotnet build "./Vibify.Identity.Presentation.csproj" -c $BUILD_CONFIGURATION --no-restore -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Vibify.Identity.Presentation.csproj" -c $BUILD_CONFIGURATION --no-restore -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Vibify.Identity.Presentation.dll"]
