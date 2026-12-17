# Önértékelés

## Karesz

Az én részem a projekt alapja (a projekt létrehozása, a `RoomType` és a `Room` modell, a `DbContext` és az első migráció), a szobatípusok és a szobák végpontjai, a szabad szobák keresése, a szobalista lapozása, a foglaltság és az átlagos értékelés kimutatás, a központi hibakezelés, a foglaláskori szabályok (ütközés, aktív szoba, kapacitás), a README egy része, a `.http` fájl egy része és az automata tesztek voltak.

**Mi sikerült?**
Szerintem jól sikerült, hogy a megszorítások nem csak a kódban vannak meg, hanem az adatbázisban is: a kapacitásra, az árra és a dátumokra CHECK megszorítás van, a nevekre és a szobaszámra egyedi index. Ezt úgy ellenőriztem, hogy szándékosan rossz adatokat próbáltam közvetlenül beírni az adatbázisba, és mindet elutasította. A szabad szoba keresésnél és a foglalásnál ugyanazt az átfedési feltételt használjuk (az új érkezés korábbi, mint a meglévő távozás, és az új távozás későbbi, mint a meglévő érkezés), így az a nap, amikor valaki elmegy, ugyanaz lehet, mint amikor a következő vendég megérkezik. A központi hibakezelés miatt a service-ekben elég egy kivételt dobni, és nem kellett minden controllerben külön try-catch. A végén a repót egy üres mappába leklónozva is kipróbáltam, és a README alapján elindult.

**Mi okozott nehézséget?**
Az átfedés feltételét először túl bonyolultan akartam megírni, több külön esettel. Utána rájöttem, hogy két összehasonlítás elég. Az árakat végül egész forintban tároljuk, mert az SQLite a `decimal` típussal nehezen tud összeadni és rendezni. Amikor parancssorból próbáltam ki a végpontokat, az ékezetes szövegek rossz kódolással mentek át, és először azt hittem, hogy a kódban van a hiba. Az egyik tesztemben rosszul számoltam ki, melyik szoba lesz a 2. oldal elején, ezért a teszt elbukott, pedig a kód jó volt.

**Mit csinálnék másképp?**
Korábban kezdeném, és egyenletesebben haladnék. A végén az idő miatt a kis commitok helyett nagyobbakat kellett feltöltenünk. A modell mezőit a munka elején pontosan egyeztetném a feladatleírással, mert az első változatból hiányzott pár kötelező mező, és javítani kellett a migráció előtt. A teszteket a szabályokkal együtt írnám meg, nem a végén. Ha több idő lenne, megcsinálnám a szezonális árakat is.

## Keve

*(Keve írja.)*
