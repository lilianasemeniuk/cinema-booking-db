# Запити

## 1. Аналітичний запит: звіт по фільмах

**Ендпоінт:** `GET /reports/movies`
**Код:** `src/Cinema.Api/Repositories/ReportRepository.cs`

### Бізнес-питання

Які фільми приносять кінотеатру найбільше грошей і наскільки заповнені зали на їхніх сеансах?
Звіт допомагає адміністратору вирішити, яким фільмам додати сеанси, а які прибрати з розкладу.

Для кожного фільму рахується:
- кількість сеансів;
- кількість проданих (оплачених) квитків;
- виручка;
- середня заповненість залів у відсотках;
- місце фільму в рейтингу за виручкою.

### SQL

```sql
WITH paid_tickets AS (
    SELECT t.screening_id, t.price
    FROM ticket t
    JOIN booking b ON b.booking_id = t.booking_id
    WHERE b.status = 'paid'
),
screening_stats AS (
    SELECT s.movie_id,
           COUNT(pt.price) AS tickets_sold,
           COALESCE(SUM(pt.price), 0) AS revenue,
           (SELECT COUNT(*) FROM seat st WHERE st.hall_id = s.hall_id) AS capacity
    FROM screening s
    LEFT JOIN paid_tickets pt ON pt.screening_id = s.screening_id
    GROUP BY s.screening_id, s.movie_id, s.hall_id
)
SELECT m.title,
       COUNT(*)::int AS screenings,
       SUM(ss.tickets_sold)::int AS tickets_sold,
       SUM(ss.revenue) AS revenue,
       ROUND(100.0 * SUM(ss.tickets_sold) / SUM(ss.capacity), 1) AS occupancy_percent,
       RANK() OVER (ORDER BY SUM(ss.revenue) DESC)::int AS revenue_rank
FROM screening_stats ss
JOIN movie m ON m.movie_id = ss.movie_id
GROUP BY m.movie_id, m.title
ORDER BY revenue_rank, m.title;
```

### Пояснення

1. **CTE `paid_tickets`** відбирає лише квитки з оплачених бронювань (`status = 'paid'`).
   Неоплачені бронювання не є виручкою.
2. **CTE `screening_stats`** рахує показники для кожного сеансу окремо:
   - `LEFT JOIN` потрібен, щоб сеанси без проданих квитків теж потрапили у звіт (з нулями);
   - `COUNT(pt.price)` рахує тільки наявні квитки (NULL не рахуються);
   - `COALESCE(..., 0)` замінює NULL на 0, якщо квитків немає;
   - підзапит рахує місткість залу, тобто кількість місць у залі цього сеансу.
3. **Основний запит** об'єднує сеанси одного фільму (`GROUP BY` по фільму):
   - `SUM` додає квитки, виручку й місткість усіх сеансів фільму;
   - заповненість = продані квитки / сумарна місткість × 100, округлено до 0,1;
   - віконна функція `RANK() OVER (ORDER BY ... DESC)` дає місце в рейтингу.
     Фільми з однаковою виручкою отримують однакове місце.
4. `::int` перетворює результат `COUNT`/`SUM` (тип `bigint`) у `int` для C#-моделі.

Використані конструкції: CTE (`WITH`), `JOIN`, `LEFT JOIN`, підзапит, агрегатні функції, `GROUP BY`, `COALESCE`, віконна функція `RANK()`, `ORDER BY`.

### Приклад виводу (демо-дані)

| title | screenings | tickets_sold | revenue | occupancy_percent | revenue_rank |
|---|---|---|---|---|---|
| Дюна: Частина друга | 2 | 5 | 950.00 | 21.7 | 1 |
| Мавка. Лісова пісня | 2 | 3 | 360.00 | 10.0 | 2 |
| Оппенгеймер | 1 | 1 | 250.00 | 12.5 | 3 |
| Веном | 1 | 0 | 0 | 0.0 | 4 |
| Шрек | 1 | 0 | 0 | 0.0 | 4 |

Висновок з прикладу: «Дюна» лідирує за виручкою, але навіть її зали заповнені лише на ~22%.
У «Шрека» є тільки неоплачене бронювання, тому виручка 0, і він ділить 4 місце з «Веномом».

---

## 2. Прості запити

### Сеанси фільму з пагінацією — `GET /movies/{movieId}/screenings`

```sql
SELECT s.screening_id, m.title, h.hall_name, s.start_time, s.base_price
FROM screening s
JOIN movie m ON s.movie_id = m.movie_id
JOIN hall h  ON s.hall_id  = h.hall_id
WHERE s.movie_id = @MovieId
ORDER BY s.start_time
LIMIT @PageSize OFFSET @Offset;
```
`JOIN` додає назву фільму й залу, `ORDER BY` сортує за часом, `LIMIT/OFFSET` дає сторінку
(`OFFSET = (page - 1) * pageSize`). Пошук використовує індекс `idx_screening_movie_id`.

### Пошук клієнтів — `GET /customers`

```sql
SELECT customer_id, full_name, email, phone, created_at, deleted_at
FROM customer
WHERE deleted_at IS NULL
  AND full_name ILIKE @Pattern
ORDER BY full_name
LIMIT @PageSize OFFSET @Offset;
```
`deleted_at IS NULL` прибирає м'яко видалених клієнтів, `ILIKE '%текст%'` шукає частину імені
без урахування регістру.

### Деталі бронювання — `GET /bookings/{bookingId}`

```sql
SELECT t.ticket_id, t.screening_id, t.seat_id, st.num_row, st.num_seat, st.seat_type, t.price
FROM ticket t
JOIN seat st ON st.seat_id = t.seat_id
WHERE t.booking_id = @BookingId
ORDER BY st.num_row, st.num_seat;
```
Використовує індекс `idx_ticket_booking_id`.

---

## 3. Запити сценаріїв зміни даних

### Створення бронювання (транзакція)

Усі кроки виконуються в одній транзакції: перевірка клієнта (`deleted_at IS NULL`),
перевірка сеансу, перевірка, що місця належать залу сеансу (`seat_id = ANY(@SeatIds)`),
перевірка зайнятості місць, потім:

```sql
INSERT INTO booking (customer_id) VALUES (@CustomerId) RETURNING booking_id;
INSERT INTO ticket (booking_id, screening_id, seat_id, price)
VALUES (@BookingId, @ScreeningId, @SeatId, @Price);
```
Якщо будь-яка перевірка не проходить або база повертає помилку UNIQUE (`23505`, місце щойно
зайняли) чи FOREIGN KEY (`23503`), виконується `ROLLBACK`, і в базі не лишається ні бронювання, ні квитків.

### Оплата (оптимістичне блокування)

```sql
UPDATE booking
SET status = 'paid', version = version + 1
WHERE booking_id = @BookingId
  AND version = @ExpectedVersion
  AND status = 'created';
```
Клієнт передає версію, яку бачив. Якщо за цей час бронювання хтось змінив, версія в базі
вже інша, `UPDATE` змінює 0 рядків, і застосунок повертає `409 Conflict`.

### Скасування бронювання (фізичне видалення)

```sql
DELETE FROM booking
WHERE booking_id = @BookingId
  AND status <> 'paid';
```
Квитки бронювання видаляє сама база завдяки `ON DELETE CASCADE` на `ticket.booking_id`.

### Видалення клієнта (м'яке)

```sql
UPDATE customer
SET deleted_at = NOW()
WHERE customer_id = @CustomerId
  AND deleted_at IS NULL;
```
Рядок не видаляється, тому бронювання клієнта лишаються в історії і звіти не змінюються.