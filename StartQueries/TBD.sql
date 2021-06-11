--TRIGGERS BEFORE DELETE
--publish_books
CREATE OR REPLACE FUNCTION before_publish_books_delete () 
RETURNS trigger AS $$
BEGIN
	IF (SELECT id FROM shop_books WHERE publish_book_id = OLD.id LIMIT 1) IS NOT NULL
  	THEN
      RAISE EXCEPTION 'Невозможно удалить изданную книгу, находящуюся в продаже!';
	END IF;
return OLD;
END;
$$ LANGUAGE  plpgsql
SECURITY DEFINER
SET search_path = public, pg_temp;

CREATE TRIGGER trigger_publish_books_delete
BEFORE DELETE ON publish_books FOR EACH ROW
EXECUTE PROCEDURE before_publish_books_delete ();

---authors
CREATE OR REPLACE FUNCTION before_authors_delete () 
RETURNS trigger AS $$
BEGIN
	IF (SELECT sb.id FROM (SELECT * FROM books WHERE OLD.id = any(authors)) b 
		JOIN publish_books pb ON pb.book_id = b.id
		JOIN shop_books sb ON sb.publish_book_id = pb.id LIMIT 1) IS NOT NULL
  	THEN
      RAISE EXCEPTION 'Невозможно удалить автора, книги которого находятся в продаже!';
	END IF;
	DELETE FROM books WHERE OLD.id = any(authors);
return OLD;
END;
$$ LANGUAGE  plpgsql
SECURITY DEFINER
SET search_path = public, pg_temp;

CREATE TRIGGER trigger_authors_delete
BEFORE DELETE ON authors FOR EACH ROW
EXECUTE PROCEDURE before_authors_delete ();

---books
CREATE OR REPLACE FUNCTION before_books_delete () 
RETURNS trigger AS $$
BEGIN
	IF (SELECT sb.id FROM publish_books pb
		JOIN shop_books sb ON sb.publish_book_id = pb.id
 		WHERE pb.book_id = OLD.id LIMIT 1) IS NOT NULL
  	THEN
      RAISE EXCEPTION 'Невозможно удалить книги, которые находятся в продаже!';
	END IF;
return OLD;
END;
$$ LANGUAGE  plpgsql
SECURITY DEFINER
SET search_path = public, pg_temp;

CREATE TRIGGER trigger_books_delete
BEFORE DELETE ON books FOR EACH ROW
EXECUTE PROCEDURE before_books_delete ();