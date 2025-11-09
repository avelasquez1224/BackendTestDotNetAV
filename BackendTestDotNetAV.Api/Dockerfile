FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["BackendTestDotNetAV.Api.csproj", "./"]
RUN dotnet restore "./BackendTestDotNetAV.Api.csproj"
COPY . .
RUN dotnet build "BackendTestDotNetAV.Api.csproj" -c Release -o /app/build

# Publicar
FROM build AS publish
RUN dotnet publish "BackendTestDotNetAV.Api.csproj" -c Release -o /app/publish

# Ejecutar
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BackendTestDotNetAV.Api.dll"]
