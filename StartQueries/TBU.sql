/*--TRIGGERS BEFORE UPDATE
--books
CREATE TRIGGER trigger_books_update_authors
BEFORE UPDATE ON books FOR EACH ROW
WHEN (OLD.authors IS DISTINCT FROM NEW.authors)
EXECUTE PROCEDURE check_author_exists ();*/

