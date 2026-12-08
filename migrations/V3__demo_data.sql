-- V3: демонстраційні дані

-- Зали
INSERT INTO hall (hall_name) VALUES
    ('Зал 1'),
    ('VIP Зал');

-- Місця: Зал 1 - 3 ряди по 5 місць (seat_id 1-15)
INSERT INTO seat (hall_id, num_row, num_seat)
SELECT 1, r, s
FROM generate_series(1, 3) AS r, generate_series(1, 5) AS s
ORDER BY r, s;

-- Місця: VIP Зал - 2 ряди по 4 місця (seat_id 16-23)
INSERT INTO seat (hall_id, num_row, num_seat, seat_type)
SELECT 2, r, s, 'vip'
FROM generate_series(1, 2) AS r, generate_series(1, 4) AS s
ORDER BY r, s;

-- Фільми
INSERT INTO movie (title, duration_min, age_rating) VALUES
    ('Дюна: Частина друга', 166, '12+'),
    ('Мавка. Лісова пісня', 99, '0+'),
    ('Оппенгеймер', 180, '16+'),
    ('Шрек', 90, '0+'),
    ('Веном', 112, '16+');

-- Сеанси (листопад і грудень — для аналітики)
INSERT INTO screening (movie_id, hall_id, start_time, base_price) VALUES
    (1, 1, '2026-11-20 18:00', 150.00),
    (2, 1, '2026-11-21 12:00', 120.00),
    (3, 2, '2026-11-21 20:00', 250.00),
    (1, 2, '2026-12-20 19:00', 250.00),
    (2, 1, '2026-12-21 11:00', 120.00),
    (4, 1, '2026-12-21 15:00', 130.00),
    (5, 2, '2026-12-22 20:00', 250.00);

    -- Клієнти (останній — "видалений" м'яким видаленням)
INSERT INTO customer (full_name, email, phone, deleted_at) VALUES
    ('Олена Коваль',  'olena.koval@example.com',    '+380671112233', NULL),
    ('Петро Мельник', 'petro.melnyk@example.com',   '+380502223344', NULL),
    ('Ірина Шевчук',  'iryna.shevchuk@example.com', NULL,            NULL),
    ('Андрій Бондар', 'andrii.bondar@example.com',  '+380933334455', NULL),
    ('Марія Ткачук',  'mariia.tkachuk@example.com', NULL,            '2026-12-01 10:00');

-- Бронювання
INSERT INTO booking (customer_id, status, created_at) VALUES
    (1, 'paid',    '2026-11-15 10:00'),
    (2, 'paid',    '2026-11-16 12:30'),
    (3, 'paid',    '2026-12-10 18:00'),
    (1, 'paid',    '2026-12-12 14:00'),
    (4, 'created', '2026-12-15 20:00');

-- Квитки (місце завжди з того залу, де йде сеанс)
INSERT INTO ticket (booking_id, screening_id, seat_id, price) VALUES
    (1, 1, 7,  150),
    (1, 1, 8,  150),
    (2, 1, 9,  150),
    (2, 3, 16, 250),
    (3, 4, 17, 250),
    (3, 4, 18, 250),
    (4, 5, 1,  120),
    (4, 5, 2,  120),
    (4, 5, 3,  120),
    (5, 6, 12, 130);