/*--TRIGGERS BEFORE UPDATE
--books
CREATE TRIGGER trigger_books_update_authors
BEFORE UPDATE ON books FOR EACH ROW
WHEN (OLD.authors IS DISTINCT FROM NEW.authors)
EXECUTE PROCEDURE check_author_exists ();

--publish_books
CREATE OR REPLACE FUNCTION check_publish_books_year_come () 
RETURNS trigger AS $$
DECLARE year_come integer;
BEGIN
	year_come = (SELECT date_part('year', MAX(date_come)) 
				 	FROM shop_books WHERE publish_book_id = OLD.id);
	IF year_come IS NOT NULL
	THEN
		IF year_come < NEW.year_publish
		THEN
			RAISE EXCEPTION 'Ошибка. Год публикации книги не может быть больше года поступления в магазин!';
		END IF;
	END IF;	
return NEW;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_publish_books_year_come
BEFORE UPDATE ON publish_books FOR EACH ROW
WHEN (OLD.year_publish IS DISTINCT FROM NEW.year_publish)
EXECUTE PROCEDURE check_publish_books_year_come ();

CREATE TRIGGER trigger_publish_books_update_publish
BEFORE UPDATE ON publish_books FOR EACH ROW
WHEN (OLD.year_publish IS DISTINCT FROM NEW.year_publish OR
	 	OLD.publish_id IS DISTINCT FROM NEW.publish_id)
EXECUTE PROCEDURE check_year_publish ();
*/

--shops
CREATE OR REPLACE FUNCTION before_shops_update () 
RETURNS trigger AS $$
DECLARE year_come integer;
BEGIN
	year_come = (SELECT date_part('year', MAX(date_come)) 
				 	FROM shop_books WHERE shop_id = OLD.id);
	IF year_come IS NOT NULL
	THEN
		IF year_come < NEW.year_open
		THEN
			RAISE EXCEPTION 'Ошибка. Год открытия магазина не может быть больше
			года последнего поступления книг в магазин!';
		END IF;
	END IF;	
return NEW;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_shops_update
BEFORE UPDATE ON shops FOR EACH ROW
WHEN (OLD.year_open IS DISTINCT FROM NEW.year_open)
EXECUTE PROCEDURE before_shops_update ();