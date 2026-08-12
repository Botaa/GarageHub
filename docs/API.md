# GarageHub - API Documentation

## 1. API célja

A GarageHub backend REST API-t biztosít a React frontend számára.

Az API célja:

- ügyfelek kezelése,
- járművek kezelése,
- időpontok kezelése,
- munkalapok kezelése,
- készlet kezelése,
- számlaszerű dokumentumok kezelése,
- authentikáció,
- dashboard adatok,
- AI funkciók.

---

## 2. Alap URL

Helyi fejlesztés:

```text
https://localhost:5001/api
```

Docker környezetben:

```text
http://localhost:8080/api
```

---

## 3. Általános szabályok

### Content-Type

```http
Content-Type: application/json
```

### Authentication

Védett endpointoknál:

```http
Authorization: Bearer <access_token>
```

### Dátumformátum

ISO 8601:

```text
2026-07-06T10:30:00Z
```

---

## 4. Standard hibaválasz

```json
{
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "Validation failed.",
    "details": {
      "email": ["Email is required."]
    }
  }
}
```

---

## 5. Pagination

Listázó endpointoknál:

```http
GET /api/customers?page=1&pageSize=20
```

Válasz:

```json
{
  "items": [],
  "page": 1,
  "pageSize": 20,
  "totalCount": 120,
  "totalPages": 6
}
```

---

# 6. Auth API

## POST /auth/login

Bejelentkezés.

### Request

```json
{
  "email": "admin@garagehub.local",
  "password": "Password123!"
}
```

### Response

```json
{
  "accessToken": "jwt-token",
  "refreshToken": "refresh-token",
  "expiresAt": "2026-07-06T12:00:00Z",
  "user": {
    "id": "uuid",
    "email": "admin@garagehub.local",
    "firstName": "Admin",
    "lastName": "User",
    "role": "Admin"
  }
}
```

---

## POST /auth/refresh

Access token frissítése.

### Request

```json
{
  "refreshToken": "refresh-token"
}
```

---

## POST /auth/logout

Refresh token visszavonása.

---

# 7. Customers API

## GET /customers

Ügyfelek listázása.

Az ügyféllista lekérdezései Redis cache-t használnak 5 perces TTL-lel. Ügyfél vagy jármű létrehozása, módosítása és archiválása új cache-verziót indít.

### Query paraméterek

```text
page
pageSize
search
sortBy
sortDirection
```

### Példa

```http
GET /api/customers?page=1&pageSize=20&search=kovacs
```

### Response

```json
{
  "items": [
    {
      "id": "uuid",
      "firstName": "Péter",
      "lastName": "Kovács",
      "email": "peter.kovacs@example.com",
      "phoneNumber": "+36301234567",
      "vehicleCount": 2
    }
  ],
  "page": 1,
  "pageSize": 20,
  "totalCount": 1,
  "totalPages": 1
}
```

---

## GET /customers/{id}

Ügyfél részletei.

### Response

```json
{
  "id": "uuid",
  "firstName": "Péter",
  "lastName": "Kovács",
  "email": "peter.kovacs@example.com",
  "phoneNumber": "+36301234567",
  "addressLine": "Fő utca 1.",
  "city": "Veszprém",
  "postalCode": "8200",
  "notes": "Visszatérő ügyfél",
  "vehicles": []
}
```

---

## POST /customers

Ügyfél létrehozása.

### Request

```json
{
  "firstName": "Péter",
  "lastName": "Kovács",
  "email": "peter.kovacs@example.com",
  "phoneNumber": "+36301234567",
  "addressLine": "Fő utca 1.",
  "city": "Veszprém",
  "postalCode": "8200",
  "notes": "Visszatérő ügyfél"
}
```

### Response

```json
{
  "id": "uuid"
}
```

---

## PUT /customers/{id}

Ügyfél módosítása.

---

## DELETE /customers/{id}

Ügyfél archiválása.

---

# 8. Vehicles API

## GET /vehicles

Járművek listázása.

Query:

```text
page
pageSize
search
customerId
```

---

