<div align="center">

# GarageHub

### From the first appointment to the final invoice.

A full-stack workspace for managing the everyday operations of an automotive repair shop.

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-9-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![React](https://img.shields.io/badge/React-19-149ECA?style=flat-square&logo=react&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=flat-square&logo=typescript&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=flat-square&logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=flat-square&logo=docker&logoColor=white)

[Overview](#overview) · [Features](#features) · [Engineering](#engineering) · [Run locally](#run-locally)

</div>

---

## Overview

Running a repair shop means keeping customers, vehicles, appointments, repairs, parts and payments in sync. **GarageHub brings that workflow into one application**, giving receptionists, mechanics and managers a shared view of the workshop.

A receptionist registers a customer and schedules a visit. A mechanic tracks the repair and records the parts used. The team can then generate an invoice from the priced work order and track its payment status. Role-specific dashboards, live updates and workshop chat help everyone stay informed along the way.

Built as a **full-stack portfolio project**, GarageHub demonstrates how a business workflow translates into domain rules, a layered backend and a typed React interface.

```mermaid
flowchart LR
    A[Customer & vehicle] --> B[Appointment]
    B --> C[Work order]
    C --> D[Repair & parts usage]
    D --> E[Invoice & payment status]
```

## Features

| Area | What it enables |
| --- | --- |
| **Customers & vehicles** | Keep customer records and their vehicles connected in one place. |
| **Appointments & work orders** | Schedule visits, assign repair work and follow its progress. |
| **Inventory & suppliers** | Manage parts, monitor low stock and track stock movements and work-order part usage. |
| **Invoicing** | Generate drafts from priced work orders, issue invoices, mark them as paid or cancelled, and print them from the browser. |
| **Role-based dashboards** | Surface relevant schedules, workload, statistics and financial views for each employee role. |
| **Team collaboration** | Use persistent workshop chat, live work-order updates and in-app notifications. |
| **Access management** | Authenticate employees and protect pages and API operations with role-based permissions. |
| **Background processing** | Run scheduled reports, service reminders and queued pickup-notification jobs. Email delivery currently uses a mock implementation. |

## Engineering

The implementation connects the user-facing workflow to several backend concerns:

- **Business rules in the domain:** work-order transitions, inventory movements and invoice lifecycles are modeled explicitly, with domain and application unit tests.
- **Clean Architecture:** separate Domain, Application, Infrastructure, API and Contracts projects keep business logic and infrastructure concerns organized.
- **Consistent inventory:** transactional part usage connects work orders to stock changes and audited movements.
- **Resilient caching:** Redis accelerates customer-list and low-stock queries, with short expiration times, invalidation after changes and a database fallback when the cache is unavailable.
- **Real-time collaboration:** SignalR delivers chat messages, notifications and updates to work orders and dashboards.
- **Persistent background jobs:** Hangfire stores jobs in PostgreSQL and exposes its dashboard through administrator-only access.

### Technology stack

| Layer | Technologies |
| --- | --- |
| **Frontend** | React 19, TypeScript, Vite, React Router |
| **Data & forms** | TanStack Query, React Hook Form, Zod |
| **Backend** | C#, ASP.NET Core 9, Entity Framework Core |
| **Storage & caching** | PostgreSQL, Redis |
| **Authentication** | JWT, role-based authorization |
| **Live updates & jobs** | SignalR, Hangfire |
| **Development** | Docker Compose, xUnit, PWA tooling |

### Repository structure

```text
GarageHub/
├── backend/
│   ├── src/                    # Domain, Application, Infrastructure, API, Contracts
│   └── tests/                  # Domain and application tests; integration-test scaffold
├── frontend/garagehub-web/     # React + TypeScript client
├── docs/                       # Project scope, architecture, database, API and roadmap
└── docker-compose.yml          # Local application and supporting services
```

## Run locally

**Prerequisite:** Docker with Docker Compose.

1. Copy [`.env.example`](.env.example) to `.env` in the repository root.
2. Start the stack:

   ```sh
   docker compose up --build
   ```

3. Open **[GarageHub](http://localhost:5173)** and sign in with the seeded administrator account.

The initial administrator uses `SEED_ADMIN_EMAIL` and `SEED_ADMIN_PASSWORD` from `.env`. With the unchanged example file, these are `admin@garagehub.local` and `change-me-now`.

When `SEED_DEMO_USERS=true`, you can also explore the app as `manager@garagehub.local`, `receptionist@garagehub.local` or `mechanic@garagehub.local`, using the same seed password. Set it to `false` to disable demo-user seeding. Seed credentials apply when accounts are first created; changing `.env` does not reset existing passwords.

> These settings are for local development. Replace the example credentials and JWT secret before using the application outside your local environment.

<details>
<summary><strong>Development services and alternative startup</strong></summary>

| Service | Address |
| --- | --- |
| Web application | <http://localhost:5173> |
| API | <http://localhost:8080> |
| API health check | <http://localhost:8080/health> |
| pgAdmin | <http://localhost:5050> |

The API automatically applies pending EF Core migrations in Development.

To run the backend separately, install the .NET 9 SDK and configure a reachable PostgreSQL instance through `ConnectionStrings__Database`:

```sh
dotnet tool restore
dotnet run --project backend/src/GarageHub.API
```

To run the frontend separately, install a Node.js version compatible with Vite 8:

```sh
cd frontend/garagehub-web
npm install
npm run dev
```

Run the backend tests from the repository root:

```sh
dotnet test backend/GarageHub.sln
```

</details>

## Further reading

- [Project scope](docs/PROJECT.md) — product goals, roles and intended capabilities.
- [Architecture](docs/ARCHITECTURE.md) — system structure and design direction.
- [Database](docs/DATABASE.md) — data model documentation.
- [API](docs/API.md) — endpoint documentation.
- [Roadmap](docs/ROADMAP.md) — planned development, including cloud deployment and AI integration.

The detailed planning documents are primarily in Hungarian and include future work; the feature overview above describes the current implementation.
