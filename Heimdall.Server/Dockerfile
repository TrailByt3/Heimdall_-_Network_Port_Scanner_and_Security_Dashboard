FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Heimdall.Server/Heimdall.Server.csproj", "Heimdall.Server/"]
COPY ["Heimdall.Client/Heimdall.Client.csproj", "Heimdall.Client/"]
COPY ["Heimdall.Shared/Heimdall.Shared.csproj", "Heimdall.Shared/"]
RUN dotnet restore "Heimdall.Server/Heimdall.Server.csproj"

COPY . .
WORKDIR "/src/Heimdall.Server"
RUN dotnet build "Heimdall.Server.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Heimdall.Server.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Heimdall.Server.dll"]
