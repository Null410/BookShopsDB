CREATE OR REPLACE FUNCTION array_distinct(arr anyarray) 
RETURNS anyarray AS $$
BEGIN
	return ARRAY(SELECT DISTINCT unnest(arr));
END;
$$ LANGUAGE  plpgsql;

--TRIGGERS BEFORE INSERT
--books
CREATE OR REPLACE FUNCTION check_author_exists () 
RETURNS trigger AS $$
BEGIN
	NEW.authors = array_distinct(NEW.authors)::int[];
	IF (SELECT COUNT(*) FROM authors WHERE id = any(NEW.authors)) 
			!= array_length(NEW.authors, 1)
	THEN
      RAISE EXCEPTION 'Ошибка. Один или более авторов не найдены!';
	END IF;
return NEW;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_books_insert
BEFORE INSERT ON books FOR EACH ROW
EXECUTE PROCEDURE check_author_exists ();

--authors
CREATE OR REPLACE FUNCTION check_author_death () 
RETURNS trigger AS $$
BEGIN
	IF NEW.death IS NOT NULL
	THEN
		IF NEW.death < NEW.birthday
		THEN
      		RAISE EXCEPTION 'Ошибка. Дата рождения не может быть позже даты смерти!';
		END IF;
	END IF;	
return NEW;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_author_insert
BEFORE INSERT ON authors FOR EACH ROW
EXECUTE PROCEDURE check_author_death ();

--publish_books
CREATE OR REPLACE FUNCTION check_year_publish () 
RETURNS trigger AS $$
DECLARE year_open_ integer;
BEGIN
	year_open_ := (SELECT year_open FROM publishes WHERE id = NEW.publish_id);
	IF NEW.year_publish < year_open_
	THEN
    	RAISE EXCEPTION 'Ошибка. Год издания книги меньше года открытия самого издания!';
	END IF;	
return NEW;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_publish_books_insert
BEFORE INSERT ON publish_books FOR EACH ROW
EXECUTE PROCEDURE check_year_publish ();

--shop_books
CREATE OR REPLACE FUNCTION check_year_come () 
RETURNS trigger AS $$
DECLARE year_come_ integer;
		year_open_ integer;
		year_publish_ integer;
BEGIN
	year_come_ := date_part('year', NEW.date_come);
	year_open_ := (SELECT year_open FROM shops WHERE id = NEW.shop_id);
	year_publish_ := (SELECT year_publish FROM publish_books WHERE id = NEW.publish_book_id);
	IF year_come_ < GREATEST(year_open_, year_publish_)
	THEN
    	RAISE EXCEPTION 'Ошибка. Год поступления книги не может быть меньше года
		открытия магазина или года публикации книги!';
	END IF;	
return NEW;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_shop_books_insert
BEFORE INSERT ON shop_books FOR EACH ROW
EXECUTE PROCEDURE check_year_come ();