# GarageHub - Development Roadmap

## 1. Roadmap célja

Ez a dokumentum a GarageHub fejlesztési menetét írja le heti bontásban.

A cél az, hogy napi 1-2 óra tanulással és fejlesztéssel fokozatosan felépüljön egy modern, React + ASP.NET Core alapú full-stack alkalmazás.

A roadmap nem csak technológiákat sorol fel, hanem konkrét projektfeladatokat ad.

---

## 2. Fázisok áttekintése

| Phase | Téma | Időtartam |
|---|---|---:|
| Phase 0 | Projekt előkészítés | 1 hét |
| Phase 1 | Backend + frontend alapok | 5 hét |
| Phase 2 | Alap üzleti modulok | 6 hét |
| Phase 3 | Production-ready backend | 5 hét |
| Phase 4 | Frontend elmélyítés | 4 hét |
| Phase 5 | Cloud & DevOps | 4 hét |
| Phase 6 | AI integráció | 4 hét |
| Phase 7 | Portfolio polish | 3 hét |

Teljes időtáv: kb. 32 hét.

---

# Phase 0 - Project Bootstrap

## Hét 1 - Környezet és repository

### Cél

Legyen működő repository, backend API, frontend app és alap dokumentáció.

### Telepítendő eszközök

- Visual Studio 2022 vagy Rider
- .NET 9 SDK
- Node.js LTS
- npm vagy pnpm
- Docker Desktop
- PostgreSQL
- pgAdmin vagy DBeaver
- Git
- Postman vagy Bruno
- VS Code frontendhez

### Backend feladatok

- `GarageHub` repository létrehozása GitHubon.
- `backend/GarageHub.sln` létrehozása.
- `GarageHub.API` projekt létrehozása.
- Swagger engedélyezése.
- `/health` endpoint létrehozása.

### Frontend feladatok

- `frontend/garagehub-web` létrehozása Vite + React + TypeScript sablonnal.
- Alap routing előkészítése.
- Login oldal placeholder.
- Dashboard oldal placeholder.

### Dokumentáció

- `README.md`
- `docs/PROJECT.md`
- `docs/ROADMAP.md`

### Deliverable

- Backend elindul Swaggerrel.
- Frontend elindul Vite dev szerverrel.
- Repositoryban van alap projektstruktúra.

---

# Phase 1 - Backend és frontend alapok

## Hét 2 - ASP.NET Core alapok

### Tanulás

- Controllers
- Dependency Injection
- Middleware
- Configuration
- Options Pattern
- Logging

### Backend feladat

- API mappa- és projektstruktúra kialakítása.
- Global exception handling első verziója.
- Standard API response modell.

### Frontend feladat

- Alap layout létrehozása.
- Navbar / sidebar placeholder.
- Dashboard oldal skeleton.

### Deliverable

- Egységes hibaválaszok.
- Alap frontend layout.

---

## Hét 3 - Clean Architecture alapstruktúra

### Projektek

Backend solutionben:

- `GarageHub.API`
- `GarageHub.Application`
- `GarageHub.Domain`
- `GarageHub.Infrastructure`
- `GarageHub.Contracts`

### Tanulás

- Dependency Rule
- Domain entities
- DTO-k
- Application services
- Infrastructure services

### Deliverable

- Backend rétegek létrehozva.
- API csak Application réteget használ.

---

## Hét 4 - Entity Framework Core + PostgreSQL

### Tanulás

- DbContext
- Migrations
- Fluent API
- Relationships
- Connection string kezelés

### Feladatok

- PostgreSQL bekötése.
- Első migration.
- `Customer` és `Vehicle` entitások.

### Deliverable

- Adatbázis létrejön migrationnel.
- Customer és Vehicle táblák megjelennek.

---

## Hét 5 - Customer modul

### Backend funkciók

- Customer létrehozása
- Customer módosítása
- Customer lekérdezése ID alapján
- Customer lista paginationnel
- Customer keresés név/email/telefon alapján

### Frontend funkciók

- Customer lista oldal
- Customer létrehozó form
- Customer szerkesztő form

### Tanulás

- React Hook Form
- Zod validation
- TanStack Query alapok

### Deliverable

