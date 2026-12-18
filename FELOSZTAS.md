# Csapatfelosztás

Karesz viszi a szobákat, Keve a vendégeket és a foglalásokat.
Az idő miatt a hátralévő munkát 3 nagyobb feltöltésben csináljuk. Határidő: péntek.

| Feltöltés                    | Karesz                                                                                                                                          | Keve                                                                                                                                                         |
| ---------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 1. Adatbázis (kész)          | projekt, `RoomType`, `Room`, `DbContext`, első migráció                                                                                         | `Guest`, `Booking`, `Review`                                                                                                                                 |
| 2. Végpontok és lekérdezések | szobatípusok és szobák végpontjai, szabad szobák keresése, szobalista lapozása, foglaltság és átlagos értékelés kimutatás, központi hibakezelés | kezdeti adatok, adatmodell-ábra, vendégek és foglalások végpontjai, árszámítás, foglalások szűrése, lapozás, bevétel és legtöbbet foglaló vendégek kimutatás |
| 3. Szabályok                 | foglaláskor: ütköző foglalás, aktív szoba, kapacitás                                                                                            | állapotváltások, lemondás, értékelések végpontjai és szabályai                                                                                               |
| 4. Lezárás                   | README (indítás, szabályok), `.http` fájl a szobákhoz és kimutatásokhoz                                                                         | README (végpontok, törlés), `.http` fájl a többihez                                                                                                          |

A 2. feltöltéstől párhuzamosan dolgozunk. A teszteket és az önértékelést közösen csináljuk.

## Amit a 2. feltöltésben Karesz már megcsinál, és Keve is használ

- `Dtos/PagedResult.cs`: lapozott listákhoz (`Items`, `TotalCount`, `Page`, `PageSize`).
- `Exceptions` mappa: a service-ben elég dobni egyet, a hibakezelő átírja státuszkódra.
  - `NotFoundException` → 404 (nincs ilyen elem)
  - `ConflictException` → 409 (ütközés, pl. foglalt e-mail, foglalt időszak)
  - `BusinessRuleException` → 422 (szabálysértés, pl. rossz állapotváltás)
- `Controllers/ReportsController.cs` és `Services/ReportService.cs`: a saját kimutatásaidat ide tedd a fájl végére.
- Az enumok (pl. `BookingStatus`) szövegként mennek a JSON-ban.

## Megbeszéltük

- Munka előtt `git pull`.
- Mindenki a saját fiókjából tölti fel a saját részét. `git push --force`-ot nem használunk.
- Csak olyan kódot töltünk fel, ami lefordul.
- Felépítés: Controller → Service → DbContext, az adatok DTO-ban mennek ki.
- Az árak egész forintban vannak (`int`).
- Törlés: amihez tartozik más adat (szobához foglalás, típushoz szoba), azt nem lehet törölni, 409-et ad. A szobát ilyenkor inaktívra lehet állítani.

## Indítás

.NET 10 kell hozzá. Az adatbázis induláskor magától létrejön.

```
dotnet run --project SzallasFoglalas.Api
```
