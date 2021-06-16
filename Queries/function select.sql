---симметричное внутреннее соединение с условием 
--(два запроса с условием отбора по внешнему ключу, 
--1--города указанной страны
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
--два – по датам); 

---итоговые запросы с условием на данные 
--(по значению, 
--число работников (выбранной роли) по магазинам
CREATE OR REPLACE FUNCTION mask_author_books_count(role_id_ integer)
RETURNS TABLE ("Идентификатор" integer,
			   "Номер магазина" TEXT,
			   "Число выбранных работников" integer) AS $$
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
--с использованием индекса, 
--без использования индекса); 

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
--самые "старые" магазины в каждом районе 
--(с указанным типом собственности и >= года открытия)
CREATE OR REPLACE FUNCTION min_year_open_shops_districts
	(type_id_ integer, year_open_ smallint)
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