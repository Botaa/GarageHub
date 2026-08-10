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

## POST /appointments/{id}/create-work-order

Munkalap létrehozása időpontból.

---

# 10. WorkOrders API

## GET /work-orders

Munkalapok listázása.

Query:

```text
page
pageSize
status
customerId
vehicleId
mechanicId
from
until
```

---

## GET /work-orders/{id}

Munkalap részletei.

### Response

```json
{
  "id": "uuid",
  "workOrderNumber": "WO-2026-0001",
  "customer": {
    "id": "uuid",
    "name": "Kovács Péter"
  },
  "vehicle": {
    "id": "uuid",
    "licensePlate": "ABC-123",
    "make": "Volkswagen",
    "model": "Golf"
  },
  "reportedIssue": "Hidegen nehezen indul.",
  "diagnosis": "Akkumulátor gyenge.",
  "workPerformed": "Akkumulátor cserélve.",
  "status": "InRepair",
  "laborHours": 1.5,
  "laborRate": 15000,
  "laborTotal": 22500,
  "partsTotal": 42000,
  "totalAmount": 64500,
  "items": []
}
```

---

## POST /work-orders

Munkalap létrehozása.

### Request

```json
{
  "customerId": "uuid",
  "vehicleId": "uuid",
  "appointmentId": "uuid",
  "assignedMechanicId": "uuid",
  "reportedIssue": "Hidegen nehezen indul.",
  "mileageAtService": 185400
}
```

---

## PATCH /work-orders/{id}/status

Munkalap státuszváltása.

### Request

```json
{
  "status": "ReadyForPickup",
  "comment": "Az autó elkészült."
}
```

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

---

## GET /inventory-items/low-stock

Alacsony készletű tételek.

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

Számlák / ajánlatok listázása.

---

## POST /work-orders/{id}/invoice

Számla generálása munkalapból.

---

## GET /invoices/{id}

Számla részletei.

---

## GET /invoices/{id}/pdf

PDF letöltése.

Későbbi funkció.

---

# 14. Dashboard API

## GET /dashboard/manager

Manager dashboard adatok.

### Response

```json
{
  "openWorkOrders": 12,
  "todayAppointments": 5,
  "lowStockItems": 3,
  "monthlyRevenue": 1250000,
  "workOrdersByStatus": [
    { "status": "Open", "count": 4 },
    { "status": "InRepair", "count": 5 }
  ]
}
```

---

## GET /dashboard/mechanic

Szerelő dashboard.

---

## GET /dashboard/receptionist

Recepciós dashboard.

---

# 15. Notifications API

## GET /notifications

Aktuális user értesítései.

---

## PATCH /notifications/{id}/read

Értesítés olvasottnak jelölése.

---

# 16. AI API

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
| GET /work-orders | igen | igen | igen | saját |
| PATCH /work-orders/{id}/status | igen | igen | nem | saját |
| GET /dashboard/manager | igen | igen | nem | nem |
| GET /inventory-items | igen | igen | igen | igen |
| POST /inventory-items | igen | igen | nem | nem |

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
