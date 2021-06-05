/*
--DOMAINS

CREATE DOMAIN year AS smallint
CHECK(
   VALUE >= 1900 
	AND VALUE <= date_part('year', CURRENT_DATE)
);

CREATE DOMAIN phone_number AS TEXT
CHECK(
   VALUE SIMILAR TO '[0-9]+'
);

---TABLES справочники

CREATE TABLE countries (
	id integer UNIQUE NOT NULL,
	country TEXT UNIQUE NOT NULL
);

CREATE TABLE cities (
	id integer UNIQUE NOT NULL,
	city TEXT NOT NULL,
	country_id integer NOT NULL,
	FOREIGN KEY (country_id) REFERENCES countries (id),
	UNIQUE(city, country_id)
);

CREATE TABLE districts (
	id integer UNIQUE NOT NULL,
	district TEXT NOT NULL,
	city_id integer NOT NULL,
	FOREIGN KEY (city_id) REFERENCES cities (id),
	UNIQUE(district, city_id)
);

CREATE TABLE languages (
	id integer UNIQUE NOT NULL,
	language TEXT UNIQUE NOT NULL
);

CREATE TABLE types (
	id integer UNIQUE NOT NULL,
	type TEXT UNIQUE NOT NULL
);

---TABLES 

CREATE TABLE shops (
	id integer UNIQUE NOT NULL,
	shop_number TEXT NOT NULL,
	district_id integer NOT NULL,
	type_id integer NOT NULL,
	year_open year NOT NULL,
	FOREIGN KEY (district_id) REFERENCES districts (id),
	FOREIGN KEY (type_id) REFERENCES types (id)
);

CREATE TABLE publishes (
	id integer UNIQUE NOT NULL,
	name TEXT NOT NULL,
	city_id integer NOT NULL,
	year_open year NOT NULL,
	phone phone_number NOT NULL,
	FOREIGN KEY (city_id) REFERENCES cities (id)
);

CREATE TABLE authors (
	id integer UNIQUE NOT NULL,
	name TEXT NOT NULL,
	surname TEXT NOT NULL,
	patronymic TEXT NOT NULL,
	country_id integer NOT NULL,
	birthday date NOT NULL,
	death date,
	FOREIGN KEY (country_id) REFERENCES countries (id)
);

CREATE TABLE books (
	id integer UNIQUE NOT NULL,
	name TEXT NOT NULL,
	language_id integer NOT NULL,
	authors integer ARRAY,
	FOREIGN KEY (language_id) REFERENCES languages (id)
);

CREATE TABLE publish_books (
	id integer UNIQUE NOT NULL,
	book_id integer NOT NULL,
	publish_id integer NOT NULL,
	year_publish year NOT NULL,
	FOREIGN KEY (book_id) REFERENCES books (id),
	FOREIGN KEY (publish_id) REFERENCES publishes (id)
);

CREATE TABLE shop_books (
	id integer UNIQUE NOT NULL,
	shop_id integer NOT NULL,	
	publish_book_id integer NOT NULL,
	price integer NOT NULL CHECK (price > 0),
	count integer NOT NULL CHECK (count > 0),
	date_come date NOT NULL,
	FOREIGN KEY (shop_id) REFERENCES shops (id),
	FOREIGN KEY (publish_book_id) REFERENCES publish_books (id)
);*/
