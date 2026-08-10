# GarageHub - Database Documentation

## 1. Adatbázis célja

A GarageHub PostgreSQL adatbázist használ.

Az adatmodell célja, hogy támogassa:

- ügyfelek kezelését,
- járművek kezelését,
- időpontfoglalásokat,
- munkalapokat,
- alkatrész- és raktárkezelést,
- számlaszerű dokumentumokat,
- felhasználókat és szerepköröket,
- értesítéseket,
- audit logot.

---

## 2. Fő entitások

```text
User
Role
Customer
Vehicle
Appointment
WorkOrder
WorkOrderItem
InventoryItem
Supplier
StockMovement
Invoice
InvoiceItem
Notification
AuditLog
RefreshToken
```

---

## 3. Egyszerű ER áttekintés

```text
Customer 1 --- N Vehicle
Customer 1 --- N Appointment
Vehicle  1 --- N Appointment
Vehicle  1 --- N WorkOrder
Customer 1 --- N WorkOrder
User     1 --- N WorkOrder as Mechanic
WorkOrder 1 --- N WorkOrderItem
InventoryItem 1 --- N WorkOrderItem
Supplier 1 --- N InventoryItem
InventoryItem 1 --- N StockMovement
WorkOrder 1 --- 0..1 Invoice
Invoice 1 --- N InvoiceItem
User 1 --- N RefreshToken
User 1 --- N AuditLog
User 1 --- N Notification
```

---

## 4. Táblák részletesen

# 4.1 Users

Felhasználók tárolása.

| Oszlop | Típus | Megjegyzés |
|---|---|---|
| Id | uuid | Primary key |
| Email | varchar(255) | Unique, required |
| PasswordHash | text | Required |
| FirstName | varchar(100) | Required |
| LastName | varchar(100) | Required |
| Role | varchar(50) | Required |
| IsActive | boolean | Default true |
| CreatedAt | timestamp | UTC |
| UpdatedAt | timestamp | UTC nullable |

Indexek:

- unique index: Email
- index: Role

---

# 4.2 RefreshTokens

| Oszlop | Típus | Megjegyzés |
|---|---|---|
| Id | uuid | Primary key |
| UserId | uuid | FK Users |
| TokenHash | text | Required |
| ExpiresAt | timestamp | Required |
| RevokedAt | timestamp | Nullable |
| CreatedAt | timestamp | UTC |

Business rule:

- refresh token nem tárolódik plain textként.

---

# 4.3 Customers

| Oszlop | Típus | Megjegyzés |
|---|---|---|
| Id | uuid | Primary key |
| FirstName | varchar(100) | Required |
| LastName | varchar(100) | Required |
| Email | varchar(255) | Nullable |
| PhoneNumber | varchar(50) | Required |
| AddressLine | varchar(255) | Nullable |
| City | varchar(100) | Nullable |
| PostalCode | varchar(20) | Nullable |
| Notes | text | Nullable |
| IsArchived | boolean | Default false |
| CreatedAt | timestamp | UTC |
| UpdatedAt | timestamp | UTC nullable |

Indexek:

- index: LastName
- index: PhoneNumber
- index: Email

---

# 4.4 Vehicles

| Oszlop | Típus | Megjegyzés |
|---|---|---|
| Id | uuid | Primary key |
| CustomerId | uuid | FK Customers |
| LicensePlate | varchar(20) | Required |
| Vin | varchar(50) | Nullable |
| Make | varchar(100) | Required |
| Model | varchar(100) | Required |
| Year | int | Nullable |
| Mileage | int | Required |
| FuelType | varchar(50) | Nullable |
| EngineCode | varchar(100) | Nullable |
| Notes | text | Nullable |
| IsArchived | boolean | Default false |
| CreatedAt | timestamp | UTC |
| UpdatedAt | timestamp | UTC nullable |

Indexek:

- unique index: LicensePlate, ahol IsArchived = false
- index: Vin
- index: CustomerId

Business rules:

- Mileage nem lehet negatív.
- LicensePlate kötelező.
- Egy aktív rendszám csak egyszer szerepelhet.

---

# 4.5 Appointments

| Oszlop | Típus | Megjegyzés |
|---|---|---|
| Id | uuid | Primary key |
| CustomerId | uuid | FK Customers |
| VehicleId | uuid | FK Vehicles |
| ScheduledStart | timestamp | Required |
| EstimatedDurationMinutes | int | Required |
| ProblemDescription | text | Required |
| Status | varchar(50) | Required |
| Notes | text | Nullable |
| CreatedByUserId | uuid | FK Users |
| CreatedAt | timestamp | UTC |
| UpdatedAt | timestamp | UTC nullable |

Státuszok:

- Requested
- Confirmed
- Cancelled
- Completed

Indexek:

- index: ScheduledStart
- index: Status
- index: CustomerId
- index: VehicleId