## GET /vehicles/{id}

Jármű részletei.

---

## POST /vehicles

Jármű létrehozása.

### Request

```json
{
  "customerId": "uuid",
  "licensePlate": "ABC-123",
  "vin": "WVWZZZ1JZXW000001",
  "make": "Volkswagen",
  "model": "Golf",
  "year": 2016,
  "mileage": 185000,
  "fuelType": "Diesel",
  "engineCode": "CFFB",
  "notes": "Olajfogyasztásra figyelni"
}
```

---

## GET /customers/{customerId}/vehicles

Ügyfélhez tartozó járművek.

---

# 9. Appointments API

## GET /appointments

Időpontok listázása.

Query:

```text
from
until
status
mechanicId
```

---

## POST /appointments

Időpont létrehozása.

### Request

```json
{
  "customerId": "uuid",
  "vehicleId": "uuid",
  "scheduledStart": "2026-07-07T08:00:00Z",
  "estimatedDurationMinutes": 90,
  "problemDescription": "Hidegen nehezen indul.",
  "notes": "Ügyfél megvárja."
}
```

---

## PATCH /appointments/{id}/status

Időpont státusz módosítása.

### Request

```json
{
  "status": "Confirmed"
}
```

---

## POST /work-orders

Munkalap létrehozása egy megerősített időpontból. A sikeres létrehozás az időpontot teljesítetté teszi.

---

# 10. WorkOrders API

## GET /work-orders

Munkalapok listázása.

Query:

```text
page
pageSize
status
mechanicId
search
```

---

## GET /work-orders/{id}

Munkalap részletei.

### Response

```json
{
  "id": "uuid",
  "workOrderNumber": "WO-2026-0001",
  "customerId": "uuid",
  "customerName": "Kovács Péter",
  "vehicleId": "uuid",
  "vehicleName": "Volkswagen Golf",
  "licensePlate": "ABC-123",
  "reportedIssue": "Hidegen nehezen indul.",
  "diagnosis": "Akkumulátor gyenge.",
  "workPerformed": "Akkumulátor cserélve.",
  "status": "InRepair",
  "laborHours": 1.5,
  "laborRate": 15000,
  "laborTotal": 22500,
  "partsTotal": 42000,
  "totalAmount": 64500,
  "statusHistory": []
}
```

---

## POST /work-orders

Munkalap létrehozása.

### Request

```json
{
  "appointmentId": "uuid",
  "assignedMechanicId": "uuid",
  "mileageAtService": 185400
}
```

---

## PUT /work-orders/{id}

Diagnózis, elvégzett munka, szerelő, kilométeróra és költségadatok frissítése. Lezárt vagy törölt munkalap nem módosítható.

---

## PATCH /work-orders/{id}/status

Munkalap státuszváltása.

### Request

```json
{
  "status": "ReadyForPickup"
}
```

A státuszváltás auditbejegyzést hoz létre. `ReadyForPickup` állapotnál ügyfélértesítés készül.

---

## POST /work-orders/{id}/items

Tétel hozzáadása munkalaphoz.

### Request

```json
{
  "inventoryItemId": "uuid",
  "description": "Olajszűrő",
  "quantity": 1,
  "unitPrice": 4500
}
```

---

## DELETE /work-orders/{id}/items/{itemId}

Tétel eltávolítása.

---

## POST /work-orders/{id}/generate-summary

AI ügyfélbarát összefoglaló generálása.

---

# 11. Inventory API

## GET /inventory-items

Alkatrészek listázása.

Query:

```text
page
pageSize
search
lowStockOnly
supplierId
```

---

## POST /inventory-items

Alkatrész létrehozása.

### Request

```json
{
  "supplierId": "uuid",
  "name": "Bosch olajszűrő",
  "partNumber": "BO-123",
  "category": "Filter",
  "purchasePrice": 2500,
  "sellingPrice": 4500,
  "quantityOnHand": 10,
  "minimumQuantity": 3,
  "location": "A-12"
}
```

---

## POST /inventory-items/{id}/stock-movements

Készletmozgás rögzítése.

