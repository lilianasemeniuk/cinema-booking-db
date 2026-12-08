# Схема бази даних

Система бронювання квитків у кінотеатр. База: PostgreSQL 17, 7 таблиць, 3НФ.

## ER-діаграма

```mermaid
erDiagram
    HALL ||--o{ SEAT : "має"
    HALL ||--o{ SCREENING : "проходить у"
    MOVIE ||--o{ SCREENING : "показується на"
    CUSTOMER ||--o{ BOOKING : "робить"
    BOOKING ||--|{ TICKET : "містить"
    SCREENING ||--o{ TICKET : "на сеанс"
    SEAT ||--o{ TICKET : "місце"

    HALL {
        int hall_id PK
        varchar hall_name UK
    }
    SEAT {
        int seat_id PK
        int hall_id FK
        int num_row
        int num_seat
        varchar seat_type
    }
    MOVIE {
        int movie_id PK
        varchar title
        int duration_min
        varchar age_rating
    }
    SCREENING {
        int screening_id PK
        int movie_id FK
        int hall_id FK
        timestamp start_time
        numeric base_price
    }
    CUSTOMER {
        int customer_id PK
        varchar full_name
        varchar email UK
        varchar phone
        timestamp created_at
        timestamp deleted_at
    }
    BOOKING {
        int booking_id PK
        int customer_id FK
        varchar status
        int version
        timestamp created_at
    }
    TICKET {
        int ticket_id PK
        int booking_id FK
        int screening_id FK
        int seat_id FK
        numeric price
    }
```