# Adatmodell

```mermaid
erDiagram
    RoomType ||--o{ Room : "tartozik hozzá"
    Room ||--o{ Booking : "lefoglalják"
    Guest ||--o{ Booking : "foglal"
    Booking ||--o| Review : "értékelik"

    RoomType {
        int Id PK
        string Name UK
        int Capacity "1-10"
        int PricePerNight "forint"
        string Description "nem kötelező"
    }
    Room {
        int Id PK
        string Number UK
        int Floor
        int RoomTypeId FK
        bool IsActive
    }
    Guest {
        int Id PK
        string Name
        string Email UK
        string Phone "nem kötelező"
        DateTime RegisteredAt
    }
    Booking {
        int Id PK
        int GuestId FK
        int RoomId FK
        DateOnly CheckIn
        DateOnly CheckOut "CheckIn utáni"
        int GuestCount "legalább 1"
        int TotalPrice "forint"
        string Status "Pending, Confirmed, CheckedIn, CheckedOut, Cancelled"
        DateTime CreatedAt
    }
    Review {
        int Id PK
        int BookingId FK, UK
        int Rating "1-5"
        string Comment "nem kötelező"
        DateOnly CreatedOn
    }
```

A kapcsolatoknál a törlés tiltott (`Restrict`): amihez tartozik más adat, azt nem lehet törölni.
