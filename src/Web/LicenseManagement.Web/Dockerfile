FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["src/Web/LicenseManagement.Web/LicenseManagement.Web.csproj", "Web/LicenseManagement.Web/"]
COPY ["src/Shared/Common/Common.csproj", "Shared/Common/"]
RUN dotnet restore "Web/LicenseManagement.Web/LicenseManagement.Web.csproj"
COPY src/ .
WORKDIR "/src/Web/LicenseManagement.Web"
RUN dotnet build "LicenseManagement.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LicenseManagement.Web.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LicenseManagement.Web.dll"]
