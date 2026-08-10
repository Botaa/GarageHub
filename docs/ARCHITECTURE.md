# GarageHub - Architecture Documentation

## 1. Architektúra célja

A GarageHub architektúrájának célja, hogy a projekt hosszú távon karbantartható, bővíthető és tesztelhető legyen.

A projekt React frontendből és ASP.NET Core Web API backendből áll.

A backend Clean Architecture elvek alapján épül fel.

---

## 2. Magas szintű rendszerkép

```text
React Frontend
    |
    | HTTPS / REST / SignalR
    v
ASP.NET Core Web API
    |
    | Application services / CQRS
    v
Domain Layer
    |
    | EF Core
    v
PostgreSQL

Redis        Hangfire        Azure Blob Storage        AI Provider
```

---

## 3. Repository struktúra

```text
GarageHub/
├── backend/
│   ├── GarageHub.sln
│   └── src/
│       ├── GarageHub.API/
│       ├── GarageHub.Application/
│       ├── GarageHub.Domain/
│       ├── GarageHub.Infrastructure/
│       └── GarageHub.Contracts/
│
├── frontend/
│   └── garagehub-web/
│
├── docs/
│   ├── PROJECT.md
│   ├── ROADMAP.md
│   ├── ARCHITECTURE.md
│   ├── DATABASE.md
│   └── API.md
│
├── docker-compose.yml
└── README.md
```

---

## 4. Backend rétegek

## 4.1 GarageHub.API

Feladata:

- HTTP endpointok,
- request fogadás,
- response visszaadás,
- authentication middleware,
- authorization,
- Swagger,
- exception handling middleware,
- SignalR hubok.

Az API réteg nem tartalmaz üzleti logikát.

Példa:

```text
CustomersController
VehiclesController
WorkOrdersController
InventoryController
AuthController
```

---

## 4.2 GarageHub.Application

Feladata:

- use case-ek,
- service interface-ek,
- command/query handlerek,
- validáció,
- DTO mapping,
- business workflow-k.

Ide kerülnek például:

```text
CreateCustomerCommand
CreateCustomerHandler
GetCustomersQuery
GetCustomersHandler
CreateWorkOrderCommand
ChangeWorkOrderStatusCommand
```

Az Application réteg nem függhet konkrét adatbázis-technológiától.

---

## 4.3 GarageHub.Domain

Feladata:

- domain entitások,
- value objectek,
- enumok,
- domain szabályok,
- domain eventek.

Példák:

```text
Customer
Vehicle
WorkOrder
InventoryItem
Invoice
WorkOrderStatus
```

A Domain réteg nem függhet semmilyen külső könyvtártól, ahol ez elkerülhető.

---

## 4.4 GarageHub.Infrastructure

Feladata:

- EF Core DbContext,
- repository implementációk, ha szükségesek,
- email küldés,
- Redis implementáció,
- Hangfire jobs,
- Azure Blob Storage,
- AI provider implementáció,
- külső szolgáltatások integrációi.

---

## 4.5 GarageHub.Contracts

Feladata:

- request DTO-k,
- response DTO-k,
- API contractok.

Ez segít tisztán elválasztani a belső domain modellt az API-n keresztül publikált modellektől.

---

## 5. Frontend architektúra

A frontend React + TypeScript + Vite alapú.

Javasolt struktúra:

```text
frontend/garagehub-web/src/
├── app/
│   ├── router.tsx
│   ├── providers.tsx
│   └── queryClient.ts
│
├── features/
│   ├── auth/
│   ├── customers/
│   ├── vehicles/
│   ├── appointments/
│   ├── workOrders/
│   ├── inventory/
│   ├── invoices/
│   └── dashboard/
│
├── shared/
│   ├── api/
│   ├── components/
│   ├── hooks/
│   ├── layouts/
│   ├── types/
│   └── utils/
│
└── main.tsx
```

---

## 6. Frontend fő elvek

### Feature-based structure

Minden üzleti modul saját mappát kap.

Példa:

```text
features/customers/
├── api/
├── components/
├── pages/
├── schemas/
└── types.ts
```

### TanStack Query

A szerverállapot kezelésére TanStack Query használata javasolt.

Feladata:

- API hívások kezelése,
- loading state,
- error state,
- cache,
- refetch,
- mutationök.

### React Hook Form + Zod

Formokhoz:

- React Hook Form,
- Zod schema validáció,
- szerveroldali hibák visszamappelése.

---

## 7. Kommunikáció frontend és backend között

A frontend REST API-n keresztül kommunikál a backenddel.

Példa:

```text
GET /api/customers
POST /api/customers
GET /api/work-orders/{id}
PATCH /api/work-orders/{id}/status
```

