-- Sample data: run after databasescheme.sql
USE festival_ops;

INSERT INTO persons (person_id, name, telephone, email, role) VALUES
(1, 'Linh Tran',    '0901000001', 'linh.tran@example.com',    'Performer'),
(2, 'DJ Nova',      '0901000002', 'nova@example.com',         'Performer'),
(3, 'Minh Pham',    '0901000003', 'minh.pham@example.com',    'Crew'),
(4, 'Sara Jones',   '0901000004', 'sara.jones@example.com',   'Crew'),
(5, 'An Nguyen',    '0901000005', 'an.nguyen@example.com',    'Vendor'),
(6, 'David Lee',    '0901000006', 'david.lee@example.com',    'Vendor');

INSERT INTO performers (person_id, fee) VALUES (1, 1500.00), (2, 2200.00);

INSERT INTO genres (genre_id, name) VALUES (1, 'Pop'), (2, 'Acoustic'), (3, 'EDM'), (4, 'House');

INSERT INTO performer_genres (person_id, genre_id) VALUES (1, 1), (1, 2), (2, 3), (2, 4);

INSERT INTO crew (person_id, hourly_rate, employment_type, weekly_hours) VALUES
(3, 18.50, 'FullTime', 40),
(4, 14.00, 'PartTime', 20);

INSERT INTO vendors (person_id, stall_name) VALUES (5, 'Saigon Bites'), (6, 'Festival Merch Hub');

INSERT INTO product_categories (category_id, name) VALUES
(1, 'Food'), (2, 'Drinks'), (3, 'Desserts'), (4, 'T-Shirts'), (5, 'Accessories'), (6, 'Posters');

INSERT INTO vendor_categories (person_id, category_id) VALUES
(5, 1), (5, 2), (5, 3), (6, 4), (6, 5), (6, 6);
