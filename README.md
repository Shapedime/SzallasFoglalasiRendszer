# Szállásfoglalási rendszer

Egy kis panzió foglalási rendszerének REST API-ja. ASP.NET Core Web API (.NET 10), Entity Framework Core (Code First) és SQLite.

Készítette: Szabó Károly és Kocsis Keve.

- Adatmodell-ábra: [ADATMODELL.md](ADATMODELL.md)
- Munkamegosztás: [FELOSZTAS.md](FELOSZTAS.md)
- Önértékelés: [ONERTEKELES.md](ONERTEKELES.md)

## Indítás

Kell hozzá a .NET 10 SDK.

1. A repó klónozása:
   ```
   git clone https://github.com/Shapedime/SzallasFoglalasiRendszer.git
   cd SzallasFoglalasiRendszer
   ```
2. Indítás:
   ```
   dotnet run --project SzallasFoglalas.Api
   ```
3. Az API a `http://localhost:5083` címen fut. Ezt böngészőben megnyitva a Swagger felület jelenik meg, ahol minden végpont kipróbálható. Az OpenAPI leírás: `http://localhost:5083/openapi/v1.json`

Induláskor az alkalmazás magától létrehozza az adatbázist (`SzallasFoglalas.Api/szallas.db`) a migrációkkal, és ha üres, feltölti a kezdeti adatokkal: 3 szobatípus, 8 szoba, 5 vendég, 10 foglalás különböző állapotokkal, 4 értékelés.

Ha tiszta adatbázissal szeretnéd újrakezdeni, állítsd le az alkalmazást, töröld a `szallas.db` fájlt, és indítsd újra.

## Kipróbálás

A `SzallasFoglalas.Api/SzallasFoglalas.Api.http` fájlban minden végponthoz van sikeres és hibás kérés is. Visual Studióban, Riderben vagy VS Code-ban (REST Client bővítménnyel) a kérések egyenként futtathatók.

A fájlban lévő azonosítók friss adatbázisra vannak beállítva, ezért a kéréseket érdemes felülről lefelé, sorban futtatni.

### Automata tesztek

A `SzallasFoglalas.Tests` projekt xUnit tesztjei a szobákra és a foglalásra vonatkozó szabályokat ellenőrzik (ütköző foglalás, inaktív szoba, kapacitás, árszámítás, szabad szoba keresés, lapozás, törlés, foglaltság-kimutatás). Minden teszt saját, memóriában lévő SQLite adatbázist kap a kezdeti adatokkal.

```
dotnet test
```

## Üzleti szabályok

A szabályokat a szerver ellenőrzi. Szabálysértés esetén a kérés hibaüzenetet és megfelelő státuszkódot kap.

**Foglalás**
- Egy szobára ugyanarra az időszakra nem lehet két érvényes (nem lemondott) foglalás. Az egyik foglalás távozási napján érkezhet a következő vendég. (409)
- Csak aktív szoba foglalható. (422)
- A vendégek száma nem lehet több, mint a szoba kapacitása. (422)
- A távozás napjának később kell lennie, mint az érkezés napja. (422)
- A foglalás árát a szerver számolja ki: éjszakák száma × a szobatípus éjszakánkénti ára. Módosításkor újraszámolja. Az árat és az állapotot a kliens nem adhatja meg.
- Az állapot csak sorrendben változhat: függő → megerősített → bejelentkezett → kijelentkezett. Kijelentkezni csak bejelentkezés után lehet. (422)
- Lemondani csak az érkezés napja előtt lehet, lezárult (kijelentkezett vagy lemondott) foglalást nem. (422)

**Értékelés**
- Értékelést csak lezárult (kijelentkezett) foglalásra lehet adni. (422)
- Egy foglaláshoz legfeljebb egy értékelés tartozhat. (409)
- A pontszám 1 és 5 között lehet. (400)

**Egyediség és törlés**
- A szobatípus neve, a szobaszám és a vendég e-mail címe egyedi. (409)
- Amihez más adat tartozik, az nem törölhető (409), lásd lent a törlési viselkedést.

**Lekérdezések**
- A lapozott listákban az oldalszám legalább 1, az oldalméret 1 és 50 között lehet. A válasz a találatok teljes számát is tartalmazza (`totalCount`).
- A szűrés, a lapozás és az összesítés az adatbázisban fut.

### Státuszkódok

| Kód | Mikor |
|---|---|
| 200 | sikeres lekérdezés vagy módosítás |
| 201 | sikeres létrehozás |
| 204 | sikeres törlés |
| 400 | hibásan kitöltött adat (pl. hiányzó név, rossz e-mail formátum) |
| 404 | nem létező elem |
| 409 | ütközés (foglalt időszak, már létező név, szám vagy e-mail, nem törölhető elem) |
| 422 | szabálysértés (inaktív szoba, túl sok vendég, rossz állapotváltás) |

A 404-es, 409-es és 422-es hibák formája: `{ "status": 409, "message": "..." }`

## Végpontok

**Szobatípusok** – `/api/roomtypes`

| Módszer | Útvonal | Leírás |
|---|---|---|
| GET | `/api/roomtypes` | az összes szobatípus |
| GET | `/api/roomtypes/{id}` | egy szobatípus |
| POST | `/api/roomtypes` | új szobatípus |
| PUT | `/api/roomtypes/{id}` | szobatípus módosítása |
| DELETE | `/api/roomtypes/{id}` | szobatípus törlése |

**Szobák** – `/api/rooms`