### Request

```json
{
  "type": "Purchase",
  "quantity": 5,
  "reason": "Beszerzés"
}
```

`Usage` típusú mozgás csak munkalapon keresztül rögzíthető a `POST /work-orders/{id}/items` végponttal. A művelet egy tranzakcióban csökkenti a készletet, létrehozza a mozgásnaplót és hozzáadja a munkalaptételt.

---

## GET /inventory-items/low-stock

Alacsony készletű tételek. A végpont Redis cache-t használ 2 perces TTL-lel; készlettétel vagy készletmennyiség módosítása azonnal új cache-verziót indít.

---

# 12. Suppliers API

## GET /suppliers

Beszállítók listázása.

---

## POST /suppliers

Beszállító létrehozása.

---

# 13. Invoices API

## GET /invoices

Számlák lapozott listázása. Admin, Manager és Receptionist szerepkörrel érhető el.

### Query paraméterek

- `page`
- `pageSize`
- `status`: `Draft`, `Issued`, `Paid` vagy `Cancelled`
- `search`: számlaszám, munkalapszám, ügyfélnév vagy rendszám

---

## POST /work-orders/{workOrderId}/invoice

Pillanatfelvétel jellegű számla generálása egy árazott, nem törölt munkalapból. Egy munkalaphoz egy számla tartozhat. A munkadíj és az alkatrésztételek külön sorokként kerülnek a számlára; az alapértelmezett áfakulcsot a kliens adja meg.

### Request

```json
{
  "vatRate": 27
}
```

### Response

`201 Created`, a létrehozott számla azonosítójával.

---

## GET /invoices/{id}

Számla részletei, ügyfél- és járműadatokkal, tételsorokkal, valamint nettó, áfa- és bruttó összegekkel.

---

## PATCH /invoices/{id}/status

Számlastátusz módosítása.

### Request

```json
{
  "status": "Issued"
}
```

Engedélyezett átmenetek: `Draft -> Issued`, `Draft -> Cancelled`, `Issued -> Paid`, `Issued -> Cancelled`. A nyomtatás a webes számlarészletezőből érhető el; külön PDF végpont későbbi funkció.

---

# 14. Chat & Realtime API

Minden aktív, bejelentkezett dolgozó közös belső műhelychatet használhat. Az üzenetek tartósan PostgreSQL-ben tárolódnak, a valós idejű továbbítást SignalR végzi.

## GET /chat/messages

Az utolsó üzenetek időrendi sorrendben. Az opcionális `take` paraméter 1 és 100 közé van korlátozva.

---

## POST /chat/messages

Üzenet küldése HTTP fallbackként.

```json
{
  "content": "Elkészült a fékalkatrész rendelése."
}
```

---

## /hubs/staff

JWT-vel védett SignalR hub. WebSocket kapcsolatnál az access token az `access_token` query paraméterben adható át.

Kliens által hívható metódus:

- `SendMessage({ content })`

Szerver által küldött események:

- `ChatMessageReceived`
- `WorkOrderChanged`
- `NotificationReceived`

---

# 15. Dashboard API

## GET /dashboard

Az aktuális felhasználó szerepköréhez igazított dashboard. Minden bejelentkezett dolgozó elérheti.

### Response

```json
{
  "summary": {
    "todayAppointments": 5,
    "activeWorkOrders": 12,
    "readyForPickup": 2,
    "lowStockItems": 3,
    "monthlyRevenue": 1250000
  },
  "workOrdersByStatus": [
    { "status": "Open", "count": 4 },
    { "status": "InRepair", "count": 5 }
  ],
  "recentWorkOrders": [],
  "todaySchedule": [],
  "mechanicWorkload": [],
  "generatedAt": "2026-08-11T10:00:00Z"
}
```

Admin és Manager esetén a havi kifizetett bevétel és a szerelői terhelés is szerepel. Receptionist esetén a napi program és az átvehető járművek kerülnek előtérbe. Mechanic esetén csak a saját munkalapok kerülnek az összesítésbe.

---

# 16. Background Jobs API

