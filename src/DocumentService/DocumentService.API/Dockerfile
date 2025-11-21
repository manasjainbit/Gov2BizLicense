FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["src/DocumentService/DocumentService.API/DocumentService.API.csproj", "DocumentService/DocumentService.API/"]
COPY ["src/Shared/Common/Common.csproj", "Shared/Common/"]
COPY ["src/Shared/EventBus/EventBus.csproj", "Shared/EventBus/"]
RUN dotnet restore "DocumentService/DocumentService.API/DocumentService.API.csproj"
COPY src/ .
WORKDIR "/src/DocumentService/DocumentService.API"
RUN dotnet build "DocumentService.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DocumentService.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DocumentService.API.dll"]
