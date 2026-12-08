-- V2: індекси для частих запитів

-- Сеанси конкретного фільму
CREATE INDEX idx_screening_movie_id ON screening (movie_id);

-- Сеанси на дату, сортування за часом
CREATE INDEX idx_screening_start_time ON screening (start_time);

-- Бронювання конкретного клієнта
CREATE INDEX idx_booking_customer_id ON booking (customer_id);

--Квитки конкретного бронювання (при показі бронювання та його видаленні CASCADE)
CREATE INDEX idx_ticket_booking_id ON ticket (booking_id);