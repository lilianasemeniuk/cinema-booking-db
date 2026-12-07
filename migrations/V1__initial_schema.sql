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

CREATE TABLE customer (
    customer_id SERIAL PRIMARY KEY,
    full_name  VARCHAR(100) NOT NULL,
    email     VARCHAR(100) NOT NULL UNIQUE,
    phone VARCHAR(20),
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    deleted_at TIMESTAMP
);

CREATE TABLE booking (
    booking_id  SERIAL PRIMARY KEY,
    customer_id INT NOT NULL REFERENCES customer(customer_id),
    status      VARCHAR(20) NOT NULL DEFAULT 'created'
                CHECK (status IN ('created', 'paid', 'cancelled')),
    version     INT NOT NULL DEFAULT 1,
    created_at  TIMESTAMP NOT NULL DEFAULT NOW()
);

CREATE TABLE ticket (
    ticket_id    SERIAL PRIMARY KEY,
    booking_id   INT NOT NULL REFERENCES booking(booking_id) ON DELETE CASCADE,
    screening_id INT NOT NULL REFERENCES screening(screening_id),
    seat_id      INT NOT NULL REFERENCES seat(seat_id),
    price        NUMERIC(8,2) NOT NULL CHECK (price > 0),
    UNIQUE (screening_id, seat_id)
);