| Módszer | Útvonal | Leírás |
|---|---|---|
| GET | `/api/rooms` | szobák listája. Szűrés: `roomTypeId`, `isActive`. Rendezés: `sortBy` (`number`, `floor`, `price`, `capacity`) és `desc`. Lapozás: `page`, `pageSize`. |
| GET | `/api/rooms/available?checkIn=&checkOut=&guests=` | szabad szobák keresése időszakra és létszámra |
| GET | `/api/rooms/{id}` | egy szoba |
| POST | `/api/rooms` | új szoba |
| PUT | `/api/rooms/{id}` | szoba módosítása (inaktívra állítás is) |
| DELETE | `/api/rooms/{id}` | szoba törlése |

**Kimutatások** – `/api/reports`

| Módszer | Útvonal | Leírás |
|---|---|---|
| GET | `/api/reports/occupancy?from=&to=` | foglaltság szobatípusonként az időszakban |
| GET | `/api/reports/room-ratings` | átlagos értékelés szobánként |
| GET | `/api/reports/revenue?from=&to=` | bevétel az időszakban, havi bontásban (az érkezés napja számít, lemondott foglalás nélkül) |
| GET | `/api/reports/top-guests?limit=` | a legtöbbet foglaló vendégek (alapból 5) |

**Vendégek** – `/api/guests`

| Módszer | Útvonal | Leírás |
|---|---|---|
| GET | `/api/guests` | vendégek listája. Rendezés: `sortBy` (`name`, `email`, `registered`) és `desc`. Lapozás: `page`, `pageSize`. |
| GET | `/api/guests/{id}` | egy vendég |
| POST | `/api/guests` | új vendég |
| PUT | `/api/guests/{id}` | vendég módosítása |
| DELETE | `/api/guests/{id}` | vendég törlése |

**Foglalások** – `/api/bookings`

| Módszer | Útvonal | Leírás |
|---|---|---|
| GET | `/api/bookings` | foglalások listája. Szűrés: `from`, `to`, `status`, `guestId`. Rendezés: `sortBy` (`checkin`, `price`, `created`) és `desc`. Lapozás: `page`, `pageSize`. |
| GET | `/api/bookings/{id}` | egy foglalás |
| POST | `/api/bookings` | új foglalás (függő állapotban, számolt árral) |
| PUT | `/api/bookings/{id}` | foglalás módosítása (lezárult foglalás nem módosítható) |
| DELETE | `/api/bookings/{id}` | foglalás törlése |
| POST | `/api/bookings/{id}/confirm` | megerősítés |
| POST | `/api/bookings/{id}/checkin` | bejelentkezés |
| POST | `/api/bookings/{id}/checkout` | kijelentkezés |
| POST | `/api/bookings/{id}/cancel` | lemondás |

**Értékelések** – `/api/reviews`

| Módszer | Útvonal | Leírás |
|---|---|---|
| GET | `/api/reviews` | értékelések listája (alapból a legújabb elöl). Szűrés: `roomId`. Rendezés: `sortBy` (`created`, `rating`) és `desc`. Lapozás: `page`, `pageSize`. |
| GET | `/api/reviews/{id}` | egy értékelés |
| POST | `/api/reviews` | új értékelés kijelentkezett foglalásra |

## Törlési viselkedés

Amihez más adat tartozik, azt nem lehet törölni, a válasz 409.

| Mit törlünk | Mikor nem törölhető |
|---|---|
| szobatípus | tartozik hozzá szoba |
| szoba | van hozzá foglalás (helyette inaktívra állítható) |
| vendég | van foglalása |
| foglalás | van hozzá értékelés |

Értékelést törölni nem lehet, nincs hozzá végpont.

**Indoklás:** a régi foglalásoknak és a kimutatásoknak (bevétel, foglaltság, átlagos értékelés, legtöbbet foglaló vendégek) meg kell maradniuk. Ha egy szülő törlésével a hozzá tartozó adatok is törlődnének, a múltbeli számok megváltoznának. Ezért az adatbázisban a kapcsolatok is `Restrict` törlésűek. Az értékelés nélküli foglalás törölhető (pl. tévesen rögzített foglalás); a rendes visszamondásra a lemondás való, ami megőrzi a foglalást.

## Felhasznált források

- Microsoft Learn: ASP.NET Core Web API vezérlőkkel – https://learn.microsoft.com/aspnet/core/web-api/
- Microsoft Learn: Entity Framework Core (Code First, migrációk, kapcsolatok, indexek, CHECK megszorítások) – https://learn.microsoft.com/ef/core/
- Microsoft Learn: az EF Core SQLite szolgáltató és korlátai – https://learn.microsoft.com/ef/core/providers/sqlite/limitations
- Microsoft Learn: köztes réteg (middleware) írása – https://learn.microsoft.com/aspnet/core/fundamentals/middleware/write
- Microsoft Learn: modellellenőrzés (DataAnnotations) – https://learn.microsoft.com/aspnet/core/mvc/models/validation
- Microsoft Learn: .http fájlok – https://learn.microsoft.com/aspnet/core/test/http-files
- Microsoft Learn: tesztelés SQLite memóriabeli adatbázissal – https://learn.microsoft.com/ef/core/testing/testing-without-the-database
- xUnit dokumentáció – https://xunit.net/
- Mermaid ER-diagram (adatmodell-ábra) – https://mermaid.js.org/syntax/entityRelationshipDiagram.html

A fejlesztés során némi AI-segítséget is igénybe vettünk.
