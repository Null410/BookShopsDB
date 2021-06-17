--симметричное внутреннее соединение без условия (три запроса); 
--1--
--работники магазинов
CREATE VIEW shops_workers AS
SELECT r.id "Идентификатор", login "Логин",
role "Роль", shop_id "Магазин" FROM workers  w
INNER JOIN roles r ON role_id = r.id;
--2--
--издательства
CREATE VIEW publishes_view AS
SELECT p.id "Идентификатор", name "Название", 
CONCAT(country, ' (г.', city, ')') "Страна (Город)",
year_open "Год открытия", phone "Номер телефона"
FROM publishes p 
INNER JOIN cities ci ON ci.id = city_id
INNER JOIN countries c ON c.id = country_id
ORDER BY 2, 3, 4;
--3--
--авторы
CREATE VIEW authors_view AS
SELECT a.id "Идентификатор", surname "Фамилия",
name "Имя", patronymic "Отчество", country "Страна",
birthday "Дата рождения", death "Дата смерти"
FROM authors a 
INNER JOIN countries c ON country_id = a.id;

---левое внешнее соединение; 
--задействованные издательства
CREATE OR REPLACE VIEW used_publishes AS
SELECT DISTINCT(p.id) "Идентификатор", p.name "Название" FROM publish_books pb 
LEFT OUTER JOIN publishes p ON pb.publish_id = p.id
ORDER BY p.name;

---правое внешнее соединение; 
--задействованные языки
CREATE OR REPLACE VIEW used_languages AS
SELECT DISTINCT(l.language) "Язык"  FROM languages l 
RIGHT OUTER JOIN books b ON b.language_id = l.id
ORDER BY l.language;

---запрос на запросе по принципу левого соединения;
--задействованные районы
CREATE OR REPLACE VIEW used_districts AS
SELECT DISTINCT(d.id) "Идентификатор", d.district "Район" FROM  shops s
LEFT JOIN (SELECT id, district FROM districts) d 
ON  s.district_id = d.id
ORDER BY  d.district;

---итоговый запрос без условия; 
--средняя стоимость книг издательства в магазинах 
--(для работников будут показаны данные только за их магазин)
CREATE OR REPLACE VIEW avg_publish_books_price AS
SELECT pb.id "Идентификатор", 
(SELECT name FROM books WHERE id = pb.book_id) "Название",
CONCAT((SELECT name FROM publishes WHERE id = publish_id),
	   ' - ', year_publish, ' г.') "Издание",
ROUND(AVG(price)::numeric,2) "Средняя стоимость"
FROM publish_books pb
JOIN shop_books sb ON pb.id = sb.publish_book_id
GROUP BY pb.id;

---итоговый запрос без условия c итоговыми данными вида: «всего», «в том числе»;
--всего магазинов в каждом районе
CREATE OR REPLACE VIEW district_shops_count AS
SELECT d.id "Идентификатор", d.district "Район", COUNT(*) "Всего магазинов"
FROM districts d JOIN shops s ON d.id = s.district_id
GROUP BY d.id;

---запрос на запросе по принципу итогового запроса;
--всего издательст для каждой книги
CREATE OR REPLACE VIEW book_publishes_count AS
SELECT b.id "Идентификатор", b.name "Название книги", COUNT(*) "Всего издательств"
FROM books b JOIN (SELECT book_id FROM publish_books) pb ON b.id = pb.book_id
GROUP BY b.id
ORDER BY b.id;

---запрос с использованием объединения;
--стоимость и средняя стоимость книг издательства в магазинах
CREATE OR REPLACE VIEW publish_books_price_union_avg AS
(SELECT pb.id "Идентификатор", 
(SELECT name FROM books WHERE id = pb.book_id) "Название",
(SELECT name FROM publishes WHERE id = publish_id) "Издание",
price "Стоимость/Средняя"
FROM publish_books pb
JOIN shop_books sb ON pb.id = sb.publish_book_id)
UNION (SELECT * FROM avg_publish_books_price)
ORDER BY 2, 1, 3, 4;

---запросы с подзапросами 
--(с использованием  in)
--издательства из городов магазинов
CREATE OR REPLACE VIEW publishes_from_shops_cities AS
SELECT id "Идентификатор", name "Название",
year_open "Год открытия", phone "Номер телефона"
FROM publishes WHERE city_id 
IN (SELECT DISTINCT(city_id) FROM districts d
	JOIN shops ON d.id = district_id)
ORDER BY 2, 3;
--(not in)
--магазины без работников
CREATE OR REPLACE VIEW shops_without_workers AS
SELECT s.id "Идентификатор", shop_number "Номер магазина",
district "Район", type "Тип собственности",
year_open "Год открытия" FROM shops s 
JOIN districts d ON d.id = district_id
JOIN types t ON t.id = type_id
WHERE s.id NOT IN (SELECT DISTINCT(shop_id) 
				 FROM workers 
				 WHERE shop_id IS NOT NULL);
--(case)
--аворы - возраст/прожито лет
CREATE OR REPLACE VIEW authors_age AS
SELECT a.id "Идентификатор", surname "Фамилия",
name "Имя", patronymic "Отчество",
CASE WHEN death IS NULL
THEN date_part('year', age(birthday))
ELSE date_part('year', age(death, birthday))
END "Возраст/Прожито лет",
CASE WHEN death IS NULL
THEN '-'
ELSE death::TEXT
END "Дата смерти"
FROM authors a
ORDER BY 2, 3, 4, 5;
--(операциями над итоговыми данными)
--процент книг по каждому языку
CREATE OR REPLACE VIEW percent_books_languages AS
SELECT l.id "Идентификатор", language "Язык", (SELECT COUNT(*) FROM books 
WHERE language_id=l.id)::float * 100/(SELECT COUNT(*) c FROM books) "Книг, %"
FROM languages l;