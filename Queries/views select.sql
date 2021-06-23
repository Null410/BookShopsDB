--симметричное внутреннее соединение без условия (три запроса); 
/*(--1--
--работники магазинов
CREATE OR REPLACE VIEW shops_workers ("Идентификатор", "Логин") AS
SELECT r.id, login,
role "Роль", shop_id "Магазин" FROM workers  w
INNER JOIN roles r ON role_id = r.id;
--)*/
--1--
--Книги магазинов
--(для работника конкретно по его магазину)
CREATE OR REPLACE VIEW shop_books_view ("Идентификатор", "Магазин",
			"Название книги", "Издательство", "Год издания") AS
SELECT pb.id, s.shop_number, b.name, p.name, pb.year_publish
FROM shop_books sb 
INNER JOIN publish_books pb ON pb.id = sb.publish_book_id
INNER JOIN shops s ON s.id = sb.shop_id
INNER JOIN books b ON b.id = pb.book_id
INNER JOIN publishes p ON p.id = pb.publish_id;
--2--
--издательства
CREATE OR REPLACE VIEW publishes_view("Идентификатор", "Название",
			"Страна (Город)", "Год открытия", "Номер телефона") AS
SELECT p.id, name, CONCAT(country, ' (г.', city, ')'),
year_open, phone
FROM publishes p 
INNER JOIN cities ci ON ci.id = city_id
INNER JOIN countries c ON c.id = country_id
ORDER BY 2, 3, 4;
--3--
--авторы
CREATE OR REPLACE VIEW authors_view("Идентификатор", "Фамилия", "Имя",
				"Отчество", "Страна", "Дата рождения", "Дата смерти") AS
SELECT a.id, surname, name, patronymic, country, birthday, death
FROM authors a 
INNER JOIN countries c ON country_id = c.id;

---левое внешнее соединение; 
--задействованные издательства
CREATE OR REPLACE VIEW used_publishes("Идентификатор",  "Название") AS
SELECT DISTINCT(p.id), p.name FROM publish_books pb 
LEFT OUTER JOIN publishes p ON pb.publish_id = p.id
ORDER BY p.name;

---правое внешнее соединение; 
--задействованные языки
CREATE OR REPLACE VIEW used_languages("Язык") AS
SELECT DISTINCT(l.language) FROM languages l 
RIGHT OUTER JOIN books b ON b.language_id = l.id
ORDER BY l.language;

---запрос на запросе по принципу левого соединения;
--задействованные районы
CREATE OR REPLACE VIEW used_districts("Идентификатор", "Район") AS
SELECT DISTINCT(d.id), d.district FROM  shops s
LEFT JOIN (SELECT id, district FROM districts) d 
ON  s.district_id = d.id
ORDER BY  d.district;

---итоговый запрос без условия; 
--средняя стоимость книг издательства в магазинах 
CREATE OR REPLACE VIEW avg_publish_books_price("Идентификатор", "Название", 
											   "Издание", "Средняя стоимость") AS
SELECT pb.id, 
(SELECT name FROM books WHERE id = pb.book_id),
CONCAT((SELECT name FROM publishes WHERE id = publish_id),
	   ' - ', year_publish, ' г.'),
ROUND(AVG(price)::numeric,2)
FROM publish_books pb
JOIN shop_books sb ON pb.id = sb.publish_book_id
GROUP BY pb.id;
--число и общая стоимость поступивших в магазины книг, по годам
--(для работников конкретно по их магазину)
CREATE OR REPLACE VIEW shop_books_years_statistic ("Год",
				"Количество","Общая стоимость (тыс.)") AS
SELECT date_part('year', sb.date_come),
SUM(sb.count),
SUM(ROUND(price * count/1000, 2))
FROM shop_books sb
WHERE current_user = 'admin' OR 
shop_id = (SELECT shop_id FROM workers WHERE login = current_user)
GROUP BY 1
ORDER BY 1;

---итоговый запрос без условия c итоговыми данными вида: «всего», «в том числе»;
--всего магазинов в каждом районе и отдельно для каждого типа
CREATE OR REPLACE VIEW district_shops_all_and_types_count
("Идентификатор", "Район", "Всего магазинов", "Тип", "Всего по типу") AS
SELECT d.id, d.district,ds.count, t.type, COUNT(*)
FROM districts d JOIN shops s ON d.id = s.district_id
JOIN types t ON t.id = s.type_id
JOIN	(SELECT d.id d_id, COUNT(*) count
		FROM districts d JOIN shops s ON d.id = s.district_id
		GROUP BY d.id) ds 
ON ds.d_id = d.id
GROUP BY d.id, t.type, ds.count
ORDER BY 2, 4;

---запрос на запросе по принципу итогового запроса;
--всего издательств для каждой книги
CREATE OR REPLACE VIEW book_publishes_count("Идентификатор", "Название книги",
										    "Всего издательств") AS
SELECT b.id, b.name, COUNT(*)
FROM books b JOIN (SELECT book_id FROM publish_books) pb ON b.id = pb.book_id
GROUP BY b.id
ORDER BY b.id;

---запрос с использованием объединения;
--стоимость и средняя стоимость книг издательства в магазинах
CREATE OR REPLACE VIEW publish_books_price_union_avg("Идентификатор", 
						"Название", "Издание", "Стоимость/Средняя") AS
(SELECT pb.id, 
(SELECT name FROM books WHERE id = pb.book_id),
(SELECT name FROM publishes WHERE id = publish_id),
price
FROM publish_books pb
JOIN shop_books sb ON pb.id = sb.publish_book_id)
UNION (SELECT * FROM avg_publish_books_price)
ORDER BY 2, 1, 3, 4;

---запросы с подзапросами 
--(с использованием  in)
--издательства из городов магазинов
CREATE OR REPLACE VIEW publishes_from_shops_cities("Идентификатор", 
					"Название", "Год открытия", "Номер телефона") AS
SELECT id, name, year_open, phone
FROM publishes WHERE city_id 
IN (SELECT DISTINCT(city_id) FROM districts d
	JOIN shops ON d.id = district_id)
ORDER BY 2, 3;
--(not in)
--магазины без работников
CREATE OR REPLACE VIEW shops_without_workers("Идентификатор", 
"Номер магазина", "Район", "Тип собственности", "Год открытия" ) AS
SELECT s.id, shop_number, district, type, year_open FROM shops s 
JOIN districts d ON d.id = district_id
JOIN types t ON t.id = type_id
WHERE s.id NOT IN (SELECT DISTINCT(shop_id) 
				 FROM workers 
				 WHERE shop_id IS NOT NULL);
--(case)
--авторы - возраст/прожито лет
CREATE OR REPLACE VIEW authors_age("Идентификатор", "Фамилия", 
	"Имя", "Отчество", "Возраст/Прожито лет", "Дата смерти") AS
SELECT a.id, surname, name, patronymic,
CASE WHEN death IS NULL
THEN date_part('year', age(birthday))
ELSE date_part('year', age(death, birthday))
END,
CASE WHEN death IS NULL
THEN '-'
ELSE death::TEXT
END
FROM authors a
ORDER BY 2, 3, 4, 5;
--(операциями над итоговыми данными)
--процент книг по каждому языку
CREATE OR REPLACE VIEW percent_books_languages("Идентификатор", "Язык", "Процент книг") AS
SELECT l.id, language, (SELECT COUNT(*) FROM books 
WHERE language_id=l.id)::float * 100/(SELECT COUNT(*) c FROM books)
FROM languages l;