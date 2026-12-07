--V1: початкова схема бази диних 

CREATE TABLE hall (
    hall_id SERIAL PRIMARY KEY,
    hall_name VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE seat (
    seat_id   SERIAL PRIMARY KEY,
    hall_id   INT NOT NULL REFERENCES hall(hall_id),
    num_row   INT NOT NULL CHECK (num_row > 0),
    num_seat  INT NOT NULL CHECK (num_seat > 0),
    seat_type VARCHAR(20) NOT NULL DEFAULT 'standard'
              CHECK (seat_type IN ('standard', 'vip')),
    UNIQUE (hall_id, num_row, num_seat)
);

