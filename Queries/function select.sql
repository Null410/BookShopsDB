---симметричное внутреннее соединение с условием 
--(два запроса с условием отбора по внешнему ключу, два – по датам); 
---итоговые запросы с условием на данные (по значению, по маске, 
--с использованием индекса, без использования индекса); 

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