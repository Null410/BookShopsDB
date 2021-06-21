/*DROP TRIGGER trigger_books_update_authors ON books;
DROP TRIGGER trigger_publish_books_year_come ON publish_books;
DROP TRIGGER trigger_publish_books_update_publish ON publish_books;
DROP TRIGGER trigger_shops_update ON shops;*/
--TRIGGERS BEFORE UPDATE
--books
CREATE TRIGGER trigger_books_update_authors
BEFORE UPDATE ON books FOR EACH ROW
WHEN (OLD.authors IS DISTINCT FROM NEW.authors)
EXECUTE PROCEDURE check_author_exists ();

--publish_books
CREATE OR REPLACE FUNCTION check_publish_books_year_come () 
RETURNS trigger AS $$
DECLARE year_come_ integer;
BEGIN
	year_come_ := (SELECT date_part('year', MIN(date_come)) 
				 	FROM shop_books WHERE publish_book_id = OLD.id);
	IF year_come_ IS NOT NULL
	THEN
		IF year_come_ < NEW.year_publish
		THEN
			RAISE EXCEPTION 'Ошибка. Год публикации книги не может быть больше года поступления в магазин!';
		END IF;
	END IF;	
return NEW;
END;
$$ LANGUAGE  plpgsql
SECURITY DEFINER
SET search_path = public, pg_temp;

CREATE TRIGGER trigger_publish_books_year_come
BEFORE UPDATE ON publish_books FOR EACH ROW
WHEN (OLD.year_publish IS DISTINCT FROM NEW.year_publish)
EXECUTE PROCEDURE check_publish_books_year_come ();

CREATE TRIGGER trigger_publish_books_update_publish
BEFORE UPDATE ON publish_books FOR EACH ROW
WHEN (OLD.year_publish IS DISTINCT FROM NEW.year_publish OR
	 	OLD.publish_id IS DISTINCT FROM NEW.publish_id)
EXECUTE PROCEDURE check_year_publish ();

CREATE OR REPLACE FUNCTION before_publish_books_update_authors () 
RETURNS trigger AS $$
DECLARE year_birthday_ integer;
BEGIN
	year_birthday_ := (SELECT MIN(date_part('year', a.birthday)) FROM books b
						JOIN authors a ON a.id = any(b.authors)
						WHERE b.id = NEW.book_id);
	IF year_birthday_ IS NOT NULL
	THEN
		IF year_birthday_ > NEW.year_publish
		THEN
			RAISE EXCEPTION 'Ошибка! Год публикации не может быть меньше 
			года рождения хотя бы одного из авторов ';
		END IF;
	END IF;	
return NEW;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_publish_books_update_authors
BEFORE UPDATE ON publish_books FOR EACH ROW
WHEN (OLD.year_publish IS DISTINCT FROM NEW.year_publish
		OR OLD.book_id IS DISTINCT FROM NEW.book_id)
EXECUTE PROCEDURE before_publish_books_update_authors ();

--shops
CREATE OR REPLACE FUNCTION before_shops_update () 
RETURNS trigger AS $$
DECLARE year_come_ integer;
BEGIN
	year_come_ := (SELECT date_part('year', MIN(date_come)) 
				 	FROM shop_books WHERE shop_id = OLD.id);
	IF year_come_ IS NOT NULL
	THEN
		IF year_come_ < NEW.year_open
		THEN
			RAISE EXCEPTION 'Ошибка. Год открытия магазина не может быть больше
			года первого поступления книг в магазин!';
		END IF;
	END IF;	
return NEW;
END;
$$ LANGUAGE  plpgsql
SECURITY DEFINER
SET search_path = public, pg_temp;

CREATE TRIGGER trigger_shops_update
BEFORE UPDATE ON shops FOR EACH ROW
WHEN (OLD.year_open IS DISTINCT FROM NEW.year_open)
EXECUTE PROCEDURE before_shops_update ();

--publishes
CREATE OR REPLACE FUNCTION before_publishes_update () 
RETURNS trigger AS $$
DECLARE year_publish_ integer;
BEGIN
	year_publish_ := (SELECT MIN(year_publish) FROM publish_books WHERE publish_id = OLD.id);
	IF year_publish_ IS NOT NULL
	THEN
		IF year_publish_ < NEW.year_open
		THEN
			RAISE EXCEPTION 'Ошибка. Год открытия издательства не может быть больше
			года первой опубликованной им книги!';
		END IF;
	END IF;	
return NEW;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_publishes_update
BEFORE UPDATE ON publishes FOR EACH ROW
WHEN (OLD.year_open IS DISTINCT FROM NEW.year_open)
EXECUTE PROCEDURE before_publishes_update ();

--shop_books
CREATE TRIGGER trigger_shop_books_update
BEFORE UPDATE ON shop_books FOR EACH ROW
WHEN (OLD.date_come IS DISTINCT FROM NEW.date_come OR
	 OLD.publish_book_id IS DISTINCT FROM NEW.publish_book_id)
EXECUTE PROCEDURE check_year_come ();

--authors
CREATE TRIGGER trigger_authors_update
BEFORE UPDATE ON authors FOR EACH ROW
WHEN (OLD.birthday IS DISTINCT FROM NEW.birthday OR
	 OLD.death IS DISTINCT FROM NEW.death)
EXECUTE PROCEDURE check_author_death ();

CREATE OR REPLACE FUNCTION before_authors_update_birthday () 
RETURNS trigger AS $$
DECLARE year_publish_ integer;
BEGIN
	year_publish_ := (SELECT MIN(pb.year_publish) 
					   FROM (SELECT * FROM books WHERE OLD.id = any(authors)) b 
						 JOIN publish_books pb ON pb.book_id = b.id);
	IF year_publish_ IS NOT NULL
	THEN
		IF date_part('year', NEW.birthday) > year_publish_
		THEN
			RAISE EXCEPTION 'Ошибка! Год рождения автора не может быть больше года первой публикации';
		END IF;
	END IF;	
return NEW;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_authors_update_birthday
BEFORE UPDATE ON authors FOR EACH ROW
WHEN (OLD.birthday IS DISTINCT FROM NEW.birthday)
EXECUTE PROCEDURE before_authors_update_birthday ();