- Customer modul end-to-end működik.

---

## Hét 6 - Vehicle modul

### Backend funkciók

- Vehicle létrehozása customerhez
- Vehicle módosítása
- Vehicle lekérdezése
- Vehicle lista customer alapján
- rendszám validáció

### Frontend funkciók

- Customer details oldal
- Customerhez tartozó autók listája
- Vehicle form

### Deliverable

- Ügyfélhez autó rendelhető frontendről.

---

# Phase 2 - Üzleti modulok

## Hét 7 - Authentication

### Backend

- User entity
- Password hashing
- Login endpoint
- JWT token
- Refresh token

### Frontend

- Login oldal
- Token tárolás
- Protected routes
- Logout

### Deliverable

- Csak bejelentkezett felhasználó éri el a belső oldalakat.

---

## Hét 8 - Authorization

### Szerepkörök

- Admin
- Manager
- Receptionist
- Mechanic

### Backend

- Role-based authorization
- Policy-based authorization első verzió

### Frontend

- Menüelemek szerepkör alapján
- Unauthorized oldal

### Deliverable

- Mechanic nem lát admin oldalakat.

---

## Hét 9 - Appointment modul

### Backend

- Appointment entity
- Appointment létrehozás
- Módosítás
- Lemondás
- Napi/heti lista

### Frontend

- Appointments oldal
- Egyszerű naptár/lista nézet
- Appointment form

### Deliverable

- Időpontok kezelhetők.

---

## Hét 10-11 - WorkOrder modul

### Backend

- WorkOrder entity
- WorkOrder status enum
- Munkalap létrehozása appointmentből
- Diagnózis rögzítése
- Elvégzett munka rögzítése
- Státuszváltás

### Business rules

- Closed munkalap nem módosítható normál user által.
- Státuszváltás audit logot ír.
- ReadyForPickup státusznál notification event keletkezik.

### Frontend

- WorkOrder lista
- WorkOrder részletező oldal
- Státuszváltó UI
- Mechanic dashboard első verzió

### Deliverable

- Munkalap életciklus működik.

---

## Hét 12 - Inventory modul

### Backend

- InventoryItem
- Supplier
- StockMovement
- Készlet növelés/csökkentés
- Minimum készlet figyelés

### Frontend

- Inventory lista
- Alkatrész form
- Low stock jelzés

### Deliverable

- Alkatrészek kezelhetők, készletmozgás naplózva.

---

## Hét 13 - Invoice / Quote első verzió

### Backend

- Invoice entity
- WorkOrderből invoice generálása
- Nettó, ÁFA, bruttó számítás

### Frontend

- Invoice detail oldal
- WorkOrderből invoice generálás gomb

### Deliverable

- Munkalapból számlaszerű összesítő készül.

---

# Phase 3 - Production-ready backend

## Hét 14 - Docker

### Feladatok

- Dockerfile backendhez
- Dockerfile frontendhez
- PostgreSQL konténer
- API konténer

### Deliverable

- Backend Dockerből fut.

---

## Hét 15 - Docker Compose

### Szolgáltatások

- API
- Frontend
- PostgreSQL
- Redis
- pgAdmin

### Deliverable

- `docker compose up` elindítja a teljes rendszert.

---

## Hét 16 - Redis caching

### Cache célpontok

- Dashboard statisztikák
- Customer lista
- Inventory low stock lista

### Tanulás

- Cache invalidation
- Distributed cache
- TTL

### Deliverable

- Legalább 2 endpoint Redis cache-t használ.

---

## Hét 17 - Hangfire

### Background jobs

- Email notification mock
- Daily report job
- Service reminder job

### Deliverable

- Hangfire dashboard működik.
- Notification queue működik.

---

## Hét 18 - SignalR

### Realtime funkciók

- WorkOrder státusz frissítés
- Dashboard frissítés
- In-app notification

### Frontend

- SignalR client bekötése Reactben

### Deliverable

- Egy státuszváltás realtime megjelenik másik böngészőben.

---

# Phase 4 - Frontend elmélyítés

## Hét 19 - React struktúra rendbetétele

### Feladatok

- Feature-based folder structure
- Shared components
- API client réteg
- Error boundary
- Loading states

