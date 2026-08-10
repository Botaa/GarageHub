# GarageHub - Project Documentation

## 1. Projekt rövid leírása

A **GarageHub** egy modern, webes autószerviz-menedzsment rendszer, amely autószervizek napi működését támogatja.

A rendszer célja, hogy egy szerviz egy helyen tudja kezelni:

- ügyfeleit,
- járműveit,
- időpontfoglalásait,
- munkalapjait,
- szerelőit,
- alkatrész- és raktárkészletét,
- számláit / ajánlatait,
- értesítéseit,
- riportjait,
- AI-alapú szövegelemzéseit.

Ez a projekt nem csak egy egyszerű CRUD alkalmazás. A cél az, hogy egy olyan portfólióprojekt készüljön, amely valós üzleti logikát, backend architektúrát, frontend struktúrát, tesztelést, Docker-alapú futtatást, cloud deploymentet és AI-integrációt is tartalmaz.

---

## 2. Projekt célja tanulási szempontból

A GarageHub célja, hogy fejlesztés közben megtanuld és gyakorold a következőket:

### Backend

- ASP.NET Core Web API
- C# modern nyelvi elemek
- Entity Framework Core
- PostgreSQL
- JWT authentication
- Role-based authorization
- Clean Architecture
- CQRS alapok
- Validation
- Exception handling
- Logging
- Redis cache
- Hangfire background jobs
- SignalR realtime kommunikáció
- Unit és integration tesztek
- Docker
- Azure deployment
- CI/CD GitHub Actions-szel
- AI integráció OpenAI / Azure AI segítségével

### Frontend

- React
- TypeScript
- Vite
- React Router
- TanStack Query
- React Hook Form
- Zod validation
- Tailwind CSS vagy MUI
- JWT token kezelés
- Protected routes
- API kommunikáció
- Dashboard építés
- Formok, táblázatok, szűrések
- Komponensstruktúra

---

## 3. Célfelhasználók

### Admin

Teljes rendszerhozzáféréssel rendelkezik.

Fő feladatai:

- felhasználók kezelése,
- szerepkörök kezelése,
- rendszerbeállítások,
- minden modul elérése.

### Manager

A szerviz működését felügyeli.

Fő feladatai:

- riportok megtekintése,
- munkalapok ellenőrzése,
- szerelők teljesítményének követése,
- készlet és bevétel figyelése.

### Receptionist

Ügyfélkapcsolati és időpontfoglalási feladatokat végez.

Fő feladatai:

- ügyfelek kezelése,
- járművek rögzítése,
- időpontok létrehozása,
- munkalapok indítása,
- ügyfelek értesítése.

### Mechanic

A szerelő a javítási folyamatban vesz részt.

Fő feladatai:

- saját munkalapok megtekintése,
- diagnózis rögzítése,
- elvégzett munka dokumentálása,
- alkatrészek felhasználása,
- munkalap státuszának frissítése.

### Accountant / Billing user

Számlázással és pénzügyi dokumentumokkal foglalkozik.

Fő feladatai:

- ajánlatok megtekintése,
- számla előkészítése,
- fizetési státuszok kezelése.

---

## 4. Fő modulok

## 4.1 Authentication & Users

A rendszerbe csak regisztrált felhasználók léphetnek be.

Funkciók:

- regisztráció admin által,
- bejelentkezés,
- JWT token kiadás,
- refresh token,
- kijelentkezés,
- szerepkörök,
- jelszó hash-elés.

---

## 4.2 Customer Module

Az ügyfelek kezelésére szolgál.

Adatok:

- név,
- email,
- telefonszám,
- cím,
- megjegyzés,
- létrehozás dátuma.

Funkciók:

- ügyfél létrehozása,
- ügyfél módosítása,
- ügyfél törlése / archiválása,
- keresés név, email vagy telefonszám alapján,
- ügyfélhez tartozó autók listázása,
- ügyfélhez tartozó munkalapok listázása.

---

## 4.3 Vehicle Module

Az ügyfelekhez tartozó járművek kezelésére szolgál.

Adatok:

- rendszám,
- VIN,
- márka,
- modell,
- évjárat,
- kilométeróra állás,
- üzemanyag típusa,
- motor kód / motor típus,
- megjegyzés.

Funkciók:

- jármű létrehozása,
- jármű hozzárendelése ügyfélhez,
- jármű szerviztörténetének megtekintése,
- rendszám szerinti keresés,
- VIN szerinti keresés.

Business rule:

- egy rendszám csak egyszer szerepelhet aktív járműként,
- egy járműnek pontosan egy aktuális tulajdonosa van,
- a kilométeróra állás nem lehet kisebb, mint egy korábbi munkalapon rögzített érték.

---

## 4.4 Appointment Module

Időpontfoglalások kezelése.

Adatok:

- ügyfél,
- jármű,
- tervezett kezdés,
- becsült időtartam,
- probléma leírása,
- státusz,
- megjegyzés.

Státuszok:

- Requested
- Confirmed
- Cancelled
- Completed

Funkciók:

- időpont létrehozása,
- időpont módosítása,
- időpont lemondása,
- időpontból munkalap indítása,
- napi/heti naptárnézet.

---

## 4.5 Work Order Module

Ez a rendszer központi modulja.

