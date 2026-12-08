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