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

CREATE TABLE movie (
    movie_id     SERIAL PRIMARY KEY,
    title        VARCHAR(100) NOT NULL,
    duration_min INT NOT NULL CHECK (duration_min > 0),
    age_rating   VARCHAR(3) NOT NULL CHECK (age_rating IN ('0+', '12+', '16+', '18+'))
);

CREATE TABLE screening (
    screening_id SERIAL PRIMARY KEY,
    movie_id     INT NOT NULL REFERENCES movie(movie_id),
    hall_id      INT NOT NULL REFERENCES hall(hall_id),
    start_time   TIMESTAMP NOT NULL,
    base_price   NUMERIC(8,2) NOT NULL CHECK (base_price > 0)
);