A Hangfire a normál PostgreSQL adatbázis külön `hangfire` sémájában tárolja a sorokat és a futási előzményeket.

## POST /background-jobs/daily-report

Admin által manuálisan sorba állított napi műhelyriport. A job az utolsó 24 óra munkalap-, időpont- és bevételi összesítését strukturált naplóba írja.

---

## POST /background-jobs/service-reminders

Admin által manuálisan sorba állított éves szervizemlékeztető mock.

---

## POST /background-jobs/dashboard-session

Adminisztrátori, 15 perces HttpOnly dashboard munkamenetet készít. Ezután a `/hangfire` felület megnyitható. A webes dashboard „Háttérfolyamatok” gombja automatikusan elvégzi ezt a lépést.

Recurring feladatok Europe/Budapest időzónában:

- napi riport: minden nap 18:00,
- szervizemlékeztetők: minden nap 08:00.

Amikor egy munkalap `ReadyForPickup` állapotba kerül, az ügyfélértesítés e-mail mockja automatikusan fire-and-forget jobként kerül a queue-ba.

---

# 17. Notifications API

## GET /notifications

Aktuális user értesítései.

---

## PATCH /notifications/{id}/read

Értesítés olvasottnak jelölése.

---

# 18. AI API

## POST /ai/analyze-vehicle-issue

Hibaleírás elemzése.

### Request

```json
{
  "description": "Hidegen nehezen indul, néha rángat, világít a check engine."
}
```

### Response

```json
{
  "category": "Engine / Ignition / Fuel system",
  "priority": "High",
  "suggestedChecks": [
    "OBD diagnosztika",
    "Gyújtógyertyák ellenőrzése",
    "Akkumulátor ellenőrzése",
    "Injektor vizsgálat"
  ],
  "estimatedDurationMinutes": 120
}
```

---

## POST /ai/generate-work-order-summary

Szerelői jegyzetből ügyfélbarát összefoglaló.

### Request

```json
{
  "mechanicNotes": "olajcsere, szuro csere, elso fekbetet csere"
}
```

### Response

```json
{
  "summary": "Az autón motorolaj- és olajszűrőcsere történt, valamint cserélve lettek az első fékbetétek."
}
```

---

## POST /ai/search-work-orders

Természetes nyelvű keresés.

### Request

```json
{
  "query": "Mutasd az elmúlt fél év fékjavításait."
}
```

---

# 17. SignalR hubok

## /hubs/work-orders

Események:

```text
WorkOrderStatusChanged
WorkOrderAssigned
WorkOrderClosed
```

## /hubs/notifications

Események:

```text
NotificationCreated
NotificationRead
```

---

# 18. Jogosultság példa endpointonként

| Endpoint | Admin | Manager | Receptionist | Mechanic |
|---|---:|---:|---:|---:|
| GET /customers | igen | igen | igen | nem |
| POST /customers | igen | igen | igen | nem |
| GET /vehicles | igen | igen | igen | igen |
| POST /vehicles | igen | igen | igen | nem |
| GET/POST /appointments | igen | igen | igen | nem |
| GET/POST /users | igen | nem | nem | nem |
| GET /work-orders | igen | igen | igen | saját |
| POST /work-orders | igen | igen | igen | nem |
| PUT /work-orders/{id} | igen | igen | igen | saját |
| PATCH /work-orders/{id}/status | igen | igen | nem | saját |
| GET /dashboard/manager | igen | igen | nem | nem |
| GET /inventory-items | igen | igen | igen | igen |
| POST /inventory-items | igen | igen | nem | nem |
| POST /inventory-items/{id}/stock-movements | igen | igen | nem | nem |
| POST /work-orders/{id}/items | igen | igen | nem | saját |

---

# 19. API verziózás

Kezdetben nem szükséges külön verziózás.

Később:

```text
/api/v1/customers
/api/v2/customers
```

---

# 20. Későbbi API bővítések

- Customer portal API
- Online appointment booking public API
- Payment API
- Multi-tenant support
- NAV integration
- File upload API
- Advanced reporting API
