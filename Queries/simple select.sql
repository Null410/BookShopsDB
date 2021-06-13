--симметричное внутреннее соединение без условия (три запроса); 
--1--
/*SELECT * FROM publishes p 
INNER JOIN publish_books pb ON p.id = pb.publish_id;
*/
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
--максимальная стоимость книги по магазинам
CREATE OR REPLACE VIEW max_shop_books_price AS
SELECT s.id "Идентификатор", s.shop_number "Номер магазина",
MAX(sb.price) "Максимальная стоимость книги"
FROM shops s JOIN shop_books sb ON s.id = sb.shop_id
GROUP BY(s.id)
ORDER BY s.id;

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
--запрос с использованием объединения;
--запросы с подзапросами (с использованием  in, not in, case, операциями над итоговыми данными)