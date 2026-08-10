FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY backend/GarageHub.sln backend/
COPY backend/src/GarageHub.API/GarageHub.API.csproj backend/src/GarageHub.API/
COPY backend/src/GarageHub.Application/GarageHub.Application.csproj backend/src/GarageHub.Application/
COPY backend/src/GarageHub.Contracts/GarageHub.Contracts.csproj backend/src/GarageHub.Contracts/
COPY backend/src/GarageHub.Domain/GarageHub.Domain.csproj backend/src/GarageHub.Domain/
COPY backend/src/GarageHub.Infrastructure/GarageHub.Infrastructure.csproj backend/src/GarageHub.Infrastructure/
COPY backend/tests/GarageHub.Domain.Tests/GarageHub.Domain.Tests.csproj backend/tests/GarageHub.Domain.Tests/
COPY backend/tests/GarageHub.Application.Tests/GarageHub.Application.Tests.csproj backend/tests/GarageHub.Application.Tests/
COPY backend/tests/GarageHub.API.IntegrationTests/GarageHub.API.IntegrationTests.csproj backend/tests/GarageHub.API.IntegrationTests/
RUN dotnet restore backend/GarageHub.sln
COPY backend/ backend/
RUN dotnet publish backend/src/GarageHub.API/GarageHub.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "GarageHub.API.dll"]
