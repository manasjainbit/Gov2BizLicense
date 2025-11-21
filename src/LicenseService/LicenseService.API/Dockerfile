FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["src/LicenseService/LicenseService.API/LicenseService.API.csproj", "LicenseService/LicenseService.API/"]
COPY ["src/LicenseService/LicenseService.Application/LicenseService.Application.csproj", "LicenseService/LicenseService.Application/"]
COPY ["src/LicenseService/LicenseService.Domain/LicenseService.Domain.csproj", "LicenseService/LicenseService.Domain/"]
COPY ["src/LicenseService/LicenseService.Infrastructure/LicenseService.Infrastructure.csproj", "LicenseService/LicenseService.Infrastructure/"]
COPY ["src/Shared/Common/Common.csproj", "Shared/Common/"]
COPY ["src/Shared/EventBus/EventBus.csproj", "Shared/EventBus/"]

RUN dotnet restore "LicenseService/LicenseService.API/LicenseService.API.csproj"
COPY src/ .
WORKDIR "/src/LicenseService/LicenseService.API"
RUN dotnet build "LicenseService.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LicenseService.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LicenseService.API.dll"]
