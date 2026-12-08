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

## Опис таблиць

### Таблиця: `hall`

Призначення: зали кінотеатру.

| Стовпець | Тип | Обмеження | Опис |
|----------|-----|-----------|------|
| hall_id | SERIAL | PRIMARY KEY | Ідентифікатор залу |
| hall_name | VARCHAR(50) | NOT NULL, UNIQUE | Назва залу |

Зв'язки:
- Один-до-багатьох з `seat` (у залі багато місць)
- Один-до-багатьох з `screening` (у залі багато сеансів)

### Таблиця: `seat`

Призначення: місця в залах.

| Стовпець | Тип | Обмеження | Опис |
|----------|-----|-----------|------|
| seat_id | SERIAL | PRIMARY KEY | Ідентифікатор місця |
| hall_id | INT | NOT NULL, FK → hall | Зал, якому належить місце |
| num_row | INT | NOT NULL, CHECK (> 0) | Номер ряду |
| num_seat | INT | NOT NULL, CHECK (> 0) | Номер місця в ряду |
| seat_type | VARCHAR(20) | NOT NULL, DEFAULT 'standard', CHECK ('standard', 'vip') | Тип місця |

Обмеження таблиці:
- `UNIQUE (hall_id, num_row, num_seat)` — в одному залі не може бути двох однакових місць

Зв'язки:
- Багато-до-одного з `hall`
- Один-до-багатьох з `ticket` (одне місце продається на різні сеанси)

### Таблиця: `movie`

Призначення: фільми, які опказує кінотеатр.

| Стовпець | Тип | Обмеження | Опис |
|----------|-----|-----------|------|
| movie_id | SERIAL | PRIMARY KEY | Ідентифікатор фільму|
| title | INT | VARCHAR(100) | NOT NULL | Назва фільму |
| duration_min | INT | NOT NULL | Тривалість, хв |
| age_rating | VARCHAR(3) | NOT NULL, CHECK ('0+', '12+', '16+', '18+') | Віковий рейтинг |

Зв'язки:
- Один-до-багатьох з `screening`
- Багато-до-багатьох з `hall`

### Таблиця: `screening`

Призначення: сеанси — показ конкретного фільму в конкретному залі в конкретний час.

| Стовпець | Тип | Обмеження | Опис |
|----------|-----|-----------|------|
| screening_id | SERIAL | PRIMARY KEY | Ідентифікатор сеансу |
| movie_id | INT | NOT NULL, FK → movie | Фільм |
| hall_id | INT | NOT NULL, FK → hall | Зал |
| start_time | TIMESTAMP | NOT NULL | Дата й час початку |
| base_price | NUMERIC(8,2) | NOT NULL, CHECK (> 0) | Базова ціна квитка, грн |

Індекси:
- `idx_screening_movie_id` на `movie_id` — пошук сеансів фільму
- `idx_screening_start_time` на `start_time` — пошук сеансів за датою та сортування за часом

Зв'язки:
- Багато-до-одного з `movie` і `hall`
- Один-до-багатьох з `ticket`

### Таблиця: `customer`

Призначення: клієнти кінотеатру.