### Deliverable

- Frontend kód rendezett, skálázható.

---

## Hét 20 - Forms & validation

### Feladatok

- React Hook Form egységesítése
- Zod schema-k
- Server error mapping

### Deliverable

- Minden fontos form validált.

---

## Hét 21 - Tables, filtering, sorting

### Feladatok

- Customer table
- Vehicle table
- WorkOrder table
- Pagination
- Sorting
- Filtering

### Deliverable

- Admin jellegű listázó oldalak kényelmesen használhatók.

---

## Hét 22 - Dashboard UI

### Feladatok

- Manager dashboard
- Mechanic dashboard
- Receptionist dashboard
- Chartok

### Deliverable

- A rendszer már vizuálisan is bemutatható.

---

# Phase 5 - Cloud & DevOps

## Hét 23 - Testing alapok

### Backend

- xUnit
- FluentAssertions
- Moq
- Unit testek service-ekre

### Frontend

- React Testing Library alapok opcionálisan

### Deliverable

- Legalább 20 backend unit test.

---

## Hét 24 - Integration testing

### Backend

- Testcontainers
- PostgreSQL test konténer
- API integration test

### Deliverable

- Customer és WorkOrder endpointokra integration testek.

---

## Hét 25 - GitHub Actions

### Pipeline

- Restore
- Build
- Test
- Docker build opcionálisan

### Deliverable

- Pull requestnél automatikus build és test fut.

---

## Hét 26 - Azure deploy

### Azure komponensek

- App Service backendnek
- Static Web Apps vagy App Service frontendnek
- Azure Database for PostgreSQL

### Deliverable

- Alkalmazás elérhető Azure-on.

---

# Phase 6 - AI integráció

## Hét 27 - OpenAI / Azure AI alapok

### Feladatok

- AI service interface
- Provider implementáció
- API kulcsok biztonságos kezelése

### Deliverable

- Backend tud AI endpointot hívni.

---

## Hét 28 - AI hibaleírás elemzés

### Funkció

A szervizbe érkező hibaleírásból az AI javaslatot készít.

### Deliverable

- Appointment probléma leírásából AI analysis készül.

---

## Hét 29 - AI work order summary

### Funkció

Szerelő jegyzeteiből ügyfélbarát összefoglaló készül.

### Deliverable

- WorkOrder detail oldalon generálható summary.

---

## Hét 30 - AI search első verzió

### Funkció

Természetes nyelvű keresés a munkalapok között.

### Deliverable

- Egyszerű AI-assisted search működik.

---

# Phase 7 - Portfolio polish

## Hét 31 - Refaktor és teljesítmény

### Feladatok

- Lassú queryk optimalizálása
- Indexek ellenőrzése
- Duplikációk csökkentése
- Kód review saját magadnak

### Deliverable

- Kód tisztább, gyorsabb, dokumentáltabb.

---

## Hét 32 - Dokumentáció

### Elkészítendő dokumentumok

- PROJECT.md
- ROADMAP.md
- ARCHITECTURE.md
- DATABASE.md
- API.md
- DEPLOYMENT.md opcionálisan

### Deliverable

- GitHub repo dokumentációja interjúképes.

---

## Hét 33 - Bemutató és portfólió

### Feladatok

- Screenshotok
- Demo adatok
- README javítás
- LinkedIn / CV projektleírás
- Rövid demó videó opcionálisan

### Deliverable

- Projekt bemutatható állapotban van.

---

# Heti munkaritmus napi 1-2 órával

## Hétfő

Tanulás + jegyzetelés.

## Kedd

Backend implementáció.

## Szerda

Frontend implementáció.

## Csütörtök

Tesztelés / refaktor.

## Péntek

Dokumentáció / hibajavítás.

## Szombat

Nagyobb feature fejlesztés 2 órában.

## Vasárnap

Áttekintés, commitok rendezése, következő hét megtervezése.

---

# Definition of Done minden feature-re

Egy feature akkor kész, ha:

- backend endpoint működik,
- validáció van,
- hibakezelés van,
- Swaggerben kipróbálható,
- frontendről használható,
- legalább alap teszt van hozzá,
- dokumentáció frissült,
- commit rendezett.
