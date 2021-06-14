/*
!СДЕЛАТЬ С УСЛОВИЕМ
--максимальная стоимость книги по магазинам
CREATE OR REPLACE VIEW max_shop_books_price AS
SELECT s.id "Идентификатор", s.shop_number "Номер магазина",
MAX(sb.price) "Максимальная стоимость книги"
FROM shops s JOIN shop_books sb ON s.id = sb.shop_id
GROUP BY(s.id)
ORDER BY s.id;*/