| Стовпець | Тип | Обмеження | Опис |
|----------|-----|-----------|------|
| customer_id | SERIAL | PRIMARY KEY | Ідентифікатор клієнта |
| full_name | VARCHAR(100) | NOT NULL | Ім'я та прізвище |
| email | VARCHAR(100) | NOT NULL, UNIQUE | Email клієнта |
| phone | VARCHAR(20) | — | Телефон (необов'язковий) |
| created_at | TIMESTAMP | NOT NULL, DEFAULT NOW() | Дата реєстрації |
| deleted_at | TIMESTAMP | NULL | Мітка м'якого видалення; NULL — клієнт активний |

Зв'язки:
- Один-до-багатьох з `booking`

### Таблиця: `booking`

Призначення: бронювання (замовлення) клієнта, що об'єднує один або кілька квитків.

| Стовпець | Тип | Обмеження | Опис |
|----------|-----|-----------|------|
| booking_id | SERIAL | PRIMARY KEY | Ідентифікатор бронювання |
| customer_id | INT | NOT NULL, FK → customer | Клієнт |
| status | VARCHAR(20) | NOT NULL, DEFAULT 'created', CHECK ('created', 'paid', 'cancelled') | Статус бронювання |
| version | INT | NOT NULL, DEFAULT 1 | Версія рядка для оптимістичного блокування |
| created_at | TIMESTAMP | NOT NULL, DEFAULT NOW() | Дата створення |

Індекси:
- `idx_booking_customer_id` на `customer_id` — пошук бронювань клієнта

Зв'язки:
- Багато-до-одного з `customer`
- Один-до-багатьох з `ticket`

### Таблиця: `ticket`

Призначення: квиток — одне місце на один сеанс у межах бронювання.

| Стовпець | Тип | Обмеження | Опис |
|----------|-----|-----------|------|
| ticket_id | SERIAL | PRIMARY KEY | Ідентифікатор квитка |
| booking_id | INT | NOT NULL, FK → booking ON DELETE CASCADE | Бронювання |
| screening_id | INT | NOT NULL, FK → screening | Сеанс |
| seat_id | INT | NOT NULL, FK → seat | Місце |
| price | NUMERIC(8,2) | NOT NULL, CHECK (> 0) | Ціна квитка, грн |

Обмеження таблиці:
- `UNIQUE (screening_id, seat_id)` — одне місце не можна продати двічі на один сеанс

Індекси:
- `idx_ticket_booking_id` на `booking_id` — пошук квитків бронювання (показ і каскадне видалення)

Зв'язки:
- Багато-до-одного з `booking`, `screening` і `seat`
- При видаленні бронювання його квитки видаляються автоматично (`ON DELETE CASCADE`)

## Рішення щодо дизайну

### Чому така структура

Кожна сутність предметної області — окрема таблиця: зал, місце, фільм, сеанс, клієнт, бронювання, квиток.
Сеанс (`screening`) пов'язує фільм і зал, тобто реалізує зв'язок багато-до-багатьох між ними.
Квиток (`ticket`) пов'язує бронювання, сеанс і місце: одне місце на один сеанс.
Бронювання (`booking`) групує квитки, які клієнт купує за одну операцію.

### Нормалізація

Схема відповідає третій нормальній формі (3НФ):
- **1НФ:** усі значення атомарні — немає списків в одній клітинці (наприклад, місця залу зберігаються окремими рядками в `seat`, а не списком у `hall`).
- **2НФ:** кожна таблиця має простий первинний ключ, тому неповних залежностей немає.
- **3НФ:** немає транзитивних залежностей — кожен факт зберігається в одному місці. Наприклад, назва й тривалість фільму лежать лише в `movie`, а сеанс посилається на фільм через `movie_id`.

### Компроміси

- **Ціна в `ticket` окремо від `base_price` у `screening`.** Це не дублювання: `base_price` — ціна сеансу зараз, а `price` — ціна, за яку квиток реально продано (вона може відрізнятися для VIP-місць або змінитися згодом). Історія продажів не повинна змінюватися, якщо змінили ціну сеансу.
- **Відповідність залу сеансу й залу місця не перевіряється обмеженням.** Схема не забороняє створити квиток на місце з іншого залу. Ця перевірка виконується в коді застосунку під час бронювання, щоб не ускладнювати схему.
- **Тип місця й статус бронювання — `VARCHAR` з `CHECK`,** а не окремі довідникові таблиці: значень мало, і вони рідко змінюються.

### Видалення

- **Клієнти — м'яке видалення** (`deleted_at`): дані клієнта зберігаються для аналітики продажів.
- **Бронювання — жорстке видалення** з `ON DELETE CASCADE`: квитки скасованого бронювання видаляються разом із ним, і місця знову стають вільними.
- **Зали, місця, фільми, сеанси — без каскаду:** база не дасть видалити, наприклад, зал, у якому є місця, щоб випадково не втратити дані про продажі.

### Стратегія індексування

PostgreSQL автоматично створює індекси для `PRIMARY KEY` і `UNIQUE`. Для зовнішніх ключів індекси автоматично не створюються, тому додано вручну (міграція `V2__indexes.sql`) індекси на колонки, за якими часто шукають або з'єднують таблиці:

| Індекс | Для якого запиту |
|--------|------------------|
| `idx_screening_movie_id` | Сеанси конкретного фільму |
| `idx_screening_start_time` | Сеанси на дату, сортування за часом |
| `idx_booking_customer_id` | Бронювання клієнта |
| `idx_ticket_booking_id` | Квитки бронювання (показ і каскадне видалення) |

Індекси не додавалися на всі колонки підряд: кожен індекс займає місце й уповільнює `INSERT`/`UPDATE`.