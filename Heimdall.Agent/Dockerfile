FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Heimdall.Agent/Heimdall.Agent.csproj", "Heimdall.Agent/"]
COPY ["Heimdall.Shared/Heimdall.Shared.csproj", "Heimdall.Shared/"]
RUN dotnet restore "Heimdall.Agent/Heimdall.Agent.csproj"

COPY . .
WORKDIR "/src/Heimdall.Agent"
RUN dotnet build "Heimdall.Agent.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Heimdall.Agent.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Heimdall.Agent.dll"]
