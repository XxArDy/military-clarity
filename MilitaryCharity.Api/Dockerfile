FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["MilitaryCharity.Api/MilitaryCharity.Api.csproj", "MilitaryCharity.Api/"]
COPY ["MilitaryCharity.Application/MilitaryCharity.Application.csproj", "MilitaryCharity.Application/"]
COPY ["MilitaryCharity.Domain/MilitaryCharity.Domain.csproj", "MilitaryCharity.Domain/"]
COPY ["MilitaryCharity.Infrastructure/MilitaryCharity.Infrastructure.csproj", "MilitaryCharity.Infrastructure/"]

RUN dotnet restore "MilitaryCharity.Api/MilitaryCharity.Api.csproj"
COPY . .
WORKDIR "/src/MilitaryCharity.Api"
RUN dotnet build "MilitaryCharity.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MilitaryCharity.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MilitaryCharity.Api.dll"]

