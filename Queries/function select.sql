---симметричное внутреннее соединение с условием 
--(два запроса с условием отбора по внешнему ключу, 
--1.1--города указанной страны
CREATE OR REPLACE FUNCTION country_cities(country_id_ integer)
RETURNS TABLE ("Идентификатор" integer,
			   "Город" TEXT,
			   "Страна" TEXT) AS $$
BEGIN
    RETURN QUERY 
		SELECT ci.id, city, country FROM cities ci
		INNER JOIN countries c ON country_id = c.id
		WHERE c.id = country_id_;
END
$$ LANGUAGE plpgsql;
--1.2--Магазины работников конкретной роли
CREATE OR REPLACE FUNCTION role_workers(role_id_ integer)
RETURNS TABLE ("Идентификатор" integer,
			   "Логин" TEXT,
			   "Номер магазина" TEXT) AS $$
BEGIN
    RETURN QUERY 
		SELECT w.id, login, shop_number FROM workers w
		INNER JOIN shops s ON shop_id = s.id
		WHERE role_id = role_id_;
END
$$ LANGUAGE plpgsql;
--два – по датам); 
--2.1--авторы с годом рождения >= указанного
CREATE OR REPLACE FUNCTION authors_year_birthday(year_ integer)
RETURNS TABLE ("Идентификатор" integer,
			   "ФИО" TEXT,
			   "Страна" TEXT,
			   "Дата рождения" date) AS $$
BEGIN
    RETURN QUERY 
		SELECT a.id,
		CONCAT(surname,' ', LEFT(name, 1), '.', LEFT(patronymic, 1), '.'),
		country, birthday::date FROM authors a 
		INNER JOIN countries c ON c.id = a.country_id
		WHERE date_part('year', birthday) >= year_;
END
$$ LANGUAGE plpgsql;
--2.2--книги в магазинах - дата поступления между указанными
--книги в магазинах - дата поступления в указанном интервале
CREATE OR REPLACE FUNCTION shop_books_between(start_ date, end_ date)
RETURNS TABLE ("Идентификатор" integer,
			   "Магазин" integer,
			   "Книга издательства" TEXT,
			   "Цена" numeric,
			   "Количество" integer,
			   "Дата поступления" date) AS $$
BEGIN
    RETURN QUERY 
		SELECT sb.id, shop_id, 
		CONCAT(b.name,', ', p.name, ' - ', pb.year_publish, ' г.'),
		price, count, date_come::date
		FROM shop_books sb 
		INNER JOIN publish_books pb ON pb.id = sb.publish_book_id
		INNER JOIN books b ON b.id = pb.book_id
		INNER JOIN publishes p ON p.id = pb.publish_id
		WHERE date_come BETWEEN start_ AND end_
		ORDER BY 2, 6;
END
$$ LANGUAGE plpgsql;

---итоговые запросы с условием на данные 
--(по значению, 
--число работников (выбранной роли) по магазинам
CREATE OR REPLACE FUNCTION shops_workers_role_count(role_id_ integer)
RETURNS TABLE ("Идентификатор" integer,
			   "Номер магазина" TEXT,
			   "Число выбранных работников" bigint) AS $$
BEGIN
    RETURN QUERY 
		SELECT s.id, shop_number, COUNT(workers.id) FROM  shops s 
		LEFT JOIN workers
		ON shop_id = s.id
		WHERE role_id = role_id_
		GROUP BY (s.id)
		ORDER BY 2;
END
$$ LANGUAGE plpgsql;
--по маске, 
--число книг у авторов с маской по фамилии/части
CREATE OR REPLACE FUNCTION mask_author_books_count(surname_part_ TEXT)
RETURNS TABLE ("Идентификатор" integer,
			   "Фамилия" TEXT,
			   "Имя" TEXT,
			   "Отчество" TEXT,
			   "Страна" TEXT,
			   "Число книг" integer) AS $$
BEGIN
    RETURN QUERY 
		SELECT a.id, 
		surname, a.name, patronymic,
		country, COUNT(b.id)::integer FROM
		authors a
		JOIN books b ON a.id = any(authors)
		JOIN countries c ON c.id = country_id
		WHERE surname LIKE '%'||surname_part_||'%'
		GROUP BY (a.id, country)
		ORDER BY 2, 3, 4;
END
$$ LANGUAGE plpgsql;
--с использованием индекса, (book_id)
--минимальный-максимальный год издания книги
CREATE OR REPLACE FUNCTION min_max_book_year_publish(book_id_ integer)
RETURNS TABLE ("Книга" text,
			   "Минимальный год издания" smallint,
			   "Максимальный год издания" smallint) AS $$
BEGIN
    RETURN QUERY 
		SELECT (SELECT name FROM books WHERE id = book_id_),
		MIN(year_publish), MAX(year_publish) 
		FROM  publish_books pb 
		WHERE book_id = book_id_; 
END
$$ LANGUAGE plpgsql;
--без использования индекса); 
--открыто магазинов в указанный год по районам
CREATE OR REPLACE FUNCTION shops_count_year_open(year_open_ integer )
RETURNS TABLE ("Идентификатор" integer,
			   "Район" TEXT,
			   "Открыто магазинов" bigint) AS $$
BEGIN
    RETURN QUERY 
		SELECT d.id, district, COUNT(*) FROM shops 
		JOIN districts d ON d.id = district_id
		WHERE year_open = year_open_
		GROUP BY d.id
		ORDER BY district;
END
$$ LANGUAGE plpgsql;


---итоговый запрос с условием на группы; 
--максимальная стоимость книги по магазинам > заданной
CREATE OR REPLACE FUNCTION max_shop_books_price(max_price_ numeric)
RETURNS TABLE ("Идентификатор" integer,
			   "Номер магазина" TEXT,
			   "Максимальная стоимость книги" numeric) AS $$
BEGIN
    RETURN QUERY 
		SELECT s.id, s.shop_number, MAX(sb.price) 
		FROM shops s JOIN shop_books sb ON s.id = sb.shop_id
		GROUP BY(s.id)
		HAVING MAX(sb.price) > max_price_
		ORDER BY 2;
END
$$ LANGUAGE plpgsql;

---итоговый запрос с условием на данные и на группы; 
--самый ранний год открытия магазинов в каждом районе 
--(с указанным типом собственности и >= года открытия)
CREATE OR REPLACE FUNCTION min_year_open_shops_districts
	(type_id_ integer, year_open_ integer)
RETURNS TABLE ("Идентификатор" integer,
			   "Район" TEXT,
			   "Минимальный год открытия" smallint) AS $$
BEGIN
    RETURN QUERY 
		SELECT d.id, district, MIN(year_open)
		FROM districts d 
		JOIN shops s ON d.id = district_id
		JOIN types t ON s.type_id = t.id
		WHERE t.id = type_id_
		GROUP BY(d.id)
		HAVING MIN(year_open) >= year_open_
		ORDER BY 2;
END
$$ LANGUAGE plpgsql;