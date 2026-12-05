-- Music Festival Operations System: rebuilds the database from scratch
DROP DATABASE IF EXISTS festival_ops;
CREATE DATABASE festival_ops CHARACTER SET utf8mb4;
USE festival_ops;

CREATE TABLE persons (
    person_id  INT AUTO_INCREMENT PRIMARY KEY,
    name       VARCHAR(100) NOT NULL,
    telephone  VARCHAR(20)  NOT NULL,
    email      VARCHAR(254) NOT NULL UNIQUE,
    role       ENUM('Performer','Crew','Vendor') NOT NULL,
    CHECK (TRIM(name) <> '')
);

CREATE TABLE performers (
    person_id  INT PRIMARY KEY,
    fee        DECIMAL(12,2) NOT NULL,
    CHECK (fee >= 0),
    FOREIGN KEY (person_id) REFERENCES persons(person_id) ON DELETE CASCADE
);

CREATE TABLE crew (
    person_id        INT PRIMARY KEY,
    hourly_rate      DECIMAL(10,2) NOT NULL,
    employment_type  ENUM('FullTime','PartTime') NOT NULL,
    weekly_hours     INT NOT NULL,
    CHECK (hourly_rate >= 0),
    CHECK ((employment_type = 'FullTime' AND weekly_hours BETWEEN 25 AND 40)
        OR (employment_type = 'PartTime' AND weekly_hours BETWEEN 1 AND 24)),
    FOREIGN KEY (person_id) REFERENCES persons(person_id) ON DELETE CASCADE
);

CREATE TABLE vendors (
    person_id   INT PRIMARY KEY,
    stall_name  VARCHAR(100) NOT NULL,
    FOREIGN KEY (person_id) REFERENCES persons(person_id) ON DELETE CASCADE
);

CREATE TABLE genres (
    genre_id  INT AUTO_INCREMENT PRIMARY KEY,
    name      VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE performer_genres (
    person_id  INT NOT NULL,
    genre_id   INT NOT NULL,
    PRIMARY KEY (person_id, genre_id),
    FOREIGN KEY (person_id) REFERENCES performers(person_id) ON DELETE CASCADE,
    FOREIGN KEY (genre_id)  REFERENCES genres(genre_id)
);

CREATE TABLE product_categories (
    category_id  INT AUTO_INCREMENT PRIMARY KEY,
    name         VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE vendor_categories (
    person_id    INT NOT NULL,
    category_id  INT NOT NULL,
    PRIMARY KEY (person_id, category_id),
    FOREIGN KEY (person_id)   REFERENCES vendors(person_id) ON DELETE CASCADE,
    FOREIGN KEY (category_id) REFERENCES product_categories(category_id)
);