---

# 4.6 WorkOrders

| Oszlop | Típus | Megjegyzés |
|---|---|---|
| Id | uuid | Primary key |
| WorkOrderNumber | varchar(50) | Unique |
| CustomerId | uuid | FK Customers |
| VehicleId | uuid | FK Vehicles |
| AppointmentId | uuid | FK Appointments nullable |
| AssignedMechanicId | uuid | FK Users nullable |
| ReportedIssue | text | Required |
| Diagnosis | text | Nullable |
| WorkPerformed | text | Nullable |
| Status | varchar(50) | Required |
| MileageAtService | int | Nullable |
| LaborHours | numeric(8,2) | Default 0 |
| LaborRate | numeric(12,2) | Default 0 |
| LaborTotal | numeric(12,2) | Computed or stored |
| PartsTotal | numeric(12,2) | Default 0 |
| TotalAmount | numeric(12,2) | Default 0 |
| CreatedAt | timestamp | UTC |
| ClosedAt | timestamp | Nullable |
| UpdatedAt | timestamp | Nullable |

Státuszok:

- Draft
- Open
- WaitingForParts
- InRepair
- ReadyForPickup
- Closed
- Cancelled

Indexek:

- unique index: WorkOrderNumber
- index: Status
- index: CustomerId
- index: VehicleId
- index: AssignedMechanicId
- index: CreatedAt

Business rules:

- Closed munkalap normál módon nem módosítható.
- Closed státusznál ClosedAt kötelező.
- LaborHours nem lehet negatív.
- LaborRate nem lehet negatív.

---

# 4.7 WorkOrderItems

Felhasznált alkatrészek és egyéb munkalap tételek.

| Oszlop | Típus | Megjegyzés |
|---|---|---|
| Id | uuid | Primary key |
| WorkOrderId | uuid | FK WorkOrders |
| InventoryItemId | uuid | FK InventoryItems nullable |
| Description | varchar(255) | Required |
| Quantity | numeric(10,2) | Required |
| UnitPrice | numeric(12,2) | Required |
| TotalPrice | numeric(12,2) | Required |
| CreatedAt | timestamp | UTC |

Indexek:

- index: WorkOrderId
- index: InventoryItemId

Business rules:

- Quantity nagyobb mint 0.
- UnitPrice nem lehet negatív.
- InventoryItem használata esetén készlet csökken.

---

# 4.8 Suppliers

| Oszlop | Típus | Megjegyzés |
|---|---|---|
| Id | uuid | Primary key |
| Name | varchar(200) | Required |
| Email | varchar(255) | Nullable |
| PhoneNumber | varchar(50) | Nullable |
| Address | varchar(255) | Nullable |
| Notes | text | Nullable |
| CreatedAt | timestamp | UTC |

Indexek:

- index: Name

---

# 4.9 InventoryItems

| Oszlop | Típus | Megjegyzés |
|---|---|---|
| Id | uuid | Primary key |
| SupplierId | uuid | FK Suppliers nullable |
| Name | varchar(200) | Required |
| PartNumber | varchar(100) | Nullable |
| Category | varchar(100) | Nullable |
| PurchasePrice | numeric(12,2) | Required |
| SellingPrice | numeric(12,2) | Required |
| QuantityOnHand | numeric(10,2) | Required |
| MinimumQuantity | numeric(10,2) | Required |
| Location | varchar(100) | Nullable |
| CreatedAt | timestamp | UTC |
| UpdatedAt | timestamp | Nullable |

Indexek:

- index: Name
- index: PartNumber
- index: SupplierId
- index: QuantityOnHand

Business rules:

- SellingPrice általában legyen nagyobb vagy egyenlő PurchasePrice-nál.
- QuantityOnHand nem lehet negatív.
- MinimumQuantity nem lehet negatív.

---

# 4.10 StockMovements

Készletmozgások naplózása.

| Oszlop | Típus | Megjegyzés |
|---|---|---|
| Id | uuid | Primary key |
| InventoryItemId | uuid | FK InventoryItems |
| WorkOrderId | uuid | FK WorkOrders nullable |
| Type | varchar(50) | Required |
| Quantity | numeric(10,2) | Required |
| Reason | text | Nullable |
| CreatedByUserId | uuid | FK Users |
| CreatedAt | timestamp | UTC |

Típusok:

- Purchase
- Usage
- Correction
- Return

Indexek:

- index: InventoryItemId
- index: WorkOrderId
- index: CreatedAt

---

# 4.11 Invoices

