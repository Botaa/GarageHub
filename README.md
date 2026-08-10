# GarageHub

GarageHub is a full-stack garage management system built with ASP.NET Core, React and PostgreSQL.

## Project structure

- `backend/` — .NET solution following Clean Architecture
- `frontend/garagehub-web/` — React, TypeScript, Vite and PWA client
- `docs/` — project, architecture, database, API and roadmap documentation

## Local development

### Docker (recommended)

Copy `.env.example` to `.env`, then start the complete stack:

```powershell
docker compose up --build
```

- Application: <http://localhost:5173>
- API: <http://localhost:8080>
- API health check: <http://localhost:8080/health>
- pgAdmin: <http://localhost:5050>

In Development, the API automatically applies pending EF Core migrations. Customer and Vehicle management are available at `/customers` and `/vehicles`, with matching `/api/customers` and `/api/vehicles` endpoints.

### Backend without Docker

```powershell
dotnet tool restore
dotnet run --project backend/src/GarageHub.API
```

The backend needs a reachable PostgreSQL instance and a valid `ConnectionStrings__Database` setting.

### Frontend without Docker

```powershell
cd frontend/garagehub-web
npm install
npm run dev
```

See the [project documentation](docs/PROJECT.md) for the complete scope.
