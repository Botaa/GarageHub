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

The local development seed creates an administrator when no account exists:

- Email: `admin@garagehub.local`
- Password: `GarageHub123!`

When `SEED_DEMO_USERS=true`, the same local-only password is also assigned to:

- `manager@garagehub.local`
- `receptionist@garagehub.local`
- `mechanic@garagehub.local`

Override these values with `SEED_ADMIN_EMAIL` and `SEED_ADMIN_PASSWORD` in `.env`. Disable demo accounts with `SEED_DEMO_USERS=false`. Always replace the development JWT secret and seed password outside local development.

In Development, the API automatically applies pending EF Core migrations. Sign in at `/login`; Customer, Vehicle, Appointment, Work Order, Inventory, Invoice and Admin User management are available through role-protected pages and API endpoints. Inventory includes suppliers, low-stock alerts, audited stock movements and transactional part usage on work orders. Draft invoices can be generated from priced work orders, issued, marked as paid or cancelled, and printed from the browser. Redis caches customer-list and low-stock queries with short TTLs and mutation-driven invalidation; cache outages fall back to PostgreSQL without taking the API offline. Authenticated employees can use the persistent floating workshop chat, while SignalR pushes chat messages, work-order changes, dashboard refreshes and in-app notifications in real time. The dashboard adapts its statistics, schedule, workload and financial views to each employee role. Hangfire persists background jobs in PostgreSQL, queues ready-for-pickup email mocks, and schedules daily reports and service reminders; its dashboard is available only to administrators through the application.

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
