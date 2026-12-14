# Csapatfelosztás

Karesz viszi a szobákat, Keve a vendégeket és a foglalásokat. A feladatot 5 részben töltjük fel.

| Rész | Karesz | Keve |
|---|---|---|
| 1. Adatbázis | projekt, `RoomType`, `Room`, `DbContext`, első migráció | `Guest`, `Booking`, `Review`, adatmodell-ábra, kezdeti adatok |
| 2. Alapműveletek | szobatípusok és szobák végpontjai | vendégek és foglalások végpontjai, árszámítás |
| 3. Lekérdezések | szabad szobák keresése, szobalista lapozása, foglaltság, átlagos értékelés | foglalások szűrése, vendég- és foglaláslista lapozása, bevétel, legtöbbet foglaló vendégek |
| 4. Szabályok | ütköző foglalás, aktív szoba, kapacitás, központi hibakezelés | állapotváltások, lemondás, értékelések |
| 5. Lezárás | README (indítás, szabályok), `.http` fájl a szobákhoz és kimutatásokhoz | README (végpontok, törlés), `.http` fájl a többihez |

A teszteket és az önértékelést közösen csináljuk.

## Az 1. rész sorrendje

1. Karesz: üres projekt (kész)
2. Karesz: `RoomType`, `Room`, `DbContext`
3. Keve: `Guest`, `Booking`, `Review`, és ezek felvétele a `DbContext`-be
4. Karesz: első migráció
5. Keve: kezdeti adatok és adatmodell-ábra

A 2. résztől párhuzamosan dolgozunk.

## Megbeszéltük

- Munka előtt `git pull`, utána kis commitok.
- Mindenki a saját fiókjából tölti fel a saját részét.
- Csak olyan kódot töltünk fel, ami lefordul.
- Felépítés: Controller → Service → DbContext, az adatok DTO-ban mennek ki.
- Az árak egész forintban vannak (`int`).

## Indítás

.NET 10 kell hozzá.

```
dotnet run --project SzallasFoglalas.Api
```
