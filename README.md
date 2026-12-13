# Cinema Booking — система бронювання квитків у кінотеатрі

Курсова робота з дисципліни «Бази даних».
Виконала: Семенюк Ліліана, група ІМ-52.

Бекенд-застосунок для кінотеатру: перегляд фільмів і сеансів, бронювання місць,
оплата бронювання, скасування, облік клієнтів та аналітичний звіт по фільмах.

## Функціональність

- Перегляд фільмів і сеансів фільму з пагінацією
- Пошук клієнтів за ім'ям (без урахування регістру, без видалених клієнтів)
- **Створення бронювання** — транзакція з валідацією, перевіркою зайнятості місць та обробкою помилок UNIQUE / FOREIGN KEY
- **Оплата бронювання** — оновлення з оптимістичним блокуванням (колонка `version`)
- **Скасування бронювання** — фізичне видалення, квитки видаляються каскадно (`ON DELETE CASCADE`)
- **Видалення клієнта** — м'яке видалення (`deleted_at`), історія бронювань зберігається
- **Аналітичний звіт** — виручка, продані квитки, заповненість залів і рейтинг фільмів

## Технології

| Компонент | Технологія |
|---|---|
| Мова, платформа | C#, .NET 10, ASP.NET Core Minimal API |
| База даних | PostgreSQL 17 |
| Доступ до даних | Dapper + Npgsql (SQL-запити вручну) |
| Міграції | Flyway |
| Документація API | Swagger (Swashbuckle) |
| Тести | xUnit |
| Контейнеризація | Docker, Docker Compose |

## Структура проєкту

```
cinema-booking-db/
├── migrations/                 # SQL-міграції Flyway
│   ├── V1__initial_schema.sql  # таблиці та обмеження
│   ├── V2__indexes.sql         # індекси
│   └── V3__demo_data.sql       # демонстраційні дані
├── src/Cinema.Api/
│   ├── Models/                 # класи даних (запити та відповіді)
│   ├── Repositories/           # SQL-запити до бази (Dapper)
│   ├── Services/               # бізнес-логіка, транзакції, валідація
│   └── Program.cs              # налаштування та HTTP-ендпоінти
├── tests/Cinema.Tests/         # модульні та інтеграційні тести
├── docs/
│   ├── schema.md               # ER-діаграма та опис таблиць
│   └── queries.md              # опис запитів, аналітичний запит
├── Dockerfile
├── docker-compose.yml
└── .env.example                # приклад змінних середовища
```

## Запуск через Docker (рекомендовано)

Потрібен лише встановлений Docker Desktop.

0. Клонувати репозиторій:
   ```
   git clone https://github.com/lilianasemeniuk/cinema-booking-db.git
   cd cinema-booking-db
   ```

1. Скопіювати файл зі змінними середовища:
   ```
   copy .env.example .env
   ```
   (на Linux / macOS: `cp .env.example .env`)

2. Запустити всі сервіси:
   ```
   docker compose up -d --build
   ```
   Порядок запуску: `db` (PostgreSQL) → `flyway` (міграції V1–V3) → `api` (застосунок).

3. Відкрити Swagger: http://localhost:8080/swagger

Зупинити: `docker compose down`.
Повністю скинути базу до демо-даних: `docker compose down -v`, потім знову `docker compose up -d`.

### Змінні середовища (`.env`)

| Змінна | Призначення | Значення за замовчуванням |
|---|---|---|
| `POSTGRES_DB` | назва бази | `cinema` |
| `POSTGRES_USER` | користувач PostgreSQL | `cinema` |
| `POSTGRES_PASSWORD` | пароль | `cinema` |
| `DB_PORT` | порт бази на комп'ютері | `5433` |
| `API_PORT` | порт застосунку на комп'ютері | `8080` |

Рядок підключення передається в застосунок через змінну `ConnectionStrings__Cinema`.

## Локальний запуск без контейнера застосунку

```
docker compose up -d db flyway
dotnet run --project src/Cinema.Api
```
Swagger: http://localhost:5148/swagger

## Тести

Для тестів має працювати контейнер з базою (`docker compose up -d db`).

```
dotnet test
```

Запустити тести одного файлу (класу):
```
dotnet test --filter "FullyQualifiedName~BookingServiceTests"
```

Тести використовують **окрему базу `cinema_test`**. Перед кожним тестом вона очищається,
і на неї заново виконуються міграції V1–V3, тому тести не залежать один від одного
й не змінюють основну базу.

| Файл | Що перевіряється |
|---|---|
| `BookingValidatorTests` | модульні тести валідації списку місць |
| `QueryTests` | прості запити (WHERE, JOIN, ORDER BY, LIMIT/OFFSET) і аналітичний звіт |
| `BookingServiceTests` | створення, оплата (оптимістичне блокування), скасування; відкат при помилках |
| `CustomerSoftDeleteTests` | м'яке видалення клієнта |
| `DatabaseConstraintTests` | обмеження UNIQUE, FOREIGN KEY, CHECK, каскадне видалення, COMMIT / ROLLBACK |

Усього 39 тестів.

Покриття коду тестами (coverlet): **76,7% рядків, 76,2% розгалужень**.

Виміряти самостійно:
```
dotnet test --collect:"XPlat Code Coverage"
```
Результат — файл `coverage.cobertura.xml` у папці `tests/Cinema.Tests/TestResults` (атрибут `line-rate`).

## API

| Метод | Шлях | Опис | Коди відповіді |
|---|---|---|---|
| GET | `/movies` | усі фільми | 200 |
| GET | `/movies/{movieId}/screenings?page=1&pageSize=10` | сеанси фільму | 200 |
| GET | `/customers?name=...&page=1&pageSize=10` | пошук клієнтів | 200 |
| GET | `/reports/movies` | аналітичний звіт по фільмах | 200 |
| GET | `/bookings/{bookingId}` | бронювання з квитками | 200, 404 |
| POST | `/bookings` | створити бронювання | 201, 400 |
| PUT | `/bookings/{bookingId}/pay` | оплатити бронювання | 200, 400, 409 |
| DELETE | `/bookings/{bookingId}` | скасувати бронювання | 204, 400, 404 |
| DELETE | `/customers/{customerId}` | видалити клієнта (м'яко) | 204, 404 |

### Приклади

Створення бронювання:
```
POST /bookings
{ "customerId": 2, "screeningId": 2, "seatIds": [5, 6] }
```
Відповідь `201 Created`:
```json
{
  "bookingId": 6,
  "customerId": 2,
  "status": "created",
  "version": 1,
  "totalPrice": 240,
  "tickets": [
    { "ticketId": 11, "seatId": 5, "numRow": 1, "numSeat": 5, "seatType": "standard", "price": 120 },
    { "ticketId": 12, "seatId": 6, "numRow": 2, "numSeat": 1, "seatType": "standard", "price": 120 }
  ]
}
```

Оплата з поточною версією:
```
PUT /bookings/6/pay
{ "version": 1 }
```
Якщо версія застаріла (бронювання вже змінив хтось інший), повертається `409 Conflict`:
```json
{ "error": "Бронювання вже змінено іншим користувачем. Оновіть дані й спробуйте ще раз" }
```

## Документація бази даних

- [docs/schema.md](docs/schema.md) — ER-діаграма, опис таблиць, нормалізація, індекси
- [docs/queries.md](docs/queries.md) — опис запитів і аналітичного звіту