# PanzioProject

## A projektről

A PanzioProject egy kisebb panzió szállásfoglalási rendszerének háttéralkalmazása. A projekt ASP.NET Core Web API segítségével készült, és lehetőséget biztosít a szobák, szobatípusok, vendégek, foglalások és értékelések kezelésére.

Az API REST elvek alapján működik, az adatokat SQLite adatbázisban tárolja, az adatbázis kezelését pedig az Entity Framework Core végzi.

## Felhasznált technológiák

- C# 
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger / OpenAPI
- Git

## Főbb funkciók

- Szobatípusok létrehozása, lekérdezése, módosítása és törlése.
- Szobák kezelése és szűrése emelet, illetve szobatípus alapján.
- Vendégek regisztrálása és adatainak kezelése.
- Foglalások létrehozása, módosítása és lemondása.
- Szabad szobák keresése megadott időszak és létszám alapján.
- Foglalások állapotának kezelése.
- Vendégértékelések rögzítése és lekérdezése.
- Statisztikák és kimutatások készítése.

## Adatbázis

A rendszer öt fő táblát használ:

| Tábla | Leírás |
|---|---|
| RoomType | Szobatípusok és árak |
| Room | A panzió szobái |
| Guest | Regisztrált vendégek |
| Booking | Szobafoglalások |
| Review | Foglalásokhoz tartozó értékelések |

Az adatbázis létrehozása Entity Framework Core Code First megközelítéssel, migrációk segítségével történik.

A projekt indulásakor automatikusan lefutnak az adatbázis-migrációk, valamint betöltődnek a kezdeti tesztadatok.

A kezdeti adatok között 3 szobatípus, 8 szoba, 5 vendég, 10 foglalás és 3 értékelés található.

## Üzleti szabályok

A rendszer az alábbi szabályokat ellenőrzi:

- Egy szoba ugyanarra az időszakra nem foglalható le többször.
- Csak aktív szobára lehet foglalást létrehozni.
- A vendégek száma nem haladhatja meg a szoba kapacitását.
- A foglalás ára az éjszakák száma és a szoba éjszakánkénti ára alapján automatikusan számolódik.
- A foglalások állapota csak meghatározott sorrendben változhat.
- Foglalást csak az érkezés napja előtt lehet lemondani.
- Értékelés csak kijelentkezett foglaláshoz adható.
- Egy foglaláshoz legfeljebb egy értékelés tartozhat.

## API végpontok

Az API az alábbi fő végpontcsoportokat tartalmazza.

| Végpont | Funkció |
|---|---|
| `/api/RoomType` | Szobatípusok kezelése |
| `/api/Room` | Szobák kezelése |
| `/api/Guest` | Vendégek kezelése |
| `/api/Booking` | Foglalások kezelése |
| `/api/Review` | Értékelések kezelése |
| `/api/Reports` | Statisztikai kimutatások |

### Fontosabb lekérdezések

**Szobák:**
- `GET /api/Room/active` – Aktív szobák listázása.
- `GET /api/Room/by-floor/{floor}` – Szobák keresése emelet alapján.
- `GET /api/Room/by-room-type/{roomTypeId}` – Szobák keresése szobatípus alapján.

**Foglalások:**
- `GET /api/Booking` – Foglalások listázása szűréssel és lapozással.
- `GET /api/Booking/available-rooms` – Szabad szobák keresése.
- `POST /api/Booking` – Új foglalás létrehozása.
- `PATCH /api/Booking/{id}/status` – Foglalás állapotának módosítása.
- `POST /api/Booking/{id}/cancel` – Foglalás lemondása.

**Kimutatások:**
- `GET /api/Reports/total-revenue` – Bevételi kimutatás.
- `GET /api/Reports/occupancy` – Foglaltsági kimutatás.
- `GET /api/Reports/average-rating` – Átlagos értékelés.
- `GET /api/Reports/most-active-guests` – Legaktívabb vendégek listája.

A végpontok a megfelelő HTTP metódusokkal (GET, POST, PUT, PATCH, DELETE) használhatók.

## A projekt indítása

### Előfeltételek

- .NET 10 SDK
- Git

### 1. A projekt letöltése

```bash
git clone https://github.com/csabi28619/PanzioProject.git
```

### 2. A projekt könyvtárának megnyitása

```bash
cd PanzioProject/PanzioProject
```

### 3. A függőségek visszaállítása

```bash
dotnet restore
```

### 4. Az alkalmazás elindítása

```bash
dotnet run --launch-profile http
```

Az alkalmazás alapértelmezett HTTP címe:

`http://localhost:5014`

### 5. Swagger megnyitása

Az API végpontjai a Swagger felületén keresztül is kipróbálhatók:

`http://localhost:5014/swagger`

A Swagger segítségével megtekinthetők és tesztelhetők az elérhető API végpontok.

## Adatbázis

Az alkalmazás SQLite adatbázist használ, amelynek neve:

`pensionbooking.db`

Az adatbázis automatikusan létrejön és frissül az alkalmazás első indításakor a meglévő migrációk alapján.

## A projekt összetettebb fejlesztési feladatai

### 1. csapattag:
(Kis Csaba)

Az én feladatom a panzió működéséhez szükséges alapvető funkciók és adatok kialakítása volt. Elkészítettem a szobatípusok, a szobák és a vendégek kezeléséhez szükséges CRUD-okat, vagyis ezek létrehozását, lekérdezését, módosítását és törlését. A fejlesztés során fontos volt az adatok közötti kapcsolatok megfelelő kialakítása, valamint az adatok helyességének ellenőrzése. Számomra a controller-ek és a táblák közötti kapcsolatok sokasága okozott nehezebb feladatot.

### 2. csapattag:
(Zsupos Máté)

Az én feladatom a foglalásokhoz kapcsolódó összetettebb üzleti logika megírása. Elkészítettem a foglalások kezelését, valamint a foglalási szabályokat, például annak ellenőrzését, hogy egy szoba az adott időszakban valóban szabad-e, aktív-e, és rendelkezik-e megfelelő kapacitással. Megvalósítottam az ár kiszámítását az éjszakák száma és a szoba ára alapján, továbbá a foglalások státuszkezelését és lemondását. Emellett kialakítottam az értékelések kezelését, a szabad szobák keresését, a foglalások szűrését, rendezését és lapozását. A kimutatások elkészítése is nehezebb feladat volt, amelyek segítségével a rendszer bevételi, foglaltsági és értékelési adatokat tud megjeleníteni.

---

**Készítette:** Rotációs kapák