| Oszlop | Típus | Megjegyzés |
|---|---|---|
| Id | uuid | Primary key |
| InvoiceNumber | varchar(50) | Unique |
| WorkOrderId | uuid | FK WorkOrders |
| CustomerId | uuid | FK Customers |
| Status | varchar(50) | Required |
| NetAmount | numeric(12,2) | Required |
| VatRate | numeric(5,2) | Required |
| VatAmount | numeric(12,2) | Required |
| GrossAmount | numeric(12,2) | Required |
| IssuedAt | timestamp | Nullable |
| PaidAt | timestamp | Nullable |
| CreatedAt | timestamp | UTC |

Státuszok:

- Draft
- Issued
- Paid
- Cancelled

Indexek:

- unique index: InvoiceNumber
- index: WorkOrderId
- index: CustomerId
- index: Status

---

# 4.12 InvoiceItems

| Oszlop | Típus | Megjegyzés |
|---|---|---|
| Id | uuid | Primary key |
| InvoiceId | uuid | FK Invoices |
| Description | varchar(255) | Required |
| Quantity | numeric(10,2) | Required |
| UnitPrice | numeric(12,2) | Required |
| NetAmount | numeric(12,2) | Required |
| VatAmount | numeric(12,2) | Required |
| GrossAmount | numeric(12,2) | Required |

---

# 4.13 Notifications

| Oszlop | Típus | Megjegyzés |
|---|---|---|
| Id | uuid | Primary key |
| UserId | uuid | FK Users nullable |
| CustomerId | uuid | FK Customers nullable |
| Type | varchar(50) | Required |
| Title | varchar(200) | Required |
| Message | text | Required |
| IsRead | boolean | Default false |
| CreatedAt | timestamp | UTC |
| ReadAt | timestamp | Nullable |

Típusok:

- Email
- InApp
- SmsMock

---

# 4.14 AuditLogs

| Oszlop | Típus | Megjegyzés |
|---|---|---|
| Id | uuid | Primary key |
| UserId | uuid | FK Users nullable |
| EntityName | varchar(100) | Required |
| EntityId | uuid | Required |
| Action | varchar(100) | Required |
| OldValues | jsonb | Nullable |
| NewValues | jsonb | Nullable |
| CreatedAt | timestamp | UTC |

Indexek:

- index: EntityName, EntityId
- index: UserId
- index: CreatedAt

Példa:

```json
{
  "entityName": "WorkOrder",
  "entityId": "...",
  "action": "StatusChanged",
  "oldValues": { "status": "InRepair" },
  "newValues": { "status": "ReadyForPickup" }
}
```

---

## 5. Soft delete vs hard delete

Javaslat:

- Customer: soft delete / archive
- Vehicle: soft delete / archive
- WorkOrder: ne töröljük, csak Cancelled státusz
- Invoice: ne töröljük, csak Cancelled státusz
- InventoryItem: archive, ha már használták

---

## 6. Concurrency

Inventory és WorkOrder esetén fontos az ütközések kezelése.

Javasolt mező:

```text
RowVersion bytea / xmin alapú PostgreSQL concurrency
```

EF Core-ban lehet optimistic concurrencyt használni.

Példa probléma:

- két szerelő egyszerre használna fel ugyanabból az alkatrészből,
- közben nincs elég készlet.

Megoldás:

- tranzakció,
- concurrency check,
- készlet újraellenőrzés mentés előtt.

---

## 7. Indexelési stratégia

Fontos indexek:

- Customers: LastName, Email, PhoneNumber
- Vehicles: LicensePlate, Vin, CustomerId
- WorkOrders: Status, VehicleId, CustomerId, AssignedMechanicId, CreatedAt
- InventoryItems: Name, PartNumber, SupplierId
- StockMovements: InventoryItemId, CreatedAt
- AuditLogs: EntityName + EntityId, CreatedAt

---

## 8. Pénzügyi mezők kezelése

Pénzhez ne használj float/double típust.

Használj:

```text
numeric(12,2)
```

vagy C# oldalon:

```csharp
decimal
```

---

## 9. Dátumok kezelése

Minden dátum UTC-ben tárolódjon.

Frontend jelenítse meg lokális időzónában.

Javasolt mezők:

- CreatedAt
- UpdatedAt
- ClosedAt
- ScheduledStart
- IssuedAt
- PaidAt

---

## 10. Seed data

Fejlesztéshez legyen seed adat:

- 4 user különböző role-okkal,
- 10 customer,
- 15 vehicle,
- 10 appointment,
- 10 work order,
- 20 inventory item,
- 3 supplier.

---

## 11. Migration szabályok

- Minden schema változás migrationnel történjen.
- Migration neve legyen beszédes.

Példák:

```text
AddCustomersTable
AddVehiclesTable
AddWorkOrdersTable
AddInventoryModule
```

---

## 12. Későbbi bővítési lehetőségek

- Több telephely támogatása
- Több szerviz / tenant támogatása
- Online ügyfélportál
- Fizetési integráció
- NAV integráció
- Részletes riport modul
- RAG alapú AI kereső munkalapokban
