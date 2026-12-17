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

Az én részem a `Guest`, `Booking` és `Review` modell, a kezdeti adatok, az adatmodell-ábra, a vendégek és a foglalások végpontjai, az árszámítás, a foglalások szűrése és lapozása, a bevétel és a legtöbbet foglaló vendégek kimutatás, az állapotváltások, a lemondás, az értékelések végpontjai, a README egy része és a `.http` fájl egy része volt. A munkához AI-segítséget is használtam.

**Mi sikerült?**
Szerintem jól sikerült, hogy a foglalás állapota csak sorrendben változhat (függő, megerősített, bejelentkezett, kijelentkezett), és a lezárt foglalást nem lehet sem módosítani, sem lemondani. Az árat és az állapotot nem a kliens adja meg, hanem a szerver, így ezeket nem lehet elrontani egy rossz kéréssel. A törlésnél az a szabály, hogy amihez más adat tartozik, azt nem lehet törölni, ezért a régi foglalások nem tűnnek el a kimutatásokból. A `.http` fájlban a sikeres és a hibás esetek is benne vannak, és friss adatbázison sorban lefuttatva a várt státuszkódokat adják.

**Mi okozott nehézséget?**
Az első modellekből hiányzott néhány kötelező mező (a vendég regisztrációjának és a foglalás rögzítésének ideje), és az állapotok között sem volt külön bejelentkezett és kijelentkezett, ezeket a migráció előtt pótolni kellett. A bevételt először a memóriában összesítette a program, pedig a feladat szerint ezt az adatbázisnak kell elvégeznie, ezért át kellett írni.

**Mit csinálnék másképp?**
A munka elején pontosan végigvenném a feladatleírást, és a mezőket ahhoz igazítanám. A vendégek, a foglalások és az értékelések listája csak lapozható, rendezni nem lehet, ezt pótolnám. A törlést szigorítanám, hogy csak függő vagy lemondott foglalást lehessen törölni. A bejelentkezést pedig csak az érkezés napjától engedném.