A munkalap írja le, hogy egy járművön milyen javítási vagy karbantartási munka történt.

Adatok:

- munkalap azonosító,
- ügyfél,
- jármű,
- bejelentett hiba,
- diagnózis,
- elvégzett munka,
- státusz,
- szerelő,
- munkaidő,
- munkadíj,
- felhasznált alkatrészek,
- végösszeg,
- létrehozás dátuma,
- lezárás dátuma.

Státuszok:

- Draft
- Open
- WaitingForParts
- InRepair
- ReadyForPickup
- Closed
- Cancelled

Business rules:

- lezárt munkalapot csak Admin vagy Manager módosíthat,
- Closed státuszba csak akkor kerülhet, ha van legalább egy elvégzett munkaleírás,
- alkatrész felhasználása csökkenti a készletet,
- státuszváltás audit logot hoz létre,
- ReadyForPickup státusznál értesítés küldhető az ügyfélnek.

---

## 4.6 Inventory Module

Alkatrészek és készlet kezelése.

Adatok:

- alkatrész neve,
- cikkszám,
- kategória,
- beszállító,
- beszerzési ár,
- eladási ár,
- aktuális készlet,
- minimum készlet,
- lokáció a raktárban.

Funkciók:

- alkatrész létrehozása,
- készlet módosítása,
- készletmozgások naplózása,
- alacsony készlet figyelése,
- alkatrész hozzárendelése munkalaphoz.

---

## 4.7 Invoice / Quote Module

A rendszer kezdetben egyszerű belső ajánlatokat és számlaszerű dokumentumokat generál.

Nem cél első verzióban NAV integráció.

Funkciók:

- munkalapból ajánlat generálása,
- munkalapból számlaszerű összesítő generálása,
- PDF export,
- fizetési státusz kezelése.

Státuszok:

- Draft
- Issued
- Paid
- Cancelled

---

## 4.8 Notification Module

Értesítések kezelése.

Típusok:

- email,
- in-app notification,
- SMS mock később.

Példák:

- időpont emlékeztető,
- alacsony készlet,
- autó elkészült,
- számla elkészült,
- éves szervizemlékeztető.

---

## 4.9 Dashboard & Reports

Dashboard különböző szerepköröknek.

Manager dashboard:

- nyitott munkalapok száma,
- mai időpontok,
- alacsony készletű alkatrészek,
- havi bevétel,
- szerelőnkénti munkalapszám.

Mechanic dashboard:

- saját aktív munkalapok,
- következő feladatok,
- WaitingForParts státuszú munkák.

Receptionist dashboard:

- mai időpontok,
- elkészült autók,
- ügyfélértesítések.

---

## 4.10 AI Module

Az AI funkciók későbbi fázisban kerülnek be.

### AI hibaleírás elemzés

Input:

```text
Hidegen nehezen indul, néha rángat, és világít a check engine.
```

Output:

```text
Kategória: motor / gyújtás / üzemanyagellátás
Prioritás: magas
Javasolt vizsgálatok: diagnosztika, gyertyák, injektor, akkumulátor
Becsült idő: 1.5-2 óra
```

### AI ügyfélbarát összefoglaló

Szerelő nyers jegyzete:

```text
olajcsere, szuro csere, elso fekbetet, bal hatso lampa csati javitva
```

AI által generált szöveg:

```text
Az autón motorolaj- és olajszűrőcsere történt, cserélve lettek az első fékbetétek, valamint javításra került a bal hátsó lámpa csatlakozója.
```

### AI kereső

Példa kérdések:

- Mutasd az összes fékjavítással kapcsolatos munkalapot.
- Melyik autó volt legtöbbször szervizben?
- Melyik alkatrész fogyott a legtöbbet az elmúlt 3 hónapban?

---

## 5. Frontend célok

A frontend React + TypeScript alapú lesz.

Fő oldalak:

- Login
- Dashboard
- Customers
- Customer details
- Vehicles
- Vehicle details
- Appointments calendar
- Work orders list
- Work order details
- Inventory
- Invoices
- Reports
- Settings

Frontend technológiák:

- React
- TypeScript
- Vite
- React Router
- TanStack Query
- React Hook Form
- Zod
- Tailwind CSS vagy MUI
- Axios / Fetch wrapper

---

## 6. Nem funkcionális követelmények

### Biztonság

- JWT alapú authentication
- Refresh token rotation
- Role-based authorization
- Jelszavak hash-elése
- Érzékeny adatok nem kerülhetnek logba

### Teljesítmény

- Pagination minden listázó endpointon
- Indexek fontos keresési mezőkön
- Redis cache dashboardhoz és gyakran használt listákhoz

### Karbantarthatóság

- Clean Architecture
- Tesztelhető service réteg
- Dokumentált döntések
- ADR fájlok

### Deployolhatóság

- Docker Compose helyi futtatáshoz
- Azure App Service production-like deployhoz
- GitHub Actions build és teszt pipeline

---

## 7. Projekt végső célja

A projekt végén legyen egy olyan GitHub repository, amely:

- bemutatja a modern .NET backend tudást,
- tartalmaz egy működő React frontendet,
- Dockerrel elindítható,
- dokumentált,
- tesztelt,
- felhőbe deployolható,
- AI-integrációt is tartalmaz,
- interjún magabiztosan bemutatható.