Realtime eseményekhez SignalR használható.

Példa:

```text
/workorderHub
/notificationHub
```

---

## 8. Authentication architektúra

A rendszer JWT alapú authenticationt használ.

Folyamat:

1. User elküldi email + password párost.
2. Backend ellenőrzi a jelszót.
3. Backend access tokent és refresh tokent ad vissza.
4. Frontend access tokent használ API hívásokhoz.
5. Lejárt access token esetén refresh endpoint hívódik.

Token kezelés:

- Access token rövid életű.
- Refresh token hosszabb életű.
- Refresh token adatbázisban tárolható hash-elve.

---

## 9. Authorization

Role-based és policy-based authorization vegyesen használható.

Szerepkörök:

- Admin
- Manager
- Receptionist
- Mechanic
- Accountant

Példák:

- Csak Admin kezelhet felhasználókat.
- Mechanic csak saját munkalapjait módosíthatja.
- Manager látja a riportokat.
- Receptionist kezelheti az időpontokat.

---

## 10. Validation

Backend oldalon FluentValidation használható.

Validation helye:

- Application layer command validatorok.

Példa:

```text
CreateCustomerCommandValidator
CreateVehicleCommandValidator
CreateWorkOrderCommandValidator
```

Frontend oldalon Zod schema-k.

---

## 11. Error handling

Backend egységes hibaválasz formát használ.

Példa:

```json
{
  "error": {
    "code": "CUSTOMER_NOT_FOUND",
    "message": "Customer was not found.",
    "details": null
  }
}
```

HTTP státuszkódok:

- 400 validation error
- 401 unauthenticated
- 403 unauthorized
- 404 not found
- 409 conflict
- 500 unexpected error

---

## 12. Logging

Serilog használata javasolt.

Logolni kell:

- requestek,
- hibák,
- státuszváltások,
- background job hibák,
- külső API hívások hibái.

Nem szabad logolni:

- jelszót,
- refresh tokent,
- access tokent,
- API kulcsot.

---

## 13. Caching

Redis cache használható gyakran lekért, ritkán változó adatokhoz.

Cache célpontok:

- dashboard statisztikák,
- customer lista,
- inventory low stock lista,
- lookup adatok.

Cache invalidation:

- Customer módosítás után customer cache törlése.
- Inventory módosítás után inventory cache törlése.
- WorkOrder státuszváltás után dashboard cache törlése.

---

## 14. Background jobs

Hangfire használható háttérfolyamatokhoz.

Példák:

- email értesítések,
- service reminder,
- daily report,
- invoice PDF generálás,
- AI summary generálás hosszabb szöveghez.

---

## 15. SignalR

SignalR realtime eseményekhez.

Példák:

- munkalap státusz frissítés,
- in-app notification,
- dashboard automatikus frissítés.

---

## 16. AI integráció

Az AI integráció külön service interfészen keresztül történjen.

Példa:

```csharp
public interface IAiService
{
    Task<VehicleIssueAnalysisResult> AnalyzeVehicleIssueAsync(string description);
    Task<string> GenerateCustomerFriendlySummaryAsync(string mechanicNotes);
}
```

Infrastructure rétegben lehet konkrét implementáció:

```text
OpenAiService
AzureAiService
MockAiService
```

Fejlesztés alatt először mock implementáció használható.

---

## 17. Tesztelési stratégia

### Unit tesztek

Tesztelendő:

- domain szabályok,
- Application handlerek,
- validátorok,
- számítások.

### Integration tesztek

Tesztelendő:

- API endpointok,
- adatbázis integráció,
- authentication flow,
- WorkOrder státuszváltás.

### Frontend tesztek opcionálisan

- fontos komponensek,
- form validáció,
- protected route működés.

---

## 18. Deployment architektúra

Helyi futtatás:

```text
docker compose up
```

Production-like Azure:

```text
React frontend -> Azure Static Web Apps
ASP.NET Core API -> Azure App Service
PostgreSQL -> Azure Database for PostgreSQL
Redis -> Azure Cache for Redis
Files -> Azure Blob Storage
Logs -> Application Insights
```

---

## 19. Architecture Decision Records

Minden fontos döntést ADR fájlban kell dokumentálni.

Példák:

```text
docs/decisions/001-use-clean-architecture.md
docs/decisions/002-use-postgresql.md
docs/decisions/003-use-react.md
docs/decisions/004-use-redis.md
docs/decisions/005-use-jwt-authentication.md
```

ADR sablon:

```md
# ADR-001 - Decision title

## Context

## Decision

## Consequences

## Alternatives considered
```
