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
	id integer PRIMARY KEY,
	country TEXT UNIQUE NOT NULL
);

CREATE DOMAIN correct_date AS date
CHECK(
   VALUE <= CURRENT_DATE
);

CREATE TABLE cities (
	id integer PRIMARY KEY,
	city TEXT NOT NULL,
	country_id integer NOT NULL,
	FOREIGN KEY (country_id) REFERENCES countries (id) ON DELETE CASCADE,
	UNIQUE(city, country_id)
);

CREATE TABLE districts (
	id integer PRIMARY KEY,
	district TEXT NOT NULL,
	city_id integer NOT NULL,
	FOREIGN KEY (city_id) REFERENCES cities (id) ON DELETE CASCADE,
	UNIQUE(district, city_id)
);

CREATE TABLE languages (
	id integer PRIMARY KEY,
	language TEXT UNIQUE NOT NULL
);

CREATE TABLE types (
	id integer PRIMARY KEY,
	type TEXT UNIQUE NOT NULL
);

---TABLES 

CREATE TABLE shops (
	id integer PRIMARY KEY,
	shop_number TEXT NOT NULL,
	district_id integer NOT NULL,
	type_id integer NOT NULL,
	year_open year NOT NULL,
	FOREIGN KEY (district_id) REFERENCES districts (id) ON DELETE CASCADE,
	FOREIGN KEY (type_id) REFERENCES types (id) ON DELETE CASCADE,
	UNIQUE(shop_number, district_id)
);

CREATE TABLE publishes (
	id integer PRIMARY KEY,
	name TEXT NOT NULL,
	city_id integer NOT NULL,
	year_open year NOT NULL,
	phone phone_number NOT NULL,
	FOREIGN KEY (city_id) REFERENCES cities (id) ON DELETE CASCADE
);

CREATE TABLE authors (
	id integer PRIMARY KEY,
	name TEXT NOT NULL,
	surname TEXT NOT NULL,
	patronymic TEXT NOT NULL,
	country_id integer NOT NULL,
	birthday correct_date NOT NULL,
	death correct_date,
	FOREIGN KEY (country_id) REFERENCES countries (id) ON DELETE CASCADE
);

CREATE TABLE books (
	id integer PRIMARY KEY,
	name TEXT NOT NULL,
	language_id integer NOT NULL,
	authors integer ARRAY,
	FOREIGN KEY (language_id) REFERENCES languages (id) ON DELETE CASCADE
);

CREATE TABLE publish_books (
	id integer PRIMARY KEY,
	book_id integer NOT NULL,
	publish_id integer NOT NULL,
	year_publish year NOT NULL,
	FOREIGN KEY (book_id) REFERENCES books (id) ON DELETE CASCADE,
	FOREIGN KEY (publish_id) REFERENCES publishes (id) ON DELETE CASCADE
);

CREATE TABLE shop_books (
	id integer PRIMARY KEY,
	shop_id integer NOT NULL,	
	publish_book_id integer NOT NULL,
	price numeric NOT NULL CHECK (price > 0),
	count integer NOT NULL CHECK (count > 0),
	date_come correct_date NOT NULL,
	FOREIGN KEY (shop_id) REFERENCES shops (id) ON DELETE CASCADE,
	FOREIGN KEY (publish_book_id) REFERENCES publish_books (id) ON DELETE CASCADE
);

--FOR ROLES
CREATE TABLE roles (
	id integer PRIMARY KEY,
	role TEXT UNIQUE NOT NULL
);

CREATE TABLE workers (
	id integer PRIMARY KEY,
	login TEXT UNIQUE NOT NULL,
	password TEXT NOT NULL,
	role_id integer NOT NULL,
	shop_id integer,
	FOREIGN KEY (role_id) REFERENCES roles (id) ON DELETE CASCADE,
	FOREIGN KEY (shop_id) REFERENCES shops (id) ON DELETE CASCADE
);

--INDEXES
CREATE INDEX shop_id_idx ON shop_books(shop_id);
CREATE INDEX book_id_idx ON publish_books(book_id);
CREATE INDEX role_id_idx ON workers(role_id);
CREATE INDEX books_authors_idx ON books(authors);