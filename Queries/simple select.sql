--симметричное внутреннее соединение без условия (три запроса); 
--SELECT FROM INNER JOIN ON;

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


--итоговый запрос без условия; 
--итоговый запрос без условия c итоговыми данными вида: «всего», «в том числе»;
--запрос на запросе по принципу итогового запроса;
--запрос с использованием объединения;
--запросы с подзапросами (с использованием  in, not in, case, операциями над итоговыми данными)