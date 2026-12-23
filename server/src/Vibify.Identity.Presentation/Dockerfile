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
COPY ["src/Services/Identity/Vibify.Identity.Presentation/Vibify.Identity.Presentation.csproj", "src/Services/Identity/Vibify.Identity.Presentation/"]
COPY ["src/Common/Vibify.Common.Presentation/Vibify.Common.Presentation.csproj", "src/Common/Vibify.Common.Presentation/"]
COPY ["src/Common/Vibify.Common.Application/Vibify.Common.Application.csproj", "src/Common/Vibify.Common.Application/"]
COPY ["src/Common/Vibify.Common.Domain/Vibify.Common.Domain.csproj", "src/Common/Vibify.Common.Domain/"]
COPY ["src/Common/Vibify.Common.Events/Vibify.Common.Events.csproj", "src/Common/Vibify.Common.Events/"]
COPY ["src/Common/Vibify.Common.Infrastructure/Vibify.Common.Infrastructure.csproj", "src/Common/Vibify.Common.Infrastructure/"]
COPY ["src/Services/Identity/Vibify.Identity.Application/Vibify.Identity.Application.csproj", "src/Services/Identity/Vibify.Identity.Application/"]
COPY ["src/Services/Identity/Vibify.Identity.Domain/Vibify.Identity.Domain.csproj", "src/Services/Identity/Vibify.Identity.Domain/"]
COPY ["src/Services/Identity/Vibify.Identity.Events/Vibify.Identity.Events.csproj", "src/Services/Identity/Vibify.Identity.Events/"]
COPY ["src/Services/Identity/Vibify.Identity.Infrastructure/Vibify.Identity.Infrastructure.csproj", "src/Services/Identity/Vibify.Identity.Infrastructure/"]
RUN dotnet restore "./src/Services/Identity/Vibify.Identity.Presentation/Vibify.Identity.Presentation.csproj"
COPY . .
WORKDIR "/src/src/Services/Identity/Vibify.Identity.Presentation"
RUN dotnet build "./Vibify.Identity.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Vibify.Identity.Presentation.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Vibify.Identity.Presentation.dll"]
